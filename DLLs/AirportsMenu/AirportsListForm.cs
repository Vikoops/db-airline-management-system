using DatabaseManagers;
using DLL_Behavior;
using System;
using System.Windows.Forms;

namespace AirportsMenu
{
	public partial class AirportsListForm : Form
	{
		public AirportsListForm(UserAccess userAccess)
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
				AirportForm airportForm = new AirportForm();
				airportForm.ShowDialog();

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
				var airport = Database.Instance.GetAirportsList().Find(a => a.Id == id);

				AirportForm airportForm = new AirportForm(airport);
				airportForm.ShowDialog();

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
				var airport = Database.Instance.GetAirportsList().Find(a => a.Id == id);
				Database.Instance.DeleteAirport(airport);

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
			var airports = Database.Instance.GetAirportsList();
			dataGridView1.Rows.Clear();

			foreach (var item in airports)
				dataGridView1.Rows.Add(item.Id, item.CityName, item.Name);

		}

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
