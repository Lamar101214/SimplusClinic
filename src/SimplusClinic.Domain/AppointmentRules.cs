namespace SimplusClinic.Domain;

public static class AppointmentRules
{
    // Checks whether two time intervals overlap, allowing adjacent back-to-back slots (end == otherStart)
    public static bool Overlaps(DateTime start, DateTime end, DateTime otherStart, DateTime otherEnd)
        => start < otherEnd && end > otherStart;

    // Determines if a requested booking conflicts with an active existing booking for the same doctor or patient
    public static bool Conflicts(Appointment requested, Appointment existing)
        => requested.Id != existing.Id
           && requested.Status != "Cancelled"
           && existing.Status != "Cancelled"
           && (requested.DoctorId == existing.DoctorId || requested.PatientId == existing.PatientId)
           && Overlaps(requested.StartAt, requested.EndAt, existing.StartAt, existing.EndAt);

    // Checks whether the appointment is still in the active "Scheduled" state
    public static bool IsScheduled(Appointment appointment)
        => string.Equals(appointment.Status, "Scheduled", StringComparison.OrdinalIgnoreCase);

    // Checks whether a scheduled appointment has not yet reached its start time
    public static bool IsUpcoming(Appointment appointment, DateTime? currentTime = null)
    {
        DateTime now = currentTime ?? DateTime.Now;
        return IsScheduled(appointment) && now < appointment.StartAt;
    }

    // Checks whether a scheduled appointment is currently underway
    public static bool IsInProgress(Appointment appointment, DateTime? currentTime = null)
    {
        DateTime now = currentTime ?? DateTime.Now;
        return IsScheduled(appointment) && now >= appointment.StartAt && now < appointment.EndAt;
    }

    // Checks whether a scheduled appointment has passed its end time without being completed or cancelled
    public static bool IsOverdue(Appointment appointment, DateTime? currentTime = null)
    {
        DateTime now = currentTime ?? DateTime.Now;
        return IsScheduled(appointment) && now >= appointment.EndAt;
    }

    // Determines if an appointment needs staff follow-up to record its final outcome
    public static bool RequiresConfirmation(Appointment appointment, DateTime? currentTime = null)
        => IsOverdue(appointment, currentTime);

    // Ensures only saved database appointments that are overdue can have their outcome confirmed
    public static bool CanConfirmOutcome(Appointment appointment, DateTime? currentTime = null)
        => appointment.Id > 0 && RequiresConfirmation(appointment, currentTime);

    // Resolves a user-friendly status label reflecting real-time progress for scheduled appointments
    public static string GetDisplayStatus(Appointment appointment, DateTime? currentTime = null)
    {
        DateTime now = currentTime ?? DateTime.Now;

        if (!IsScheduled(appointment))
            return appointment.Status;

        if (IsOverdue(appointment, now))
            return "Awaiting confirmation";

        if (IsInProgress(appointment, now))
            return "In progress";

        return "Scheduled";
    }

    // Calculates how long an unconfirmed scheduled appointment has been past its scheduled end time
    public static TimeSpan GetOverdueDuration(Appointment appointment, DateTime? currentTime = null)
    {
        DateTime now = currentTime ?? DateTime.Now;

        if (!IsOverdue(appointment, now))
            return TimeSpan.Zero;

        return now - appointment.EndAt;
    }
}