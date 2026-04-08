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

namespace TicketsMenu
{
	public partial class TicketsListForm : Form
	{
		public TicketsListForm(UserAccess userAccess)
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;

			button1.Enabled = userAccess.Write;
			button2.Enabled = userAccess.Edit;
			button3.Enabled = userAccess.Delete;

			LoadTable();
		}

		public void Create(object sender, EventArgs e)
		{
			try
			{
				TicketForm ticketForm = new TicketForm();
				ticketForm.ShowDialog();

				LoadTable();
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
				if (dataGridView1.SelectedRows.Count == 0)
					throw new Exception("Не выбрано");

				int id = (int)dataGridView1.SelectedRows[0].Cells[0].Value;
				var ticket = Database.Instance.GetTicketsList().Find(c => c.Id == id);

				TicketForm ticketForm = new TicketForm(ticket);
				ticketForm.ShowDialog();

				LoadTable();
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}

		public void Delete(object sender, EventArgs e)
		{
			try
			{
				if (dataGridView1.SelectedRows.Count == 0)
					throw new Exception("Не выбрано");

				int id = (int)dataGridView1.SelectedRows[0].Cells[0].Value;
				var ticket = Database.Instance.GetTicketsList().Find(c => c.Id == id);

				if (!DialogsManager.ShowQuestionMessage("Вы уверены, что хотите удалить информацию о билете ?"))
					return;

				Database.Instance.DeteleTicket(ticket);
				DialogsManager.ShowInformationMessage("Успешно удалено");
				LoadTable();
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}

		private void LoadTable()
		{
			var tickets = Database.Instance.GetTicketsList();


			dataGridView1.Rows.Clear();

			foreach (var item in tickets)
			{
				string[] clientFullName = item.ClientFullName.Split(' ');
				dataGridView1.Rows.Add(item.Id, $"{clientFullName[0]}.{clientFullName[1]}.{clientFullName[2]}", $"{item.AirportName} - {item.RouteName}", item.SeatNumber, item.ClassName, item.Price);
			}

		}
	}
}
