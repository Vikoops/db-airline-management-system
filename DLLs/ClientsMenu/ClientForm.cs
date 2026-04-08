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

namespace ClientsMenu
{
	public partial class ClientForm : Form
	{
		private int _currentId;

		public ClientForm()
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
			this.Text = "Клиенты. Добавление";

			_currentId = -1;
			button1.Click += new EventHandler(Create);
			button1.Text = "Добавить";
		}

		public ClientForm(ClientData clientData)
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
			this.Text = "Клиенты. Редактирование";

			button1.Click += new EventHandler(Edit);
			button1.Text = "Редактировать";

			_currentId = clientData.Id;

			textBox1.Text = clientData.FullName;
			textBox2.Text = clientData.IdNumber;
			textBox4.Text = clientData.IdInfo;

			dateTimePicker1.Value = clientData.IdDate;
		}

		private void DataChecked(ClientData clientData)
		{
			if (clientData.IdNumber == "")
				throw new Exception("Серия и паспорт - пусто");

			string idNumber = clientData.IdNumber;

			if (idNumber.Split(' ').Length != 2)
				throw new Exception("Серия и номер - необходимый формат '9999 99999'");

			string[] data = idNumber.Split(' ');

			Regex seriesRegex = new Regex(@"^\d{4}$");
			Regex numberRegex = new Regex(@"^\d{6}$");

			if (!seriesRegex.IsMatch(data[0]) || !numberRegex.IsMatch(data[1]))
				throw new Exception("Серия и номер - необходимый формат '9999 99999'");
		}

		public void Create(object sender, EventArgs e)
		{
			try
			{
				ClientData clientData = new ClientData()
				{
					FullName = textBox1.Text,
					IdNumber = textBox2.Text,
					IdInfo = textBox4.Text,
					IdDate = dateTimePicker1.Value,
				};

				DataChecked(clientData);
				Database.Instance.AddClient(clientData);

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
				ClientData clientData = new ClientData()
				{
					Id = _currentId,
					FullName = textBox1.Text,
					IdNumber = textBox2.Text,
					IdInfo = textBox4.Text,
					IdDate = dateTimePicker1.Value,
				};

				DataChecked(clientData);
				Database.Instance.EditClient(clientData);

				DialogsManager.ShowInformationMessage("Успешно изменено");
				this.Close();
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}

        private void ClientForm_Load(object sender, EventArgs e)
        {

        }
    }
}
