using Dapper;
using Domain.Models;

namespace IPT102LaroscainFramework.Extensions
{
    public static class EmployeeExtensions
    {
        public static DynamicParameters ToCreateEmployeeDynamicParameters(this Employee employee)
        {
            var p = new DynamicParameters();
            p.Add("@FirstName",  employee.FirstName);
            p.Add("@LastName",   employee.LastName);
            p.Add("@Department", employee.Department);
            p.Add("@Position",   employee.Position);
            p.Add("@Salary",     employee.Salary);
            return p;
        }

        public static DynamicParameters ToEmployeeDynamicParameters(this Employee employee)
        {
            var p = new DynamicParameters();
            p.Add("@Id",         employee.EmployeeId);
            p.Add("@FirstName",  employee.FirstName);
            p.Add("@LastName",   employee.LastName);
            p.Add("@Department", employee.Department);
            p.Add("@Position",   employee.Position);
            p.Add("@Salary",     employee.Salary);
            return p;
        }

        public static DynamicParameters ToDeleteEmployeeDynamicParameters(this Employee employee)
        {
            var p = new DynamicParameters();
            p.Add("@Id", employee.EmployeeId);
            return p;
        }
    }
}
