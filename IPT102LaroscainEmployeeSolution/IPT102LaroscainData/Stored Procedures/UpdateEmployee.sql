CREATE PROCEDURE [dbo].[UpdateEmployee]
    @Id         INT,
    @FirstName  NVARCHAR(100),
    @LastName   NVARCHAR(100),
    @Department NVARCHAR(100),
    @Position   NVARCHAR(100),
    @Salary     DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[Employee]
    SET FirstName  = @FirstName,
        LastName   = @LastName,
        Department = @Department,
        Position   = @Position,
        Salary     = @Salary
    WHERE EmployeeId = @Id;
END
