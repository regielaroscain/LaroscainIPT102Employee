using System;
using Domain.Models;
using IPT102LaroscainWPF.ViewModels;

namespace IPT102LaroscainWPF.Commands
{
    public class DeleteCommand : BaseCommand
    {
        private readonly AddEmployeeViewModel _viewModel;

        public DeleteCommand(AddEmployeeViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            if (parameter is Employee employee)
            {
                _viewModel.DeleteEmployee(employee);
            }
        }
    }
}
