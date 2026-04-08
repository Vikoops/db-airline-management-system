
using System;

namespace DatabaseManagers
{
	public class ClientData : DataModel
	{
		public string FullName { get; set; }
		public string IdNumber { get; set; }
		public string IdInfo { get; set; }
		public DateTime IdDate { get; set; }

		public float TicketsSumPrice { get; set; }
		public int TicketsCount { get; set; }

		public override string ToString() 
		{
			string[] clientFullName = FullName.Split(' ');
			return $"{clientFullName[0]} {clientFullName[1]} {clientFullName[2]}";
		}
	}
}
