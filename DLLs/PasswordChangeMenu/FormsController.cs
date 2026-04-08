using DLL_Behavior;
using System;

namespace PasswordChangeMenu
{
	public class FormsController : Dll_behavior
	{
		public FormsController(UserAccess userAccess, string methodKey) : base(userAccess, methodKey)
		{ }

		public override void Call(object sender, EventArgs e)
		{
			switch (_methodKey)
			{
				case "OpenForm": new ChangePasswordForm().ShowDialog(); break;
				default: throw new Exception($"Ключ: {_methodKey} - не найден");
			}
		}
	}
}
