using SimplusClinic.Application;
using SimplusClinic.Domain;

namespace SimplusClinic.WinForms.Appointments;

internal sealed class AppointmentMonitorService : IDisposable
{
    private readonly AppointmentService service;

    private readonly Dictionary<int, DateTime> postponed = new();

    private readonly CancellationTokenSource lifetime = new();

    private bool checking;
    private bool disposed;

    public AppointmentMonitorService(AppointmentService service)
    {
        this.service = service;
    }

    // Retrieve the next appointment requiring confirmation.

    public async Task<Appointment?> GetNextAppointmentAsync()
    {
        if (disposed || checking)
            return null;

        checking = true;

        try
        {
            var appointments =
                await service.GetOverdueAppointmentsAsync(
                    lifetime.Token);

            DateTime now = DateTime.Now;

            var pendingIds = appointments
                .Select(a => a.Id)
                .ToHashSet();

            // Remove postponements for resolved appointments.

            foreach (int id in postponed.Keys.ToArray())
            {
                if (!pendingIds.Contains(id))
                    postponed.Remove(id);
            }

            foreach (var appointment in appointments)
            {
                if (!appointment.RequiresConfirmation)
                    continue;

                if (postponed.TryGetValue(
                    appointment.Id,
                    out DateTime remindAt))
                {
                    if (now < remindAt)
                        continue;

                    postponed.Remove(appointment.Id);
                }

                return appointment;
            }

            return null;
        }
        finally
        {
            checking = false;
        }
    }

    // Save the confirmed appointment outcome.

    public async Task ConfirmAsync(
        Appointment appointment,
        string outcome)
    {
        if (disposed)
            throw new ObjectDisposedException(
                nameof(AppointmentMonitorService));

        await service.ConfirmOutcomeAsync(
            appointment,
            outcome,
            lifetime.Token);

        postponed.Remove(appointment.Id);
    }

    // Postpone an appointment notification.

    public void RemindLater(
        int appointmentId,
        int minutes = 15)
    {
        if (disposed)
            return;

        postponed[appointmentId] =
            DateTime.Now.AddMinutes(minutes);
    }

    public void Stop()
    {
        if (!disposed)
            lifetime.Cancel();
    }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;

        lifetime.Cancel();
        lifetime.Dispose();

        postponed.Clear();
    }
}
