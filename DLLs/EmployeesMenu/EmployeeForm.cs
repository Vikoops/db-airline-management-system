using DatabaseManagers;
using DLL_Behavior;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeesMenu
{
	public partial class EmployeeForm : Form
	{
		private int _currentId;

		public EmployeeForm()
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
			this.Text = "Работники. Добавление";

			_currentId = -1;
			button1.Click += new EventHandler(Create);
			button1.Text = "Добавить";

			var jobs = Database.Instance.GetJobsList();
			comboBox1.DataSource = jobs;
		}

		public EmployeeForm(EmployeeData employeeData)
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
			this.Text = "Работники. Редактирование";

			button1.Click += new EventHandler(Edit);
			button1.Text = "Редактировать";

			_currentId = employeeData.Id;

			textBox1.Text = employeeData.FullName;
			var jobs = Database.Instance.GetJobsList();

			comboBox1.DataSource = jobs;
			comboBox1.SelectedIndex = jobs.IndexOf(jobs.Find(j => j.Id == employeeData.JobId));
		}

		public void Create(object sender, EventArgs e)
		{
			try
			{
				EmployeeData employeeData = new EmployeeData()
				{
					FullName = textBox1.Text,
					JobId = (comboBox1.SelectedItem as CatalogData).Id
				};

				Database.Instance.AddEmployee(employeeData);

				DialogsManager.ShowInformationMessage("Успешно добавлено");
				this.Close();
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
				EmployeeData employeeData = new EmployeeData()
				{
					Id = _currentId,
					FullName = textBox1.Text,
					JobId = (comboBox1.SelectedItem as CatalogData).Id
				};

				Database.Instance.EditEmployee(employeeData);

				DialogsManager.ShowInformationMessage("Успешно изменено");
				this.Close();
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}

        private void EmployeeForm_Load(object sender, EventArgs e)
        {

        }
    }
}
