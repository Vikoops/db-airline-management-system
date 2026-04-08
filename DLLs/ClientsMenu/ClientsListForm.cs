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

namespace ClientsMenu
{
	public partial class ClientsListForm : Form
	{
		public ClientsListForm(UserAccess userAccess)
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
				ClientForm clientForm = new ClientForm();
				clientForm.ShowDialog();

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
					throw new Exception("Не выбран клиент");

				int id = (int)dataGridView1.SelectedRows[0].Cells[0].Value;
				var client = Database.Instance.GetClientsList().Find(c => c.Id == id);

				ClientForm clientForm = new ClientForm(client);
				clientForm.ShowDialog();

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
				var client = Database.Instance.GetClientsList().Find(c => c.Id == id);

				Database.Instance.DeleteClient(client);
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
			var clients = Database.Instance.GetClientsList();
			dataGridView1.Rows.Clear();

			foreach (var item in clients)
			{
				string[] clientFullName = item.FullName.Split(' ');
				dataGridView1.Rows.Add(item.Id, $"{clientFullName[0]}.{clientFullName[1][0]}.{clientFullName[2][0]}", $"{item.IdNumber}");
			}

		}

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
