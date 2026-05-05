using System;
using IPT102LaroscainWPF.ViewModels;

namespace IPT102LaroscainWPF.Commands
{
    public class UpdateEmployeeCommand : BaseCommand
    {
        private readonly AddEmployeeViewModel _viewModel;

        public UpdateEmployeeCommand(AddEmployeeViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            _ = _viewModel.UpdateEmployee();
        }
    }
}
