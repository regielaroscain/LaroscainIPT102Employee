using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LaroscainBlazor.Migrations
{
    /// <inheritdoc />
    public partial class AddMovies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop old Movies table if it exists
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Movies')
                    DROP TABLE [dbo].[Movies];
            ");

            // Create Employees table if it doesn't exist
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Employees')
                BEGIN
                    CREATE TABLE [dbo].[Employees]
                    (
                        [Id]         INT IDENTITY(1,1) NOT NULL,
                        [FirstName]  NVARCHAR(100) NOT NULL DEFAULT '',
                        [LastName]   NVARCHAR(100) NOT NULL DEFAULT '',
                        [Department] NVARCHAR(100) NOT NULL DEFAULT '',
                        [Position]   NVARCHAR(100) NOT NULL DEFAULT '',
                        [Salary]     DECIMAL(18,2) NOT NULL DEFAULT 0,
                        CONSTRAINT [PK_Employees] PRIMARY KEY ([Id])
                    );
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Employees')
                    DROP TABLE [dbo].[Employees];
            ");
        }
    }
}
