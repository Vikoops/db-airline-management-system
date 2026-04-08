using DatabaseManagers;
using DLL_Behavior;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TicketsMenu
{
	public partial class TicketForm : Form
	{
		private int _currentId;
		private DateTime _buyDateTime;

		public TicketForm()
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
			this.Text = "Билеты. Добавление";

			_currentId = -1;
			button1.Click += new EventHandler(Create);
			button1.Text = "Добавить";

			var clients = Database.Instance.GetClientsList();
			var classes = Database.Instance.GetClasssList();
			var flights = Database.Instance.GetFlightsList();
			var airports = Database.Instance.GetAirportsList();
			var employees = Database.Instance.GetEmployeesList();

			comboBox1.DataSource = clients;
			comboBox1.SelectedIndex = -1;
			comboBox2.DataSource = flights;
			comboBox2.SelectedIndex = -1;
			comboBox2.SelectedValueChanged += LoadAirports;
			comboBox3.DataSource = classes;
			comboBox3.SelectedIndex = -1;
			comboBox5.DataSource = employees;
			comboBox5.SelectedIndex = -1;
		}

		private void LoadAirports(object sender, EventArgs e)
		{
			var flight = comboBox2.SelectedItem as FlightData;

			int routeId = flight.RouteId;
			var airports = Database.Instance.GetRoutePoints(routeId);

			comboBox4.DataSource = airports;
			comboBox4.SelectedIndex = -1;
		}

		private List<AirportData> Airports()
		{
			var flight = comboBox2.SelectedItem as FlightData;

			int routeId = flight.RouteId;
			var airports = Database.Instance.GetRoutePoints(routeId);

			return airports;
		}


		public TicketForm(TicketData ticketData)
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
			this.Text = "Билеты. Редактирование";

			button1.Click += new EventHandler(Edit);
			button1.Text = "Редактировать";

			_currentId = ticketData.Id;
			textBox1.Text = ticketData.Price.ToString();

			var clients = Database.Instance.GetClientsList();
			var classes = Database.Instance.GetClasssList();
			var flights = Database.Instance.GetFlightsList();
			var employees = Database.Instance.GetEmployeesList();

			comboBox1.DataSource = clients;
			comboBox1.SelectedIndex = clients.IndexOf(clients.Find(c => c.Id == ticketData.ClientId));
			comboBox2.DataSource = flights;
			comboBox2.SelectedValueChanged += LoadAirports;
			comboBox2.SelectedIndex = flights.IndexOf(flights.Find(f => f.Id == ticketData.FlightId));

			var airports = Airports();

			comboBox3.DataSource = classes;
			comboBox3.SelectedIndex = classes.IndexOf(classes.Find(c => c.Id == ticketData.ClassId));
			comboBox4.DataSource = airports;
			comboBox4.SelectedIndex = airports.IndexOf(airports.Find(a => a.Id == ticketData.AirportId));

			comboBox5.DataSource = employees;
			comboBox5.SelectedIndex = employees.IndexOf(employees.Find(e => e.Id == ticketData.EmployeeId));

			textBox1.Text = ticketData.Price.ToString();
			textBox2.Text = ticketData.SeatNumber.ToString();
			textBox3.Text = ticketData.CashBoxName.ToString();

			dateTimePicker1.Format = DateTimePickerFormat.Custom;
			dateTimePicker1.CustomFormat = "yyyy-MM-dd HH:mm";

			if (DateTime.TryParse(ticketData.StartDateTime, out DateTime loadedStartDateTime))
				dateTimePicker1.Value = loadedStartDateTime;

			dateTimePicker2.Format = DateTimePickerFormat.Custom;
			dateTimePicker2.CustomFormat = "yyyy-MM-dd HH:mm";

			if (DateTime.TryParse(ticketData.EndDateTime, out DateTime loadedEndDateTime))
				dateTimePicker2.Value = loadedEndDateTime;
			
			_buyDateTime = ticketData.BuyDate;
		}

		public void Create(object sender, EventArgs e)
		{
			try
			{
				if (!float.TryParse(textBox1.Text, out float price))
					throw new Exception("Цена - некорректный формат");

				if (comboBox1.SelectedIndex == -1)
					throw new Exception("Клиент - не выбрано");

				if (comboBox2.SelectedIndex == -1)
					throw new Exception("Полет - не выбрано");

				if (comboBox3.SelectedIndex == -1)
					throw new Exception("Класс - не выбрано");

				if (comboBox4.SelectedIndex == -1)
					throw new Exception("Аэропорт - не выбрано");

				if (comboBox5.SelectedIndex == -1)
					throw new Exception("Кассир - не выбрано");

				if (textBox2.Text == "")
					throw new Exception("Посадочное место - пусто");

				if (textBox3.Text == "")
					throw new Exception("Номер кассы - пусто");

				Database.Instance.AddTicket(new TicketData()
				{
					Price = price,
					ClientId = (comboBox1.SelectedItem as ClientData).Id,
					FlightId = (comboBox2.SelectedItem as FlightData).Id,
					ClassId = (comboBox3.SelectedItem as CatalogData).Id,
					AirportId = (comboBox4.SelectedItem as AirportData).Id,
					BuyDate = DateTime.Now,

					StartDateTime = dateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm:ss"),
					EndDateTime = dateTimePicker2.Value.ToString("yyyy-MM-dd HH:mm:ss"),

					EmployeeId = (comboBox5.SelectedItem as EmployeeData).Id,
					CashBoxName = textBox3.Text,
					SeatNumber = textBox2.Text,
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
				if (!float.TryParse(textBox1.Text, out float price))
					throw new Exception("Цена - некорректный формат");

				if (comboBox1.SelectedIndex == -1)
					throw new Exception("Клиент - не выбрано");

				if (comboBox2.SelectedIndex == -1)
					throw new Exception("Полет - не выбрано");

				if (comboBox3.SelectedIndex == -1)
					throw new Exception("Класс - не выбрано");

				if (comboBox4.SelectedIndex == -1)
					throw new Exception("Аэропорт - не выбрано");

				if (comboBox5.SelectedIndex == -1)
					throw new Exception("Кассир - не выбрано");

				if (textBox3.Text == "")
					throw new Exception("Номер кассы - пусто");

				if (textBox2.Text == "")
					throw new Exception("Посадочное место - пусто");

				Database.Instance.EditTicket(new TicketData()
				{
					Id = _currentId,
					Price = price,
					ClientId = (comboBox1.SelectedItem as ClientData).Id,
					FlightId = (comboBox2.SelectedItem as FlightData).Id,
					ClassId = (comboBox3.SelectedItem as CatalogData).Id,
					AirportId = (comboBox4.SelectedItem as AirportData).Id,

					BuyDate = _buyDateTime,

					StartDateTime = dateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm:ss"),
					EndDateTime = dateTimePicker2.Value.ToString("yyyy-MM-dd HH:mm:ss"),

					EmployeeId = (comboBox5.SelectedItem as EmployeeData).Id,
					CashBoxName = textBox3.Text,
					SeatNumber = textBox2.Text,
				});

				DialogsManager.ShowInformationMessage("Успешно изменено");
				this.Close();
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}
	}
}
