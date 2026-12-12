using Alma.Engine.Core;
using Alma.Engine.Terminal;

namespace Alma.Engine.Commands;

internal interface ICommand
{
    string Name { get; }
    void Execute(
        string[] args,
        ITerminalOut stdout,
        EngineContext context
        );
}
