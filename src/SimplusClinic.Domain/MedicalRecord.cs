using System.ComponentModel.DataAnnotations;

namespace SimplusClinic.Domain;

public sealed class MedicalRecord : Entity
{
    // Foreign key references linking the record to a valid patient and attending doctor
    [Range(1, int.MaxValue)]
    public int PatientId { get; set; }

    [Range(1, int.MaxValue)]
    public int DoctorId { get; set; }

    // Clinical findings, care plan, and optional prescribed medications
    [Required]
    [StringLength(4000)]
    public string Diagnosis { get; set; } = "";

    [Required]
    [StringLength(4000)]
    public string Treatment { get; set; } = "";

    [StringLength(4000)]
    public string Prescriptions { get; set; } = "";

    // Date the consultation or procedure took place
    public DateTime TreatmentDate { get; set; } = DateTime.Today;

    // Soft-delete flag to hide inactive records from default views without losing clinical history
    public bool IsArchived { get; set; }

    // Denormalized display names populated for UI lists and reports
    public string PatientName { get; set; } = "";
    public string DoctorName { get; set; } = "";
}