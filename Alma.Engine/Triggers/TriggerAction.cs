using Alma.Engine.Core;

namespace Alma.Engine.Triggers;

internal abstract class TriggerAction
{
    public string Name { get; }

    protected TriggerAction(string name)
    {
        Name = name;
    }

    public abstract void Run(EngineContext context);
}
