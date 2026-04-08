
namespace DatabaseManagers
{
	/// <summary> Информация о меню и доступе к нему пользователя </summary>
	public class MenuData : DataModel
	{
		public int MenuId { get; set; }
		public string Name { get; set; }
		public string DLL { get; set; }
		public string Key { get; set; }
		public int MenuParentId { get; set; }

		public int UserId { get; set; }
		public string UserLogin { get; set; }

		public bool Read { get; set; }
		public bool Write { get; set; }
		public bool Edit { get; set; }
		public bool Delete { get; set; }

		public bool Default { get; set; }

		public override string ToString() => Name;

	}
}
