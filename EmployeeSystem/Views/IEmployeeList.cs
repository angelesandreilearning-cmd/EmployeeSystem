using EmployeeSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeSystem.Views
{
    public interface IEmployeeList 
    {
        void SetEmployeeList(IEnumerable<Employee> employees);
        event EventHandler RefreshList;
    }
}
