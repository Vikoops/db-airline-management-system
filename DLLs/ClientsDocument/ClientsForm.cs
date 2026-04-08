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
using DataExport;

namespace ClientsDocument
{
	public partial class ClientsForm : Form
	{
		public ClientsForm()
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;

			LoadData();
		}

		private void LoadData()
		{
			var clients = Database.Instance.GetClientsList();
			dataGridView1.Rows.Clear();

			foreach (var item in clients)
			{
				string[] clientFullName = item.FullName.Split(' ');
				dataGridView1.Rows.Add(item.Id, $"{clientFullName[0]}.{clientFullName[1][0]}.{clientFullName[2][0]}", $"{item.IdNumber}", item.TicketsCount, item.TicketsSumPrice);
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				DocumentCreator.Instance().CreateClientsDocument(Database.Instance.GetClientsList());
				DialogsManager.ShowInformationMessage("Документ успешно создан");
			}
			catch (Exception ex)
			{
				DialogsManager.ShowErrorMessage(ex.Message);
			}
		}

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
