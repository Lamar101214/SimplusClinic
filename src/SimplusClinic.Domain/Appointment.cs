using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimplusClinic.Domain;

public sealed class Appointment : Entity
{
    // Foreign key references linking the booking to a patient and an attending doctor
    [Range(1, int.MaxValue)]
    public int PatientId { get; set; }

    [Range(1, int.MaxValue)]
    public int DoctorId { get; set; }

    // Scheduled start and end timestamps for the clinic visit
    public DateTime StartAt { get; set; } = DateTime.Today;

    public DateTime EndAt { get; set; } = DateTime.Today;

    // Persisted booking lifecycle status (Scheduled, Completed, or Cancelled)
    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Scheduled";

    // Denormalized display names populated via SQL joins for UI grids and schedules
    public string PatientName { get; set; } = "";

    public string DoctorName { get; set; } = "";

    // Computed scheduling state flags delegated to AppointmentRules
    [NotMapped]
    public bool IsScheduled => AppointmentRules.IsScheduled(this);

    [NotMapped]
    public bool IsUpcoming => AppointmentRules.IsUpcoming(this);

    [NotMapped]
    public bool IsInProgress => AppointmentRules.IsInProgress(this);

    [NotMapped]
    public bool IsOverdue => AppointmentRules.IsOverdue(this);

    [NotMapped]
    public bool RequiresConfirmation => AppointmentRules.RequiresConfirmation(this);

    [NotMapped]
    public bool CanConfirmOutcome => AppointmentRules.CanConfirmOutcome(this);

    // Computed time spans for total visit length, countdown until start, and elapsed overdue time
    [NotMapped]
    public TimeSpan Duration => EndAt - StartAt;

    [NotMapped]
    public TimeSpan TimeUntilStart
    {
        get
        {
            DateTime now = DateTime.Now;

            return AppointmentRules.IsUpcoming(this, now)
                ? StartAt - now
                : TimeSpan.Zero;
        }
    }

    [NotMapped]
    public TimeSpan OverdueDuration => AppointmentRules.GetOverdueDuration(this);

    // Computed status label combining persisted status with real-time schedule progress
    [NotMapped]
    public string DisplayStatus => AppointmentRules.GetDisplayStatus(this);

    // Formats elapsed overdue duration into a readable string for UI alerts and status columns
    [NotMapped]
    public string OverdueText
    {
        get
        {
            DateTime now = DateTime.Now;

            if (!AppointmentRules.IsOverdue(this, now))
                return "";

            TimeSpan overdue = AppointmentRules.GetOverdueDuration(this, now);

            if (overdue.TotalDays >= 1)
                return $"{(int)overdue.TotalDays} day(s), {overdue.Hours} hour(s) overdue";

            if (overdue.TotalHours >= 1)
                return $"{(int)overdue.TotalHours} hour(s), {overdue.Minutes} minute(s) overdue";

            if (overdue.TotalMinutes >= 1)
                return $"{(int)overdue.TotalMinutes} minute(s) overdue";

            return "Appointment time has ended";
        }
    }
}