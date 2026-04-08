using DatabaseManagers;
using DLL_Behavior;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeesMenu
{
	public partial class EmployeesListForm : Form
	{
		public EmployeesListForm(UserAccess userAccess)
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;

			button1.Enabled = userAccess.Write;
			button2.Enabled = userAccess.Edit;
			button3.Enabled = userAccess.Delete;

			LoadTable();
		}

		public void Create(object sender, EventArgs e)
		{
			try
			{
				EmployeeForm employeeForm = new EmployeeForm();
				employeeForm.ShowDialog();

				LoadTable();
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}

		public void Edit(object sender, EventArgs e)
		{
			try
			{
				if (dataGridView1.SelectedRows.Count == 0)
					throw new Exception("Не выбрано");

				int id = (int)dataGridView1.SelectedRows[0].Cells[0].Value;
				var employee = Database.Instance.GetEmployeesList().Find(c => c.Id == id);

				EmployeeForm employeeForm = new EmployeeForm(employee);
				employeeForm.ShowDialog();

				LoadTable();
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}

		public void Delete(object sender, EventArgs e)
		{
			try
			{
				if (dataGridView1.SelectedRows.Count == 0)
					throw new Exception("Не выбрано"); ;

				int id = (int)dataGridView1.SelectedRows[0].Cells[0].Value;
				var employee = Database.Instance.GetEmployeesList().Find(c => c.Id == id);

				Database.Instance.DeleteEmployee(employee);
				DialogsManager.ShowInformationMessage("Успешно удалено");
				LoadTable();
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}

		private void LoadTable()
		{
			var employees = Database.Instance.GetEmployeesList();
			dataGridView1.Rows.Clear();

			foreach (var item in employees)
			{
				string[] clientFullName = item.FullName.Split(' ');
				dataGridView1.Rows.Add(item.Id, $"{clientFullName[0]}.{clientFullName[1][0]}.{clientFullName[2][0]}", $"{item.JobName}");
			}

		}

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
