using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Framework
{
    public class DatabaseAutoSetup
    {
        private readonly IConfiguration _configuration;

        public DatabaseAutoSetup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task EnsureDatabaseSetupAsync()
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            var builder = new SqlConnectionStringBuilder(connectionString);
            var databaseName = builder.InitialCatalog;
            var masterConnectionString = connectionString.Replace($"Initial Catalog={databaseName}", "Initial Catalog=master");

            await CreateDatabaseIfNotExistsAsync(masterConnectionString, databaseName);
            await CreateTableIfNotExistsAsync(connectionString);
            await CreateStoredProceduresAsync(connectionString);
        }

        private async Task CreateDatabaseIfNotExistsAsync(string masterConnectionString, string databaseName)
        {
            using var connection = new SqlConnection(masterConnectionString);
            await connection.OpenAsync();

            using var checkCmd = new SqlCommand($"SELECT database_id FROM sys.databases WHERE name = '{databaseName}'", connection);
            var result = await checkCmd.ExecuteScalarAsync();

            if (result == null)
            {
                using var createCmd = new SqlCommand($"CREATE DATABASE [{databaseName}]", connection);
                await createCmd.ExecuteNonQueryAsync();
            }
        }

        private async Task CreateTableIfNotExistsAsync(string connectionString)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Employee')
                BEGIN
                    CREATE TABLE [dbo].[Employee]
                    (
                        [EmployeeId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        [FirstName]  NVARCHAR(100) NOT NULL,
                        [LastName]   NVARCHAR(100) NOT NULL,
                        [Department] NVARCHAR(100) NOT NULL,
                        [Position]   NVARCHAR(100) NOT NULL,
                        [Salary]     DECIMAL(18,2) NOT NULL
                    );
                END";

            using var command = new SqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }

        private async Task CreateStoredProceduresAsync(string connectionString)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            var procedures = new[]
            {
                "IF OBJECT_ID('[dbo].[CreateEmployee]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[CreateEmployee];",
                @"CREATE PROCEDURE [dbo].[CreateEmployee]
                    @FirstName NVARCHAR(100), @LastName NVARCHAR(100),
                    @Department NVARCHAR(100), @Position NVARCHAR(100), @Salary DECIMAL(18,2)
                AS BEGIN
                    INSERT INTO [dbo].[Employee] (FirstName, LastName, Department, Position, Salary)
                    VALUES (@FirstName, @LastName, @Department, @Position, @Salary);
                END",

                "IF OBJECT_ID('[dbo].[UpdateEmployee]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[UpdateEmployee];",
                @"CREATE PROCEDURE [dbo].[UpdateEmployee]
                    @Id INT, @FirstName NVARCHAR(100), @LastName NVARCHAR(100),
                    @Department NVARCHAR(100), @Position NVARCHAR(100), @Salary DECIMAL(18,2)
                AS BEGIN
                    UPDATE [dbo].[Employee]
                    SET FirstName=@FirstName, LastName=@LastName,
                        Department=@Department, Position=@Position, Salary=@Salary
                    WHERE EmployeeId=@Id;
                END",

                "IF OBJECT_ID('[dbo].[DeleteEmployee]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[DeleteEmployee];",
                @"CREATE PROCEDURE [dbo].[DeleteEmployee]
                    @Id INT
                AS BEGIN
                    DELETE FROM [dbo].[Employee] WHERE EmployeeId=@Id;
                END",

                "IF OBJECT_ID('[dbo].[GetAllEmployee]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[GetAllEmployee];",
                @"CREATE PROCEDURE [dbo].[GetAllEmployee]
                AS BEGIN
                    SELECT * FROM [dbo].[Employee] ORDER BY EmployeeId;
                END",

                "IF OBJECT_ID('[dbo].[ReadEmployeeById]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[ReadEmployeeById];",
                @"CREATE PROCEDURE [dbo].[ReadEmployeeById]
                    @Id INT
                AS BEGIN
                    SELECT * FROM [dbo].[Employee] WHERE EmployeeId=@Id;
                END"
            };

            foreach (var sql in procedures)
            {
                using var command = new SqlCommand(sql, connection);
                await command.ExecuteNonQueryAsync();
            }
        }
    }
}
