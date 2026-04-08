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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FlightsMenu
{
	public partial class FlightForm : Form
	{
		private int _currentId;
		private List<EmployeeData> _employees;

		public FlightForm()
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
			this.Text = "Полеты. Добавление";

			_currentId = -1;
			button1.Click += new EventHandler(Create);
			button1.Text = "Добавить";

			var routes = Database.Instance.GetRoutes();
			var airplanes = Database.Instance.GetAirliners();

			dateTimePicker1.Format = DateTimePickerFormat.Custom;
			dateTimePicker1.CustomFormat = "yyyy-MM-dd HH:mm";

			comboBox1.DataSource = airplanes;
			comboBox2.DataSource = routes;

			_employees = new List<EmployeeData>(0);
			LoadEmployees();
			LoadFlightEmployees();
		}

		public FlightForm(FlightData flightData)
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
			this.Text = "Полеты. Редактирование";

			button1.Click += new EventHandler(Edit);
			button1.Text = "Редактировать";

			_currentId = flightData.Id;

			var routes = Database.Instance.GetRoutes();
			var airplanes = Database.Instance.GetAirliners();

			dateTimePicker1.Format = DateTimePickerFormat.Custom;
			dateTimePicker1.CustomFormat = "yyyy-MM-dd HH:mm";

			if (DateTime.TryParse(flightData.DateTime, out DateTime loadedDateTime))
				dateTimePicker1.Value = loadedDateTime;

			comboBox1.DataSource = airplanes;
			comboBox1.SelectedIndex = airplanes.IndexOf(airplanes.Find(a => a.Id == flightData.AirplaneId));
			comboBox2.DataSource = routes;
			comboBox2.SelectedIndex = routes.IndexOf(routes.Find(r => r.Id == flightData.RouteId));

			_employees = Database.Instance.GetFlightEmployees(flightData.Id);
			LoadEmployees();
			LoadFlightEmployees();
		}

		public void Create(object sender, EventArgs e)
		{
			try
			{
				if (comboBox1.SelectedIndex == -1)
					throw new Exception("Самолет не выбран");

				if (comboBox2.SelectedIndex == -1)
					throw new Exception("Маршрут не выбран");

				DateTime selectedDateTime = dateTimePicker1.Value;

				FlightData flightData = new FlightData()
				{
					RouteId = (comboBox2.SelectedItem as RouteData).Id,
					AirplaneId = (comboBox1.SelectedItem as AirlinerData).Id,
					DateTime = selectedDateTime.ToString("yyyy-MM-dd HH:mm:ss"),
				};

				Database.Instance.AddFlight(flightData, _employees);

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
					throw new Exception("Самолет не выбран");

				if (comboBox2.SelectedIndex == -1)
					throw new Exception("Маршрут не выбран");

				DateTime selectedDateTime = dateTimePicker1.Value;

				FlightData flightData = new FlightData()
				{
					Id = _currentId,
					RouteId = (comboBox2.SelectedItem as RouteData).Id,
					AirplaneId = (comboBox1.SelectedItem as AirlinerData).Id,
					DateTime = selectedDateTime.ToString("yyyy-MM-dd HH:mm:ss"),
				};

				Database.Instance.EditFlight(flightData, _employees);

				DialogsManager.ShowInformationMessage("Успешно изменено");
				this.Close();
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}

		private void LoadEmployees()
		{
			var employees = _employees;
			dataGridView1.Rows.Clear();

			foreach (var item in employees)
				dataGridView1.Rows.Add(item.Id, item.FullName);
		}

		private void LoadFlightEmployees()
		{
			var airports = Database.Instance.GetEmployeesList().Where(p => !_employees.Any(rp => rp.Id == p.Id));

			dataGridView2.Rows.Clear();

			foreach (var item in airports)
				dataGridView2.Rows.Add(item.Id, item.FullName);
		}

		private void AddRoutePoint(object sender, EventArgs e)
		{
			if (dataGridView2.SelectedRows.Count == 0)
			{
				DialogsManager.ShowErrorMessage("Не выбран аэропорт");
				return;
			}

			var pointId = int.Parse(dataGridView2.SelectedRows[0].Cells[0].Value.ToString());
			var airport = Database.Instance.GetEmployeesList().Where(p => !_employees.Any(rp => rp.Id == p.Id)).First(p => p.Id == pointId);

			_employees.Add(airport);
			LoadEmployees();
			LoadFlightEmployees();
		}

		private void RemoveRoutePoint(object sender, EventArgs e)
		{
			if (dataGridView1.SelectedRows.Count == 0)
			{
				DialogsManager.ShowErrorMessage("Не выбран аэропорт");
				return;
			}

			var pointId = int.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
			var airport = _employees.Find(p => p.Id == pointId);
			_employees.Remove(airport);
			LoadEmployees();
			LoadFlightEmployees();
		}

	}
}
