using EmployeeSystem.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeSystem.Views;

namespace EmployeeSystem.Views
{
    public partial class EmployeeList : Form, IEmployeeList
    {
        public EmployeeList()
        {
            InitializeComponent();
            var presenter = new EmployeePresenter(this);
        }

        public event EventHandler RefreshList;


        private void SetEmployeeList(IEnumerable<Employee> employees)
        {
            dataGridView1.DataSource = employees.ToList();
        }

        void IEmployeeList.SetEmployeeList(IEnumerable<Employee> employees)
        {
            SetEmployeeList(employees);
        }
    }
}
