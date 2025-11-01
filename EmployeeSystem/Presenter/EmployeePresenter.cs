using EmployeeSystem.Data;
using EmployeeSystem.Model;
using EmployeeSystem.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeSystem
{
    public class EmployeePresenter
    {
        private readonly IEmployeeList _view;
        private readonly EmployeeRepository _repository;

        public EmployeePresenter(IEmployeeList view)
        { 
          this._view = view;
            this._repository = new EmployeeRepository();
            this._view.RefreshList += OnRefreshList;
            LoadEmployees();
        }
        private void LoadEmployees()
        {
            var employees = _repository.GetEmployees();
            _view.SetEmployeeList(employees);
        }

        private void OnRefreshList(object sender, EventArgs e)
        {
            LoadEmployees();
        }
    }
}
