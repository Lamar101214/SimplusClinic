using SimplusClinic.Domain;

namespace SimplusClinic.Application;

public interface IRepository<T> where T : Entity
{
    // Searches and returns a paginated list of entities matching the given criteria
    Task<IReadOnlyList<T>> SearchAsync(SearchCriteria criteria, CancellationToken ct = default);

    // Inserts a new entity or updates an existing one, returning its database ID
    Task<int> SaveAsync(T entity, CancellationToken ct = default);
}


public interface IAppointmentRepository
    : IRepository<Appointment>
{
    // Check appointment scheduling conflicts
    Task<ConflictResult> CheckConflictAsync(
        Appointment appointment,
        CancellationToken ct = default);

    // Retrieve overdue appointments
    Task<IReadOnlyList<Appointment>>
        GetOverdueAppointmentsAsync(
            CancellationToken ct = default);

    // Confirm the outcome of an overdue appointment
    Task<int> ConfirmOutcomeAsync(
        Appointment appointment,
        string outcome,
        CancellationToken ct = default);
}

public interface IOverviewRepository
{
    // Fetches lightweight patient lookup items for dropdowns (optionally retaining an inactive record by ID)
    Task<IReadOnlyList<LookupItem>> PatientsAsync(int includeId = 0, CancellationToken ct = default);

    // Fetches lightweight doctor lookup items for dropdowns (optionally retaining an inactive record by ID)
    Task<IReadOnlyList<LookupItem>> DoctorsAsync(int includeId = 0, CancellationToken ct = default);

    // Retrieves all distinct medical specializations available across doctors
    Task<IReadOnlyList<string>> SpecializationsAsync(CancellationToken ct = default);

    // Aggregates key clinic metrics and counts for the specified date
    Task<DashboardSummary> SummaryAsync(DateTime day, CancellationToken ct = default);

    // Loads the chronological list of appointments scheduled for the given day
    Task<IReadOnlyList<Appointment>> ScheduleAsync(DateTime day, CancellationToken ct = default);

    // Generates a paginated analytical report filtered by report type, doctor, and specialization
    Task<IReadOnlyList<ReportRow>> ReportAsync(ReportKind kind, int doctorId, string specialization, int page, CancellationToken ct = default);
}