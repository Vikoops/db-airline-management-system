
namespace DatabaseManagers
{
	public class RoutePointData : DataModel
	{
		public int RouteId { get; set; }
		public int AirportId { get; set; }

		public int CityId { get; set; }
		public string CityName { get; set; }
	}
}
