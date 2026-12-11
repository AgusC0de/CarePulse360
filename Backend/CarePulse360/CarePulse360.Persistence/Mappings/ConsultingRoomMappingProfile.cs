

using Mapster;

namespace CarePulse360.Persistence.Mappings;

internal class ConsultingRoomMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<EfEntities.ConsultingRoom, Domain.Entities.ConsultingRoom>()
            .ConstructUsing(src => Domain.Entities.ConsultingRoom
                .Restore(src.Id, src.Name));

        config.NewConfig<Domain.Entities.ConsultingRoom, EfEntities.ConsultingRoom>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.Name, src => src.Name);
    }
}
