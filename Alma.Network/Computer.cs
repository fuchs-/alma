namespace Alma.Network;

public abstract class Computer(ComputerId id)
{
    public ComputerId Id { get; } = id;
}
