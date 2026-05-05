CREATE TABLE [dbo].[Employee]
(
    [EmployeeId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [FirstName]  NVARCHAR(100) NOT NULL,
    [LastName]   NVARCHAR(100) NOT NULL,
    [Department] NVARCHAR(100) NOT NULL,
    [Position]   NVARCHAR(100) NOT NULL,
    [Salary]     DECIMAL(18,2) NOT NULL
)
