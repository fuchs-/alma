using Alma.Engine.Banking;
using Alma.Engine.Core;
using Alma.Engine.Persistence.Repositories;

namespace Alma.Engine.World;

internal class WorldInitializer
{
    private readonly WorldMetadataRepository _repo;
    private readonly BankService _bankService;

    public WorldInitializer(
        WorldMetadataRepository metadataRepository, 
        BankService bankService
        )
    {
        _repo = metadataRepository;
        _bankService = bankService;
    }

    public void Run()
    {
        if (_repo.GetIsInitialized())
            return;

        // Creating Player's Bank Account
        _bankService.CreateAccountWithId(
            EngineConfig.PlayerBankAccountId
            );
        
        _repo.SetInitialized();
    }
}