using DatabaseManagers;
using DLL_Behavior;
using System;
using System.Windows.Forms;

namespace PasswordChangeMenu
{
	public partial class ChangePasswordForm : Form
	{
		public ChangePasswordForm()
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;

			LoadData();
		}

		private void LoadData()
		{
			var user = Database.CurrentUser;
			user = Database.Instance.GetUser(user.Id);

			textBox1.ReadOnly = true;
			textBox1.Text = user.Login;
			textBox2.Text = user.Password;
		}

		private void ChangePassword(object sender, EventArgs e)
		{
			try
			{
				Database.Instance.UserPasswordChange(Database.CurrentUser.Id, textBox1.Text, textBox2.Text);
				DialogsManager.ShowInformationMessage("Пароль успешно изменен");
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}
	}
}
