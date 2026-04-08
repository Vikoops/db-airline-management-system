
using System;

namespace DatabaseManagers
{
	public class TicketData : DataModel
	{
		public int ClientId { get; set;}
		public int FlightId { get; set; }
		public int RouteId { get; set; }
		public string RouteName { get; set; }
		public int ClassId { get; set; }
		public string ClassName { get; set; }
		public float Price { get; set; }
		public int AirportId { get; set; }
		public string AirportName { get;set; }
		public string ClientFullName { get; set; }

		public string StartDateTime { get; set; }
		public string EndDateTime { get; set; }
	
		public string CashBoxName { get; set; }
		public int EmployeeId { get; set; }

		public string SeatNumber { get; set; }

		public DateTime BuyDate { get; set; }
		public string BuyDateString => BuyDate.ToShortDateString();
	}
}
