namespace Alma.Network;

// Main Class - this represents the Network
public class NetworkEngine
{
    public string Execute(params string[] args)
    {
        return "Input: " + string.Join(", ", args);
    }
}
