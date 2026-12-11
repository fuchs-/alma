namespace Alma.Engine.Persistence.Migrations;

internal interface IDatabaseMigration
{
    int Version { get; }
    void Up(IDatabaseConnection database);
}
