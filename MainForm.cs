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

namespace AirlineManager
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();

			if (Database.CurrentUser.Id == -1)
			{
				DialogsManager.ShowErrorMessage("Пользовать не авторизован");
				this.Close();
			}

			LoadMenu(Database.CurrentUser.Id);
		}

		private void LoadMenu(int userId)
		{
			MenuCreator menuCreator = new MenuCreator();

			var menuList = Database.Instance.GetUserMenuList(userId);
			var menu = menuCreator.MenuCreate(menuList);

			foreach (var item in menu)
				menuStrip1.Items.Add(item);
		}

		private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			LoginForm loginForm = new LoginForm();
			loginForm.Show();
		}

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
