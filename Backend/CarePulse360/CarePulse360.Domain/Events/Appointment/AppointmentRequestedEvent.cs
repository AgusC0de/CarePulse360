using CarePulse360.Domain.Common;
using CarePulse360.Domain.Enumerators;

namespace CarePulse360.Domain.Events.Appointment;

public sealed record AppointmentRequestedEvent : IDomainEvent
{
    public Guid Id { get; }
    public Guid IdPatient { get; }
    public Guid IdDoctor { get; }
    public Guid IdConsultingRoom { get; }
    public AppointmentStatus Status { get; }
    public DateTime StartTime { get; }
    public DateTime EndTime { get; }
    public DateTime OccurredOn { get; }

    public AppointmentRequestedEvent(Guid id, Guid idPatient, Guid idDoctor, Guid idConsultingRoom, AppointmentStatus status, DateTime startTime, DateTime endTime)
    {
        Id = id;
        IdPatient = idPatient;
        IdDoctor = idDoctor;
        IdConsultingRoom = idConsultingRoom;
        Status = status;
        StartTime = startTime;
        EndTime = endTime;
    }
}
