
using System.Xml.Linq;

namespace DatabaseManagers
{
	/// <summary> Информация о пользователе </summary>
	public class UserData : DataModel
	{
		public string Login { get; set; }
		public string Password { get; set; }

		public override string ToString() => Login;
	}
}
