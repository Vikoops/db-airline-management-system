using DatabaseManagers;
using DLL_Behavior;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RoutesMenu
{
	public partial class RouteForm : Form
	{
		private int _currentId;
		private List<AirportData> _routePoints;

		public RouteForm()
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
			this.Text = "Маршруты. Добавление";

			_currentId = -1;
			button1.Click += new EventHandler(Create);
			button1.Text = "Добавить";

			_routePoints = new List<AirportData>();

			LoadRoutePoints();
			LoadPoints();
		}

		public RouteForm(RouteData routeData)
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
			this.Text = "Маршруты. Редактирование";

			button1.Click += new EventHandler(Edit);
			button1.Text = "Редактировать";

			_currentId = routeData.Id;
			_routePoints = Database.Instance.GetRoutePoints(routeData.Id);

			textBox1.Text = routeData.Name;

			LoadRoutePoints();
			LoadPoints();
		}

		private void LoadRoutePoints()
		{
			var airports = _routePoints; 
			dataGridView1.Rows.Clear();

			foreach (var item in airports)
				dataGridView1.Rows.Add(item.Id, item.CityName, item.Name);
		}

		private void LoadPoints()
		{
			var airports = Database.Instance.GetAirportsList().Where(p => !_routePoints.Any(rp => rp.Id == p.Id));

			dataGridView2.Rows.Clear();

			foreach (var item in airports)
				dataGridView2.Rows.Add(item.Id, item.CityName, item.Name);
		}

		private void AddRoutePoint(object sender, EventArgs e)
		{
			if (dataGridView2.SelectedRows.Count == 0)
			{
				DialogsManager.ShowErrorMessage("Не выбран аэропорт");
				return;
			}

			var pointId = int.Parse(dataGridView2.SelectedRows[0].Cells[0].Value.ToString());
			var airport = Database.Instance.GetAirportsList().Where(p => !_routePoints.Any(rp => rp.Id == p.Id)).First(p => p.Id == pointId);

			_routePoints.Add(airport);
			LoadRoutePoints();
			LoadPoints();
		}

		private void RemoveRoutePoint(object sender, EventArgs e)
		{
			if (dataGridView1.SelectedRows.Count == 0)
			{
				DialogsManager.ShowErrorMessage("Не выбран аэропорт");
				return;
			}

			var pointId = int.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
			var airport = _routePoints.Find(p => p.Id == pointId);
			_routePoints.Remove(airport);
			LoadRoutePoints();
			LoadPoints();
		}

		public void Create(object sender, EventArgs e)
		{
			try
			{
				if (_routePoints.Count < 2)
					throw new Exception("Маршрут не может содержать меньше 2 пунктов");

				RouteData routeData = new RouteData()
				{
					Name = textBox1.Text,
				};

				Database.Instance.Add(routeData, _routePoints);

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
				if (_routePoints.Count < 2)
					throw new Exception("Маршрут не может содержать меньше 2 пунктов");

				RouteData routeData = new RouteData()
				{
					Id = _currentId,
					Name = textBox1.Text,
				};

				Database.Instance.Edit(routeData, _routePoints);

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
