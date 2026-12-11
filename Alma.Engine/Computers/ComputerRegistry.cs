namespace Alma.Engine.Computers;

public sealed class ComputerRegistry
{
    private readonly Dictionary<ComputerId, Computer> _computers = [];
    private uint _nextId = 0;

    public ComputerId GenerateId()
        => new ComputerId(_nextId++);

    public bool Exists(ComputerId id)
        => _computers.ContainsKey(id);

    public Computer? Get(ComputerId id)
        => _computers.GetValueOrDefault(id);
}
