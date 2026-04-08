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

namespace TypesMenu
{
	public partial class TypesListForm : Form
	{
		public TypesListForm(UserAccess userAccess)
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
				TypeForm typeForm = new TypeForm();
				typeForm.ShowDialog();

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
					throw new Exception("Не выбран тип");

				int id = (int)dataGridView1.SelectedRows[0].Cells[0].Value;
				var type = Database.Instance.GetTypesList().Find(t => t.Id == id);

				TypeForm typeForm = new TypeForm(type);
				typeForm.ShowDialog();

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
					throw new Exception("Не выбран тип");

				int id = (int)dataGridView1.SelectedRows[0].Cells[0].Value;
				var type = Database.Instance.GetTypesList().Find(t => t.Id == id);

				Database.Instance.DeleteType(type);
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
			var jobs = Database.Instance.GetTypesList();
			dataGridView1.Rows.Clear();

			foreach (var item in jobs)
				dataGridView1.Rows.Add(item.Id, item.Name);

		}
	}
}
