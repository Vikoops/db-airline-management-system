
namespace DatabaseManagers
{
	public class AirportData : CatalogData
	{
		public int CityId { get; set; }
		public string CityName { get; set; }

		public override string ToString() => $"{Name}-{CityName}";
	}
}
