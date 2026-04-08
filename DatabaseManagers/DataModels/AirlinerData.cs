
using System;

namespace DatabaseManagers
{
	public class AirlinerData : DataModel
	{
		public int TypeId { get; set; }
		public string TypeName { get; set; }

		public int AirportId { get; set; }
		public string AirportName { get; set; }
		public int CityId { get; set; }
		public string CityName { get; set; }

		public DateTime Date { get; set; }
		public DateTime CheckDate { get; set; }
		public byte[] ImageData { get; set; }

		public override string ToString() => $"{Id} {TypeName} {Date.ToShortDateString()}";
	}
}
