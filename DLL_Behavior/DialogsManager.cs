using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DLL_Behavior
{
	public class DialogsManager
	{
		public static void ShowMessage(string message) => MessageBox.Show(message, "");
		public static void ShowErrorMessage(string message) => MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
		public static void ShowInformationMessage(string message) => MessageBox.Show(message, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
		public static bool ShowQuestionMessage(string question, string title = "Вопрос") => (MessageBox.Show(question, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question)) == DialogResult.OK;

		public static void OpenForm(Form form) => form.ShowDialog();
	}
}
