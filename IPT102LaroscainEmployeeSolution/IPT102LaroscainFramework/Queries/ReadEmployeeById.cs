using Dapper;
using Domain.Models;
using Domain.Queries;
using System.Linq;
using System.Threading.Tasks;

namespace IPT102LaroscainFramework.Queries
{
    public class ReadEmployeeById : IReadEmployeeById
    {
        private readonly Repository _repository;

        public ReadEmployeeById(Repository repository)
        {
            _repository = repository;
        }

        public async Task<Employee?> ExecuteAsync(int employeeId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Id", employeeId);

            var data = await _repository.GetDataAsync<Employee>(
                "DefaultConnection",
                "[dbo].[ReadEmployeeById]",
                parameters
            );

            return data?.FirstOrDefault();
        }
    }
}