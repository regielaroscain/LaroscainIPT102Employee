using System;
using IPT102LaroscainWPF.ViewModels;

namespace IPT102LaroscainWPF.Commands
{
    public class AddEmployee : BaseCommand
    {
        private readonly AddEmployeeViewModel _viewModel;

        public AddEmployee(AddEmployeeViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            _viewModel.SaveEmployee();
        }
    }
}
