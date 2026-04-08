using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DatabaseManagers;
using DLL_Behavior;

namespace CitiesMenu
{
	public partial class CityForm : Form
	{
		private int _currentId;

		public CityForm()
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
			this.Text = "Город. Добавление";

			_currentId = -1;
			button1.Click += new EventHandler(Create);
			button1.Text = "Добавить";
		}

		public CityForm(CatalogData catalogData)
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
			this.Text = "Город. Редактирование";

			button1.Click += new EventHandler(Edit);
			button1.Text = "Редактировать";

			_currentId = catalogData.Id;
			textBox1.Text = catalogData.Name;
		}

		public void Create(object sender, EventArgs e)
		{
			try
			{
				Database.Instance.AddCity(new CatalogData()
				{ 
					Name = textBox1.Text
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
				Database.Instance.EditCity(new CatalogData()
				{
					Id = _currentId,
					Name = textBox1.Text,
				});

				DialogsManager.ShowInformationMessage("Успешно изменено");
				this.Close();
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}

        private void CityForm_Load(object sender, EventArgs e)
        {

        }
    }
}
