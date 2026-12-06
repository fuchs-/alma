using Microsoft.Data.Sqlite;

namespace Alma.Network.Persistence.Sqlite;

internal sealed class SqliteDatabase
{
    private readonly string _connectionString;
    
    public SqliteDatabase(string databasePath)
    {
        var connStringBuilder = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true,
        };
        
        _connectionString = connStringBuilder.ToString();
    }

    public SqliteConnection OpenConnection()
    {
        var ret = new SqliteConnection(_connectionString);
        ret.Open();
        return ret;
    }
}
