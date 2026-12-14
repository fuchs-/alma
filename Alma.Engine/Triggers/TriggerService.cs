using Alma.Engine.Core;

namespace Alma.Engine.Triggers;

internal class TriggerService : IEngineService
{
    private readonly PriorityQueue<Trigger, DateTime> _triggersQueue = new();
    
    public void Initialize() { }
    
    public void Dispose() { }
    
    public void AddTrigger(Trigger trigger) 
        => _triggersQueue.Enqueue(
            trigger, 
            trigger.Timestamp
            );

    public void RunTriggers(EngineContext context)
    {
        while (_triggersQueue.Count > 0)
        {
            if (_triggersQueue.Peek().Timestamp > DateTime.Now)
                return;
            var trigger = _triggersQueue.Dequeue();
            trigger.Action.Run(context);
        }
    }
}
