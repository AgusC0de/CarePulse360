

using Mapster;

namespace CarePulse360.Persistence.Mappings;

public class AppointmentMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<EfEntities.Appointment, Domain.Entities.Appointment>()
            .ConstructUsing(src => Domain.Entities.Appointment
                .Restore(src.Id, src.IdPatient, src.IdDoctor, (Domain.Enumerators.AppointmentStatus)src.Status));

        config.NewConfig<Domain.Entities.Appointment, EfEntities.Appointment>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.IdPatient, src => src.IdPatient)
            .Map(dest => dest.IdDoctor, src => src.IdDoctor)
            .Map(dest => dest.Status, src => src.Status);
    }
}
