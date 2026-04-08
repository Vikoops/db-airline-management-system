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

namespace FlightsMenu
{
	public partial class FlightsListForm : Form
	{
		public FlightsListForm(UserAccess userAccess)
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
				FlightForm flightForm = new FlightForm();
				flightForm.ShowDialog();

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
				var flight = Database.Instance.GetFlightsList().Find(c => c.Id == id);

				FlightForm flightForm = new FlightForm(flight);
				flightForm.ShowDialog();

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
				var flight = Database.Instance.GetFlightsList().Find(c => c.Id == id);

				if (!DialogsManager.ShowQuestionMessage("Вы уверены?", "Подтверждение"))
					return;

				Database.Instance.DeteleFlight(flight);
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
			var flights = Database.Instance.GetFlightsList();
			var airliners = Database.Instance.GetAirliners();
			dataGridView1.Rows.Clear();

			foreach (var item in flights)
			{
				var airliner = airliners.Find(a => a.Id == item.AirplaneId);
				dataGridView1.Rows.Add(item.Id, item.RouteName, airliner.ToString(), item.DateTime);
			}

		}
	}
}
