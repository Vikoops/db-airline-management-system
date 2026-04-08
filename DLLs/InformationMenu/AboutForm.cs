using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InformationMenu
{
	public partial class AboutForm : Form
	{
		public AboutForm()
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
		}

        private void AboutForm_Load(object sender, EventArgs e)
        {
            // Создаем Label для отображения текста
            Label aboutLabel = new Label();

            // Устанавливаем текст для отображения
            aboutLabel.Text = "Данная программа является фрагментом информационной системы авиакомпании\r\nЛицензия: бесплатная программа для некоммерческого использования. \r\nАвтор: Шитц Данил Александрович, 2023 г.\r\nОбъектно-ориентированный язык программирования – C#;\r\nТехнология пользовательского интерфейса – Windows Forms\r\nСреда разработки программного обеспечения – Microsoft Visual Studio 2022;\r\nРеляционная система управления базами данных – SQLite.\r\n";

            // Автоматическая настройка размеров Label в соответствии с размером текста
            aboutLabel.AutoSize = true;

            // Задаем положение Label на форме
            aboutLabel.Location = new System.Drawing.Point(10, 10);

            // Добавляем Label на форму
            this.Controls.Add(aboutLabel);

        }
    }
}
