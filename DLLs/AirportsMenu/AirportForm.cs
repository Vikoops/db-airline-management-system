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

namespace AirportsMenu
{
	public partial class AirportForm : Form
	{
		private int _currentId;

		public AirportForm()
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;

			comboBox1.DataSource = Database.Instance.GetCitiesList();
			comboBox1.SelectedIndex = -1;
			_currentId = -1;

			this.Text = "Аэрпорты. Создание";
			button1.Click += new EventHandler(Create);
			button1.Text = "Добавить";
		}

		public AirportForm(AirportData airportData)
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;

			var cities = Database.Instance.GetCitiesList();
			comboBox1.DataSource = cities;
			comboBox1.SelectedIndex = cities.IndexOf(cities.Find(c => c.Id == airportData.CityId));
			_currentId = airportData.Id;

			this.Text = "Аэрпорты. Редактирование";
			button1.Click += new EventHandler(Edit);
			button1.Text = "Редактировать";
		}

		public void Create(object sender, EventArgs e)
		{
			try
			{
				if (comboBox1.SelectedIndex == -1)
					throw new Exception("Город не выбран");

				Database.Instance.AddAirport(new AirportData()
				{
					Name = textBox1.Text,
					CityId = (comboBox1.SelectedItem as CatalogData).Id,
				});

				DialogsManager.ShowInformationMessage("Успешно добавлено");
				this.Close();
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
				if (comboBox1.SelectedIndex == -1)
					throw new Exception("Город не выбран");

				Database.Instance.EditAirport(new AirportData()
				{
					Id = _currentId,
					Name = textBox1.Text,
					CityId = (comboBox1.SelectedItem as CatalogData).Id,
				});

				DialogsManager.ShowInformationMessage("Успешно изменено");
				this.Close();
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}

        private void AirportForm_Load(object sender, EventArgs e)
        {

        }
    }
}
