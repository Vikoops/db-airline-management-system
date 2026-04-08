using DatabaseManagers;
using DLL_Behavior;
using System;
using System.Windows.Forms;

namespace CitiesMenu
{
	public partial class CitiesListForm : Form
	{
		public CitiesListForm(UserAccess userAccess)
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
				CityForm cityForm = new CityForm();
				cityForm.ShowDialog();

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
					throw new Exception("Не выбран город");

				int id = (int)dataGridView1.SelectedRows[0].Cells[0].Value;
				var city = Database.Instance.GetCitiesList().Find(c => c.Id == id);

				CityForm cityForm = new CityForm(city);
				cityForm.ShowDialog();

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
					throw new Exception("Не выбран город");

				int id = (int)dataGridView1.SelectedRows[0].Cells[0].Value;
				var city = Database.Instance.GetCitiesList().Find(c => c.Id == id);

				Database.Instance.DeleteCity(city);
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
			var cities = Database.Instance.GetCitiesList();
			dataGridView1.Rows.Clear();

            foreach (var item in cities)
				dataGridView1.Rows.Add(item.Id, item.Name);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
