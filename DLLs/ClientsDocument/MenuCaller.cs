using DLL_Behavior;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientsDocument
{
	public class MenuCaller : Dll_behavior
	{
		public MenuCaller(UserAccess userAccess, string methodKey) : base(userAccess, methodKey)
		{ }

		public override void Call(object sender, EventArgs e)
		{
			switch (_methodKey)
			{
				case "OpenClientsForm": new ClientsForm().ShowDialog(); break;
				default: throw new Exception($"Ключ: {_methodKey} - не найден");
			}
		}
	}
}
