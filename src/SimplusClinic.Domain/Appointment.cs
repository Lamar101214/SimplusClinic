using System.ComponentModel.DataAnnotations;

namespace SimplusClinic.Domain;

public sealed class Appointment : Entity
{
    // Foreign key references requiring valid positive database IDs
    [Range(1, int.MaxValue)]
    public int PatientId { get; set; }

    [Range(1, int.MaxValue)]
    public int DoctorId { get; set; }

    // Scheduled time window for the appointment
    public DateTime StartAt { get; set; } = DateTime.Today;
    public DateTime EndAt { get; set; } = DateTime.Today;

    // Lifecycle state (e.g., "Scheduled", "Completed", "Cancelled")
    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Scheduled";

    // Denormalized display names populated for UI views and schedules
    public string PatientName { get; set; } = "";
    public string DoctorName { get; set; } = "";
}