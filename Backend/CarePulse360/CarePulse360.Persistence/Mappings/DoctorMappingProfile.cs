

using Mapster;

namespace CarePulse360.Persistence.Mappings;

public class DoctorMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<EfEntities.Doctor, Domain.Entities.Doctor>()
            .ConstructUsing(src => Domain.Entities.Doctor
                .Restore(src.Id, src.FirstName, src.LastName1, src.LastName2, src.Email));

        config.NewConfig<Domain.Entities.Doctor, EfEntities.Doctor>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.FirstName, src => src.FirstName)
            .Map(dest => dest.LastName1, src => src.LastName1)
            .Map(dest => dest.LastName2, src => src.LastName2)
            .Map(dest => dest.Email, src => src.Email);
    }
}
