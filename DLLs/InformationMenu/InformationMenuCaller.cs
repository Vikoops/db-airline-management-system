using System;
using DLL_Behavior;

namespace InformationMenu
{
	public class InformationMenuCaller : Dll_behavior
	{
		public InformationMenuCaller(UserAccess userAccess, string methodKey) : base(userAccess, methodKey)
		{ }

		public override void Call(object sender, EventArgs e)
		{
			switch (_methodKey)
			{
				case "OpenAboutForm": new AboutForm().ShowDialog(); break;
				case "OpenHelpForm": new HelpForm().ShowDialog(); break;
				default: throw new Exception($"Ключ: {_methodKey} - не найден");
			}
		}
	}
}
