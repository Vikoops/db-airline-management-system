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
	public partial class LoginForm : Form
	{
		public LoginForm()
		{
			InitializeComponent();
			textBox2.PasswordChar = '*';
		}

		/// <summary> Авторизация </summary>
		private void Login(object sender, EventArgs e)
		{
			try
			{
				UserData userData = new UserData()
				{ 
					Login = textBox1.Text,
					Password = textBox2.Text,
				};

				Database.Instance.UserAuthorization(userData);

				MainForm mainForm = new MainForm();
				this.Hide();
				mainForm.ShowDialog();
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}
		/// <summary> Регистрация </summary>
		private void Registration(object sender, EventArgs e)
		{
			try
			{
				UserData userData = new UserData()
				{
					Login = textBox1.Text,
					Password = textBox2.Text,
				};

				Database.Instance.UserRegistration(userData);
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}

		private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			Environment.Exit(0);
		}
	}
}
