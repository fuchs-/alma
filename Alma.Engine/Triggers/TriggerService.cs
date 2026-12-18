using Alma.Engine.Core;

namespace Alma.Engine.Triggers;

internal class TriggerService : IEngineService
{
    private EngineContext _context = null!;
    private readonly PriorityQueue<Trigger, DateTime> _triggersQueue = new();

    public void Initialize(EngineContext context)
    {
        _context = context;
    }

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
            var success = trigger.Action.Run(context);

            if (trigger.ShouldNotifyOwner)
            {
                var owner = context.GetService(trigger.OwnerId);
                owner.TriggerDidRun(trigger.Id, success);
            }
        }
    }
}
