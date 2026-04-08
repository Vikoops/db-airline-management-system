using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseManagers
{
	public class RequestHandler
	{
		private DataTable _table;
		private int _rowNumber;

		public int TableRowsCount => _table.Rows.Count;

		public RequestHandler(DataTable table)
		{
			_table = table;
			_rowNumber = 0;
		}

		public void SetRow(int rowNum)
		{
			_rowNumber = rowNum;
		}

		public T GetValue<T>(string key)
		{
			var value = _table.Rows[_rowNumber][key];

			if (value == DBNull.Value || value == null)
				return default;

			return (T)Convert.ChangeType(value, typeof(T));
		}
	}
}
