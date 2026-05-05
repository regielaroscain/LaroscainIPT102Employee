using System.Windows.Input;
using IPT102LaroscainWPF.Commands;
using IPT102LaroscainWPF.Services;

namespace IPT102LaroscainWPF.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        public ICommand NavigateAddEmployeeCommand { get; }

        public HomeViewModel(INavigationService addEmployeeNavigationService)
        {
            NavigateAddEmployeeCommand = new OpenAddEmployeeCommand(addEmployeeNavigationService);
        }
    }
}
