using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseManagers
{
	public class EmployeeData : DataModel
	{
		public string FullName { get; set; }
		public int JobId { get; set; }
		public string JobName { get; set; }

		public override string ToString()
		{
			string[] clientFullName = FullName.Split(' ');
			return $"{clientFullName[0]}.{clientFullName[1][0]}.{clientFullName[2][0]}";
		}
	}
}
