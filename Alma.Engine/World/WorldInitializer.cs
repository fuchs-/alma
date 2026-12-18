using Alma.Engine.Banking;
using Alma.Engine.Core;
using Alma.Engine.Persistence;

namespace Alma.Engine.World;

internal static class WorldInitializer
{

    public static void Run(EngineContext context)
    {
        var metadataRepo = context
            .GetService<PersistenceService>()
            .WorldMetadataRepository;
        
        if (metadataRepo.GetIsInitialized())
            return;
        
        // Creating Player's Bank Account
        context.GetService<BankService>().CreateAccountWithId(
            EngineConfig.PlayerBankAccountId
            );
        
        metadataRepo.SetInitialized();
    }
}