CREATE PROCEDURE [dbo].[DeleteEmployee]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[Employee] WHERE EmployeeId = @Id;
END
