using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Domain.Commands;
using Domain.Models;
using Domain.Queries;
using IPT102LaroscainWPF.Commands;
using IPT102LaroscainWPF.Services;

namespace IPT102LaroscainWPF.ViewModels
{
    public class AddEmployeeViewModel : BaseViewModel
    {
        private readonly ICreateCommand _createEmployee;
        private readonly IGetAllEmployee _getAllEmployee;
        private readonly IUpdateCommand _updateEmployee;
        private readonly IDeleteCommand _deleteEmployee;

        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _department = string.Empty;
        private string _position = string.Empty;
        private string _salary = string.Empty;
        private string _searchText = string.Empty;
        private bool _isEditMode = false;
        private int _currentEmployeeId;
        private readonly ObservableCollection<Employee> _allEmployees = new();

        public AddEmployeeViewModel(
            ICreateCommand createEmployee,
            IGetAllEmployee getAllEmployee,
            IUpdateCommand updateEmployee,
            IDeleteCommand deleteEmployee,
            INavigationService homeNavigationService)
        {
            _createEmployee = createEmployee;
            _getAllEmployee = getAllEmployee;
            _updateEmployee = updateEmployee;
            _deleteEmployee = deleteEmployee;

            Employees = new ObservableCollection<Employee>();

            SaveCommand    = new AddEmployee(this);
            UpdateCommand  = new UpdateEmployeeCommand(this);
            DeleteCommand  = new DeleteCommand(this);
            EditCommand    = new EditEmployeeCommand(this);
            CancelCommand  = new OpenHomeCommand(homeNavigationService);

            _ = LoadEmployeesAsync();
        }

        public ObservableCollection<Employee> Employees { get; }

        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(nameof(FirstName)); }
        }

        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(nameof(LastName)); }
        }

        public string Department
        {
            get => _department;
            set { _department = value; OnPropertyChanged(nameof(Department)); }
        }

        public string Position
        {
            get => _position;
            set { _position = value; OnPropertyChanged(nameof(Position)); }
        }

        public string Salary
        {
            get => _salary;
            set { _salary = value; OnPropertyChanged(nameof(Salary)); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(nameof(SearchText)); FilterEmployees(); }
        }

        public bool IsEditMode
        {
            get => _isEditMode;
            set
            {
                _isEditMode = value;
                OnPropertyChanged(nameof(IsEditMode));
                OnPropertyChanged(nameof(IsAddMode));
                OnPropertyChanged(nameof(SaveButtonText));
            }
        }

        public bool IsAddMode => !IsEditMode;
        public string SaveButtonText => IsEditMode ? "Update" : "Save";

        public ICommand SaveCommand   { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand   { get; }
        public ICommand CancelCommand { get; }

        public async void SaveEmployee()
        {
            if (IsEditMode) { await UpdateEmployee(); return; }

            try
            {
                var employee = new Employee
                {
                    FirstName  = FirstName,
                    LastName   = LastName,
                    Department = Department,
                    Position   = Position,
                    Salary     = decimal.TryParse(Salary, out var s) ? s : 0
                };

                await _createEmployee.ExecuteAsync(employee);
                ClearForm();
                await LoadEmployeesAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error saving: {ex.Message}", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        public async Task UpdateEmployee()
        {
            try
            {
                var employee = new Employee
                {
                    EmployeeId = _currentEmployeeId,
                    FirstName  = FirstName,
                    LastName   = LastName,
                    Department = Department,
                    Position   = Position,
                    Salary     = decimal.TryParse(Salary, out var s) ? s : 0
                };

                await _updateEmployee.ExecuteAsync(employee);
                ClearForm();
                IsEditMode = false;
                await LoadEmployeesAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error updating: {ex.Message}", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        public async void DeleteEmployee(Employee employee)
        {
            try
            {
                await _deleteEmployee.ExecuteAsync(employee);
                await LoadEmployeesAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error deleting: {ex.Message}", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        public void LoadEmployeeForEdit(Employee employee)
        {
            _currentEmployeeId = employee.EmployeeId;
            FirstName  = employee.FirstName;
            LastName   = employee.LastName;
            Department = employee.Department;
            Position   = employee.Position;
            Salary     = employee.Salary.ToString();
            IsEditMode = true;
        }

        private void ClearForm()
        {
            FirstName  = string.Empty;
            LastName   = string.Empty;
            Department = string.Empty;
            Position   = string.Empty;
            Salary     = string.Empty;
            IsEditMode = false;
            _currentEmployeeId = 0;
        }

        private async Task LoadEmployeesAsync()
        {
            var employees = await _getAllEmployee.ExecuteAsync();

            _allEmployees.Clear();
            Employees.Clear();

            if (employees != null)
            {
                foreach (var e in employees)
                {
                    _allEmployees.Add(e);
                    Employees.Add(e);
                }
            }
        }

        private void FilterEmployees()
        {
            Employees.Clear();

            var source = string.IsNullOrWhiteSpace(SearchText)
                ? _allEmployees
                : _allEmployees.Where(e =>
                    e.FirstName.Contains(SearchText, StringComparison.OrdinalIgnoreCase)  ||
                    e.LastName.Contains(SearchText, StringComparison.OrdinalIgnoreCase)   ||
                    e.Department.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    e.Position.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

            foreach (var e in source)
                Employees.Add(e);
        }
    }
}
