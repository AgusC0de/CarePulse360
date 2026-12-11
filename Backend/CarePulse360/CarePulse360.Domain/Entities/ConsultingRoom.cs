

using CarePulse360.Domain.Exceptions;

namespace CarePulse360.Domain.Entities;

public class ConsultingRoom
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;

    private ConsultingRoom() { }

    public ConsultingRoom(string name)
    {
        ValidateName(name);

        Id = Guid.CreateVersion7();
        Name = name;
    }

    public void UpdateName(string name)
    {
        ValidateName(name);
        Name = name;
    }

    private void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new BusinessRuleException("Consulting room name cannot be empty.");
    }

    internal static ConsultingRoom Restore(Guid id, string name) =>
        new()
        {
            Id = id,
            Name = name
        };
}
