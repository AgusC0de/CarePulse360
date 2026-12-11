

using Mapster;

namespace CarePulse360.Persistence.Mappings;

public class PatientMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<EfEntities.Patient, Domain.Entities.Patient>()
            .ConstructUsing(src => Domain.Entities.Patient
                .Restore(src.Id, src.FirstName, src.LastName1, src.LastName2, src.Email));

        config.NewConfig<Domain.Entities.Patient, EfEntities.Patient>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.FirstName, src => src.FirstName)
            .Map(dest => dest.LastName1, src => src.LastName1)
            .Map(dest => dest.LastName2, src => src.LastName2)
            .Map(dest => dest.Email, src => src.Email);
    }
}
