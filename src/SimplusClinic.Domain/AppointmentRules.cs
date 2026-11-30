namespace SimplusClinic.Domain;

public static class AppointmentRules
{
    // Checks whether two time intervals intersect (back-to-back appointments sharing an exact boundary do not overlap)
    public static bool Overlaps(DateTime start, DateTime end, DateTime otherStart, DateTime otherEnd)
        => start < otherEnd && end > otherStart;

    // Determines if two active appointments conflict by sharing the same doctor or patient during an overlapping time slot
    public static bool Conflicts(Appointment requested, Appointment existing)
        => requested.Id != existing.Id
        && requested.Status != "Cancelled"
        && existing.Status != "Cancelled"
        && (requested.DoctorId == existing.DoctorId || requested.PatientId == existing.PatientId)
        && Overlaps(requested.StartAt, requested.EndAt, existing.StartAt, existing.EndAt);
}