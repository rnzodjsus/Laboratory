using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApplications
{
    public partial class Form1 : Form
    {
        private List<Employee> employees = new List<Employee>();
        public Form1()
        {
            InitializeComponent();
        }
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            
            Employee emp = new Employee(
                txtEmployeeID.Text,
                txtFirstName.Text,
                txtLastName.Text,
                txtPosition.Text
            );

            
            employees.Add(emp);

            
            dgvEmployeeList.DataSource = null;
            dgvEmployeeList.DataSource = employees;

            
            txtEmployeeID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPosition.Clear();
        }
    }
}
    
