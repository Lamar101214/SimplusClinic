using System.ComponentModel.DataAnnotations;
using SimplusClinic.Domain;

namespace SimplusClinic.Application;

// Provides standard paginated search and validated persistence for clinic domain entities
public class EntityService<T>(IRepository<T> repository) where T : Entity
{
    // Validates pagination bounds before forwarding a search query to the repository
    public Task<IReadOnlyList<T>> SearchAsync(SearchCriteria criteria, CancellationToken ct = default)
    {
        if (criteria.Page < 0 || criteria.PageSize is < 1 or > 100)
            throw new ClinicException("Invalid page size.");

        return repository.SearchAsync(criteria, ct);
    }

    // Runs domain validation rules prior to saving an entity
    public virtual Task<int> SaveAsync(T entity, CancellationToken ct = default)
    {
        EntityValidator.Validate(entity);
        return repository.SaveAsync(entity, ct);
    }
}

// Coordinates appointment scheduling rules, conflict preflight checks, and post-visit outcome confirmation
public sealed class AppointmentService(IAppointmentRepository repository)
    : EntityService<Appointment>(repository)
{
    // Validates appointment fields and checks the database for overlapping doctor or patient bookings
    public Task<ConflictResult> CheckConflictAsync(Appointment appointment, CancellationToken ct = default)
    {
        EntityValidator.Validate(appointment);
        return repository.CheckConflictAsync(appointment, ct);
    }

    // Retrieves all scheduled appointments whose end time has passed and still require outcome confirmation
    public Task<IReadOnlyList<Appointment>> GetOverdueAppointmentsAsync(CancellationToken ct = default)
        => repository.GetOverdueAppointmentsAsync(ct);

    // Returns the total number of overdue appointments awaiting staff follow-up
    public async Task<int> GetPendingConfirmationCountAsync(CancellationToken ct = default)
    {
        var appointments = await repository.GetOverdueAppointmentsAsync(ct);
        return appointments.Count;
    }

    // Checks whether an appointment meets the domain rules for confirming a final outcome
    public bool CanConfirmOutcome(Appointment appointment)
        => AppointmentRules.CanConfirmOutcome(appointment);

    // Validates eligibility, outcome value, and rowversion token before recording an appointment's final outcome
    public async Task<int> ConfirmOutcomeAsync(
        Appointment appointment,
        string outcome,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(appointment);

        if (!AppointmentRules.CanConfirmOutcome(appointment))
            throw new ValidationException("This appointment is not eligible for confirmation.");

        if (outcome != "Completed" && outcome != "No-show" && outcome != "Cancelled")
            throw new ValidationException("Invalid appointment outcome.");

        if (appointment.Version.Length != 8)
            throw new ValidationException("The appointment version is invalid. Refresh and try again.");

        int id = await repository.ConfirmOutcomeAsync(appointment, outcome, ct);
        appointment.Status = outcome;

        return id;
    }

    // Ensures no scheduling conflict exists before validating and persisting an appointment
    public override async Task<int> SaveAsync(Appointment entity, CancellationToken ct = default)
    {
        var conflict = await CheckConflictAsync(entity, ct);
        if (conflict.HasConflict)
            throw new ClinicException(conflict.Message);

        return await base.SaveAsync(entity, ct);
    }
}