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
	public partial class HelpForm : Form
	{
		public HelpForm()
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;
		}

        private void HelpForm_Load(object sender, EventArgs e)
        {
            // Создаем Label для отображения текста
            Label aboutLabel = new Label();

            // Устанавливаем текст для отображения
            aboutLabel.Text = "Пункты меню отображаются сверху. В зависимости от доступа, зависит какие пункты меню будут доступны.\nТак же от доступа будет зависеть возможность удалять, добавлять, редактировать\nДля просмотра и редактирования справочной информации, необходимо\n использовать пункт 'Справочники'\nТак же администратор может изменять доступ для каждого из пользователей ";

            // Автоматическая настройка размеров Label в соответствии с размером текста
            aboutLabel.AutoSize = true;

            // Задаем положение Label на форме
            aboutLabel.Location = new System.Drawing.Point(10, 10);

            // Добавляем Label на форму
            this.Controls.Add(aboutLabel);

        }
    }
}
