using Alma.Engine.Banking;
using Alma.Engine.Persistence;

namespace Alma.Engine.Core;

internal record EngineContext(
    PersistenceService Persistence,
    BankService Bank
    );
