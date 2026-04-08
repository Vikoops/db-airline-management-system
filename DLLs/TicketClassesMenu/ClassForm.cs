using DatabaseManagers;
using DLL_Behavior;
using System;
using System.Windows.Forms;

namespace TicketClassesMenu
{
	public partial class ClassForm : Form
	{
		private int _currentId;

		public ClassForm()
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
			this.Text = "Классы. Добавление";

			_currentId = -1;
			button1.Click += new EventHandler(Create);
			button1.Text = "Добавить";
		}

		public ClassForm(CatalogData catalogData)
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
			this.Text = "Классы. Редактирование";

			button1.Click += new EventHandler(Edit);
			button1.Text = "Редактировать";

			_currentId = catalogData.Id;
			textBox1.Text = catalogData.Name;
		}

		public void Create(object sender, EventArgs e)
		{
			try
			{
				Database.Instance.AddClass(new CatalogData()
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
				Database.Instance.EditClass(new CatalogData()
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
	}
}
