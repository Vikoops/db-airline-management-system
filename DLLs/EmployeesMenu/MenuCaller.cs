using DLL_Behavior;
using System;

namespace EmployeesMenu
{
	public class MenuCaller : Dll_behavior
	{
		public MenuCaller(UserAccess userAccess, string methodKey) : base(userAccess, methodKey)
		{ }

		public override void Call(object sender, EventArgs e)
		{
			switch (_methodKey)
			{
				case "OpenEmployeesForm": new EmployeesListForm(_userAccess).ShowDialog(); break;
				default: throw new Exception($"Ключ: {_methodKey} - не найден");
			}
		}
	}
}
