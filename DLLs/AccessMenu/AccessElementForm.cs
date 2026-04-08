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

namespace AccessMenu
{
	public partial class AccessElementForm : Form
	{
		private int _accessId;

		public AccessElementForm()
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;

			LoadData();
			_accessId = -1;

			this.Text = "Новый доступ";
			button1.Text = "Открыть";
			button1.Click += new EventHandler(Create);
		}

		public AccessElementForm(MenuData menuData)
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;

			LoadData();
			_accessId = menuData.Id;

			this.Text = "Редактирование доступа";
			button1.Text = "Редактировать";
			button1.Click += new EventHandler(Edit);

			var users = Database.Instance.GetUsersList();
			var menus = Database.Instance.GetMenuList().Where(m => m.DLL != null).ToList();

			comboBox1.SelectedIndex = users.IndexOf(users.FirstOrDefault(u => u.Id == menuData.UserId));
			comboBox2.SelectedIndex = menus.IndexOf(menus.FirstOrDefault(m => m.MenuId == menuData.MenuId));

			checkBox1.Checked = menuData.Read;
			checkBox2.Checked = menuData.Write;
			checkBox3.Checked = menuData.Edit;
			checkBox4.Checked = menuData.Delete;
		}

		private void LoadData()
		{
			comboBox1.DataSource = Database.Instance.GetUsersList();
			comboBox1.SelectedIndex = -1;

			comboBox2.DataSource = Database.Instance.GetMenuList().Where(m => m.DLL != null).ToList();
			comboBox2.SelectedIndex = -1;
		}

		public void Create(object sender, EventArgs e)
		{
			try
			{
				if (comboBox1.SelectedIndex == -1)
					throw new Exception("Пользователь не выбран");

				if (comboBox2.SelectedIndex == -1)
					throw new Exception("Меню не выбрано");

				MenuData menuData = new MenuData()
				{
					UserId= (comboBox1.SelectedItem as UserData).Id,
					MenuId = (comboBox2.SelectedItem as MenuData).MenuId,
					Read = checkBox1.Checked,
					Write = checkBox2.Checked,
					Edit = checkBox3.Checked,
					Delete = checkBox4.Checked,
				};

				Database.Instance.AddMenuAccess(menuData);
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
					throw new Exception("Пользователь не выбран");

				if (comboBox2.SelectedIndex == -1)
					throw new Exception("Меню не выбрано");

				MenuData menuData = new MenuData()
				{
					Id = _accessId,
					UserId = (comboBox1.SelectedItem as UserData).Id,
					MenuId = (comboBox2.SelectedItem as MenuData).MenuId,
					Read = checkBox1.Checked,
					Write = checkBox2.Checked,
					Edit = checkBox3.Checked,
					Delete = checkBox4.Checked,
				};

				Database.Instance.EditMenuAccess(menuData);
				DialogsManager.ShowInformationMessage("Успешно изменено");
				this.Close();
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}

        private void AccessElementForm_Load(object sender, EventArgs e)
        {

        }
    }
}
