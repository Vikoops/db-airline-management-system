using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DatabaseManagers;
using DataExport;
using DLL_Behavior;

namespace AirlinersDocument
{
	public partial class AirlinersForm : Form
	{
		public AirlinersForm()
		{
			InitializeComponent();
			this.MaximizeBox = false;
			this.MaximumSize = this.Size;
			this.MinimumSize = this.Size;

			LoadTable();
		}

		private void LoadTable()
		{
			var airliners = Database.Instance.GetAirliners();
			dataGridView1.Rows.Clear();

			foreach (var item in airliners)
			{
				dataGridView1.Rows.Add(item.Id, item.TypeName, item.AirportName, item.Date.ToShortDateString());
			}

		}

		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				DocumentCreator.Instance().CreateAirlinersDocument(Database.Instance.GetAirliners());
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
