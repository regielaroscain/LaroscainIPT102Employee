CREATE PROCEDURE [dbo].[ReadEmployeeById]
    @Id INT
AS
BEGIN
    SELECT * FROM [dbo].[Employee] WHERE EmployeeId = @Id;
END
