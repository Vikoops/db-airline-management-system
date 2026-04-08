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

namespace JobsMenu
{
	public partial class JobsListForm : Form
	{
		public JobsListForm(UserAccess userAccess)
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
				JobForm jobForm = new JobForm();
				jobForm.ShowDialog();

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
					throw new Exception("Не выбрана должность");

				int id = (int)dataGridView1.SelectedRows[0].Cells[0].Value;
				var job = Database.Instance.GetJobsList().Find(j => j.Id == id);

				JobForm jobForm = new JobForm(job);
				jobForm.ShowDialog();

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
					throw new Exception("Не выбрана должность");

				int id = (int)dataGridView1.SelectedRows[0].Cells[0].Value;
				var job = Database.Instance.GetJobsList().Find(c => c.Id == id);

				Database.Instance.DeleteJob(job);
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
			var jobs = Database.Instance.GetJobsList();
			dataGridView1.Rows.Clear();

			foreach (var item in jobs)
				dataGridView1.Rows.Add(item.Id, item.Name);

		}
	}
}
