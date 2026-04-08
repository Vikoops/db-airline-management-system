
namespace DatabaseManagers
{
	public class FlightData : DataModel
	{
		public int RouteId { get; set; }
		public string RouteName { get; set; }
		public int AirplaneId { get; set; }

		public string DateTime { get; set; }

		public override string ToString() => RouteName;
	}
}
