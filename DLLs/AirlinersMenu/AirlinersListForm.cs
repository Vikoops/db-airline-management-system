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

namespace AirlinersMenu
{
	public partial class AirlinersListForm : Form
	{
		public AirlinersListForm(UserAccess userAccess)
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
				AirlinerForm form = new AirlinerForm();
				form.ShowDialog();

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
				var airliner = Database.Instance.GetAirliners().Find(c => c.Id == id);

				AirlinerForm form = new AirlinerForm(airliner);
				form.ShowDialog();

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
				var airliner = Database.Instance.GetAirliners().Find(c => c.Id == id);

				Database.Instance.Delete(airliner);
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
			var airliners = Database.Instance.GetAirliners();
			dataGridView1.Rows.Clear();

			foreach (var item in airliners)
			{
				dataGridView1.Rows.Add(item.Id, item.TypeName, item.AirportName, item.Date.ToShortDateString(), item.CityName, item.CheckDate);
			}

		}
    }
}
