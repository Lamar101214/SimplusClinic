using SimplusClinic.Domain;

namespace SimplusClinic.WinForms;

// Identifies which UI input control to render for a given entity property in dynamic editor dialogs
internal enum FieldKind
{
    Text,
    Multiline,
    Date,
    DateTime,
    Gender,
    Status,
    Patient,
    Doctor,
    Address
}

// Pairs a domain entity property name with its UI label and input control type
internal sealed record FieldSpec(
    string Property,
    string Label,
    FieldKind Kind = FieldKind.Text
);

internal static class EditorFields
{
    // Returns the ordered list of form field definitions used to dynamically build editor dialogs per entity type
    public static List<FieldSpec> For(Type type)
    {
        // Appointment scheduling fields
        if (type == typeof(Appointment))
        {
            return
            [
                new("PatientId", "Patient *", FieldKind.Patient),
                new("DoctorId", "Doctor *", FieldKind.Doctor),
                new("StartAt", "Start date and time *", FieldKind.DateTime),
                new("EndAt", "End date and time *", FieldKind.DateTime),
                new("Status", "Status *", FieldKind.Status)
            ];
        }

        // Clinical medical record fields
        if (type == typeof(MedicalRecord))
        {
            return
            [
                new("PatientId", "Patient *", FieldKind.Patient),
                new("DoctorId", "Doctor *", FieldKind.Doctor),
                new("TreatmentDate", "Date of treatment *", FieldKind.Date),
                new("Diagnosis", "Diagnosis *", FieldKind.Multiline),
                new("Treatment", "Treatment *", FieldKind.Multiline),
                new("Prescriptions", "Prescriptions", FieldKind.Multiline)
            ];
        }

        // Shared demographic, PSGC address, and contact fields for both Patients and Doctors
        List<FieldSpec> common =
        [
            new("FirstName", "First name *"),
            new("MiddleName", "Middle name"),
            new("LastName", "Last name *"),
            new("DateOfBirth", "Date of birth *", FieldKind.Date),
            new("Gender", "Gender *", FieldKind.Gender),
            new("CityProvince", "Complete address *", FieldKind.Address),
            new("MobileNumber", "Mobile number"),
            new("LandlineNumber", "Landline number"),
            new("EmailAddress", "Email address")
        ];

        // Append optional parent/guardian fields when editing a Patient
        if (type == typeof(Patient))
        {
            common.AddRange(
            [
                new("GuardianName", "Guardian name"),
                new("GuardianAddress", "Guardian complete address", FieldKind.Multiline),
                new("GuardianMobileNumber", "Guardian mobile number"),
                new("GuardianLandlineNumber", "Guardian landline number")
            ]);
        }
        // Append mandatory medical credential fields when editing a Doctor
        else if (type == typeof(Doctor))
        {
            common.AddRange(
            [
                new("Specialization", "Specialization *"),
                new("LicenseNumber", "License number *")
            ]);
        }

        return common;
    }
}