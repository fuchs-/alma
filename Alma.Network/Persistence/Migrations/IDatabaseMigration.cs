namespace Alma.Network.Persistence.Migrations;

internal interface IDatabaseMigration
{
    int Version { get; }
    void Up(IDatabaseConnection database);
}
