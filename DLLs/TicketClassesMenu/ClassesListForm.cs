using DatabaseManagers;
using DLL_Behavior;
using System;
using System.Windows.Forms;

namespace TicketClassesMenu
{
	public partial class ClassesListForm : Form
	{
		public ClassesListForm(UserAccess userAccess)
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
				ClassForm classForm = new ClassForm();
				classForm.ShowDialog();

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
					throw new Exception("Не выбран класс");

				int id = (int)dataGridView1.SelectedRows[0].Cells[0].Value;
				var tickerClass = Database.Instance.GetClasssList().Find(c => c.Id == id);

				ClassForm classForm = new ClassForm(tickerClass);
				classForm.ShowDialog();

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
				var tickerClass = Database.Instance.GetClasssList().Find(c => c.Id == id);

				Database.Instance.DeleteClass(tickerClass);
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
			var jobs = Database.Instance.GetClasssList();
			dataGridView1.Rows.Clear();

			foreach (var item in jobs)
				dataGridView1.Rows.Add(item.Id, item.Name);

		}
	}
}
