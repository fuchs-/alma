using Microsoft.Data.Sqlite;

namespace Alma.Network.Persistence;

internal interface ISqliteMigration
{
    int Version { get; }
    
    void Up(
        SqliteConnection connection,
        SqliteTransaction transaction
        );
}