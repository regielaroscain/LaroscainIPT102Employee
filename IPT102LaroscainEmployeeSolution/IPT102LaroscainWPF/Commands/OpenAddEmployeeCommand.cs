using System;
using IPT102LaroscainWPF.Services;

namespace IPT102LaroscainWPF.Commands
{
    public class OpenAddEmployeeCommand : BaseCommand
    {
        private readonly INavigationService _navigationService;

        public OpenAddEmployeeCommand(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        public override void Execute(object? parameter)
        {
            _navigationService.Navigate();
        }
    }
}
