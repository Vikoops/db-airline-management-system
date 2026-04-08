using DatabaseManagers;
using DLL_Behavior;
using System;
using System.Windows.Forms;

namespace AccessMenu
{
	public partial class AccessListForm : Form
	{
		public AccessListForm(UserAccess userAccess)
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
				AccessElementForm elementForm = new AccessElementForm();
				elementForm.ShowDialog();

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
				var access = Database.Instance.GetAccessList().Find(a => a.Id == id);

				AccessElementForm elementForm = new AccessElementForm(access);
				elementForm.ShowDialog();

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
					throw new Exception("Не выбрано");

				int id = (int)dataGridView1.SelectedRows[0].Cells[0].Value;
				Database.Instance.DeleteMenuAccess(id);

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
			var access = Database.Instance.GetAccessList();
			dataGridView1.Rows.Clear();

			foreach (var item in access)
				dataGridView1.Rows.Add(item.Id, item.Name, item.UserLogin, item.Read, item.Write, item.Edit, item.Delete);

		}

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
