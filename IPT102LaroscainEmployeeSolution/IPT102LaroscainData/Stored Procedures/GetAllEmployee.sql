CREATE PROCEDURE [dbo].[GetAllEmployee]
AS
BEGIN
    SELECT * FROM [dbo].[Employee] ORDER BY EmployeeId;
END;
GO
