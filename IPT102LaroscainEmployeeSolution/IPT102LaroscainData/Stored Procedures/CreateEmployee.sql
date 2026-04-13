CREATE PROCEDURE [dbo].[CreateEmployee]
    @FirstName  NVARCHAR(100),
    @LastName   NVARCHAR(100),
    @Department NVARCHAR(100),
    @Position   NVARCHAR(100),
    @Salary     DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO [dbo].[Employee] (FirstName, LastName, Department, Position, Salary)
    VALUES (@FirstName, @LastName, @Department, @Position, @Salary);
END
