using DatabaseManagers;
using DataExport;
using DLL_Behavior;
using System;
using System.Windows.Forms;

namespace AirlinersMenu
{
	public partial class AirlinerForm : Form
	{
		private int _currentId;
		private byte[] _image;

		public AirlinerForm()
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;

			this.Text = "Самолеты. Добавление";
			_currentId = -1;
			button1.Click += new EventHandler(Create);
			button1.Text = "Добавить";

			var types = Database.Instance.GetTypesList();
			var airports = Database.Instance.GetAirportsList();

			comboBox1.DataSource = types;
			comboBox2.DataSource = airports;

			_image = null;
		}

		public AirlinerForm(AirlinerData airlinerData)
		{
			InitializeComponent(); 
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
			this.Text = "Самолеты. Редактирование";

			button1.Click += new EventHandler(Edit);
			button1.Text = "Редактировать";

			_currentId = airlinerData.Id;
			_image = airlinerData.ImageData;

			var types = Database.Instance.GetTypesList();
			var airports = Database.Instance.GetAirportsList();

			comboBox1.DataSource = types;
			comboBox1.SelectedIndex = types.IndexOf(types.Find(j => j.Id == airlinerData.TypeId));
			comboBox2.DataSource = airports;
			comboBox2.SelectedIndex = airports.IndexOf(airports.Find(a => a.Id == airlinerData.AirportId));

			dateTimePicker1.Value = airlinerData.Date;
			dateTimePicker2.Value = airlinerData.CheckDate;

			ImageLoader.DisplayImageFromDatabase(pictureBox1, airlinerData.ImageData);
		}

		private void LoadPhoto(object sender, EventArgs e)
		{
			var image = ImageLoader.UploadImage();
			_image = image;
			ImageLoader.DisplayImageFromDatabase(pictureBox1, image);
		}

		public void Create(object sender, EventArgs e)
		{
			try
			{
				if (comboBox1.SelectedIndex == -1)
					throw new Exception("Тип не выбран");

				if (comboBox2.SelectedIndex == -1)
					throw new Exception("Аэропорт не выбран");

				AirlinerData airlinerData = new AirlinerData()
				{ 
					TypeId = (comboBox1.SelectedItem as CatalogData).Id,
					AirportId = (comboBox2.SelectedItem as AirportData).Id,

					Date = dateTimePicker1.Value,
					CheckDate = dateTimePicker2.Value,
					ImageData = _image,
				};

				Database.Instance.Add(airlinerData);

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
					throw new Exception("Тип не выбран");

				if (comboBox2.SelectedIndex == -1)
					throw new Exception("Аэропорт не выбран");

				AirlinerData airlinerData = new AirlinerData()
				{
					Id = _currentId,

					TypeId = (comboBox1.SelectedItem as CatalogData).Id,
					AirportId = (comboBox2.SelectedItem as AirportData).Id,

					Date = dateTimePicker1.Value,
					CheckDate = dateTimePicker2.Value,
					ImageData = _image,
				};

				Database.Instance.Edit(airlinerData);

				DialogsManager.ShowInformationMessage("Успешно изменено");
				this.Close();
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}

        private void AirlinerForm_Load(object sender, EventArgs e)
        {

        }
    }
}
