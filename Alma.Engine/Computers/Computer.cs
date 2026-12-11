namespace Alma.Engine.Computers;

public abstract class Computer(ComputerId id)
{
    public ComputerId Id { get; } = id;
}
