using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using DLL_Behavior;

namespace AirlineManager
{
	public class DllLoader
	{
		public static Dll_behavior LoadFormFromDLL(string dllName, string className, string key, UserAccess menuAccess)
		{
			string fullTypeName = dllName + "." + className;
			Assembly assembly = Assembly.LoadFrom(dllName + ".dll");

			Type type = assembly.GetType(fullTypeName);
			object instance = Activator.CreateInstance(type, menuAccess, key);

			if (instance is Dll_behavior presenter)
				return presenter;

			throw new Exception($"Ошибка загрузки файла: {dllName}.dll");

		}
	}
}
