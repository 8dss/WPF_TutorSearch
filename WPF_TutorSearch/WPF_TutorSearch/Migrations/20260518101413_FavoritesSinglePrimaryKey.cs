using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WPF_TutorSearch.Migrations;

/// <inheritdoc />
public partial class FavoritesSinglePrimaryKey : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF COL_LENGTH('Favorites', 'Id') IS NOT NULL
                RETURN;

            IF OBJECT_ID(N'dbo.Favorites', N'U') IS NULL
                RETURN;

            ALTER TABLE [dbo].[Favorites] DROP CONSTRAINT [FK_Favorites_Clients_ClientId];
            ALTER TABLE [dbo].[Favorites] DROP CONSTRAINT [FK_Favorites_Tutors_TutorId];

            IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Favorites_TutorId' AND object_id = OBJECT_ID(N'dbo.Favorites'))
                DROP INDEX [IX_Favorites_TutorId] ON [dbo].[Favorites];

            ALTER TABLE [dbo].[Favorites] DROP CONSTRAINT [PK_Favorites];

            EXEC sp_rename N'dbo.Favorites', N'Favorites_Old';

            CREATE TABLE [dbo].[Favorites] (
                [Id] int NOT NULL IDENTITY(1,1),
                [ClientId] int NOT NULL,
                [TutorId] int NOT NULL,
                [CreatedAt] datetime2 NOT NULL,
                CONSTRAINT [PK_Favorites] PRIMARY KEY ([Id]),
                CONSTRAINT [FK_Favorites_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([Id]) ON DELETE CASCADE,
                CONSTRAINT [FK_Favorites_Tutors_TutorId] FOREIGN KEY ([TutorId]) REFERENCES [dbo].[Tutors] ([Id]) ON DELETE CASCADE
            );

            CREATE UNIQUE INDEX [IX_Favorites_ClientId_TutorId] ON [dbo].[Favorites] ([ClientId], [TutorId]);
            CREATE INDEX [IX_Favorites_TutorId] ON [dbo].[Favorites] ([TutorId]);

            INSERT INTO [dbo].[Favorites] ([ClientId], [TutorId], [CreatedAt])
            SELECT [ClientId], [TutorId], [CreatedAt] FROM [dbo].[Favorites_Old];

            DROP TABLE [dbo].[Favorites_Old];
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF COL_LENGTH('Favorites', 'Id') IS NULL
                RETURN;

            IF OBJECT_ID(N'dbo.Favorites', N'U') IS NULL
                RETURN;

            ALTER TABLE [dbo].[Favorites] DROP CONSTRAINT [FK_Favorites_Clients_ClientId];
            ALTER TABLE [dbo].[Favorites] DROP CONSTRAINT [FK_Favorites_Tutors_TutorId];

            IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Favorites_TutorId' AND object_id = OBJECT_ID(N'dbo.Favorites'))
                DROP INDEX [IX_Favorites_TutorId] ON [dbo].[Favorites];

            IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Favorites_ClientId_TutorId' AND object_id = OBJECT_ID(N'dbo.Favorites'))
                DROP INDEX [IX_Favorites_ClientId_TutorId] ON [dbo].[Favorites];

            ALTER TABLE [dbo].[Favorites] DROP CONSTRAINT [PK_Favorites];

            EXEC sp_rename N'dbo.Favorites', N'Favorites_Old';

            CREATE TABLE [dbo].[Favorites] (
                [ClientId] int NOT NULL,
                [TutorId] int NOT NULL,
                [CreatedAt] datetime2 NOT NULL,
                CONSTRAINT [PK_Favorites] PRIMARY KEY ([ClientId], [TutorId]),
                CONSTRAINT [FK_Favorites_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([Id]) ON DELETE CASCADE,
                CONSTRAINT [FK_Favorites_Tutors_TutorId] FOREIGN KEY ([TutorId]) REFERENCES [dbo].[Tutors] ([Id]) ON DELETE CASCADE
            );

            CREATE INDEX [IX_Favorites_TutorId] ON [dbo].[Favorites] ([TutorId]);

            INSERT INTO [dbo].[Favorites] ([ClientId], [TutorId], [CreatedAt])
            SELECT [ClientId], [TutorId], [CreatedAt] FROM [dbo].[Favorites_Old];

            DROP TABLE [dbo].[Favorites_Old];
            """);
    }
}
