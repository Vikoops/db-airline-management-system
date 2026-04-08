
namespace DatabaseManagers
{
	public class RouteData : CatalogData
	{
		public int PointCount { get; set; }

		public override string ToString() => $"{Name}";
	}
}
