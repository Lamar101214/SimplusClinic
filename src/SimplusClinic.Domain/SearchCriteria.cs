namespace SimplusClinic.Domain;

// Encapsulates optional filter fields, archive visibility, and pagination bounds for repository queries
public sealed record SearchCriteria(
    string Id = "",
    string Name = "",
    string Specialization = "",
    string LicenseNumber = "",
    string PatientId = "",
    string PatientName = "",
    string DoctorId = "",
    string DoctorName = "",
    bool IncludeArchived = false,
    int Page = 0,
    int PageSize = 100);

// Lightweight ID-name pair used for UI dropdowns and selection lists
public sealed record LookupItem(int Id, string Name)
{
    public override string ToString() => Name;
}

// High-level clinic metrics displayed on the main dashboard
public sealed record DashboardSummary(int Patients, int Doctors, int TodayAppointments, int MedicalRecords);

// Supported analytical report categories
public enum ReportKind
{
    Patients,
    Doctors,
    PatientsPerDoctor,
    DoctorsPerSpecialization
}

// Standardized row model returned across all report types
public sealed record ReportRow(int Id, string Name, string Detail, string MobileNumber);

// Outcome of an appointment overlap check, including a user-facing explanation when blocked
public sealed record ConflictResult(bool HasConflict, string Message);