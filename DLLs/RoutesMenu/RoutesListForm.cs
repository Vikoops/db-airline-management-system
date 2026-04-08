using DatabaseManagers;
using DLL_Behavior;
using System;
using System.Windows.Forms;

namespace RoutesMenu
{
	public partial class RoutesListForm : Form
	{
		public RoutesListForm(UserAccess userAccess)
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
				RouteForm routeForm = new RouteForm();
				routeForm.ShowDialog();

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
				var route = Database.Instance.GetRoutes().Find(c => c.Id == id);

				RouteForm routeForm = new RouteForm(route);
				routeForm.ShowDialog();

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
				var route = Database.Instance.GetRoutes().Find(c => c.Id == id);

				Database.Instance.Delete(route);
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
			var routes = Database.Instance.GetRoutes();
			dataGridView1.Rows.Clear();

			foreach (var item in routes)
			{
				dataGridView1.Rows.Add(item.Id, item.Name, item.PointCount);
			}

		}
	}
}
