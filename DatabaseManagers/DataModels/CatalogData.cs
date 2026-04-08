
namespace DatabaseManagers
{
	/// <summary> Хранение данных о каком-либо экземляре справочника </summary>
	public class CatalogData : DataModel
	{
		public string Name { get; set; }

		public override string ToString() => Name;
	}
}
