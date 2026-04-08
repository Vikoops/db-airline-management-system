using DatabaseManagers;
using System;
using System.Collections.Generic;
using WinForms = System.Windows.Forms;

namespace DataExport
{
	public class DocumentCreator
	{
		private static DocumentCreator _instance;

		// Получение экземпляра класса DocumentMaster (реализация паттерна Singleton)
		public static DocumentCreator Instance()
		{
			if (_instance == null)
				_instance = new DocumentCreator();

			return _instance;
		}

		private DocumentCreator()
		{ }

		/// <summary>
		/// Выбор директории для сохранения документов
		/// </summary>
		/// <returns>Путь к выбранной директории</returns>
		private string GetFolder()
		{
			WinForms.FolderBrowserDialog folderBrowser = new WinForms.FolderBrowserDialog();
			WinForms.DialogResult result = folderBrowser.ShowDialog();

			if (result != WinForms.DialogResult.OK)
				throw new Exception("Папка не выбрана");

			if (!string.IsNullOrWhiteSpace(folderBrowser.SelectedPath))
				return folderBrowser.SelectedPath;

			throw new Exception("Папка имеет некорректный формат");
		}

		/// <summary>
		/// Создание документа в формате excel
		/// </summary>
		public void CreateClientsDocument(List<ClientData> clientsList)
		{
			ExcelDocumentCreator excelDocumentCreator = new ExcelDocumentCreator();

			string[] titles = new string[] { "ID", "ФИО", "Билетов куплено", "Сумма", "Документ Серия и номер", "Выдан", };

			string[,] data = new string[clientsList.Count, titles.Length];

			// Заполняем данные для таблицы
			for (int i = 0; i < clientsList.Count; i++)
			{
				var item = clientsList[i];

				data[i, 0] = item.Id.ToString();
				data[i, 1] = item.FullName.ToString();
				data[i, 2] = item.TicketsCount.ToString();
				data[i, 3] = item.TicketsSumPrice.ToString();
				data[i, 4] = item.IdNumber.ToString();
				data[i, 5] = item.IdInfo.ToString();
			}

			string filePath = GetFolder();
			excelDocumentCreator.ExportDataToExcel(titles, data, filePath, "КлиентыВыписка");
		}

		/// <summary>
		/// Создание документа в формате excel
		/// </summary>
		public void CreateAirlinersDocument(List<AirlinerData> airlinersList)
		{
			ExcelDocumentCreator excelDocumentCreator = new ExcelDocumentCreator();

			string[] titles = new string[] { "ID", "Тип самолета", "Дата ввода в эксплуатацию", "Дата тех. проверки", "Текущий аэропорт", "Город"};

			string[,] data = new string[airlinersList.Count, titles.Length];

			// Заполняем данные для таблицы
			for (int i = 0; i < airlinersList.Count; i++)
			{
				var item = airlinersList[i];

				data[i, 0] = item.Id.ToString();
				data[i, 1] = item.TypeName.ToString();
				data[i, 2] = item.Date.ToShortDateString();
				data[i, 3] = item.CheckDate.ToShortDateString();
				data[i, 4] = item.AirportName.ToString();
				data[i, 5] = item.CityName.ToString();
			}

			string filePath = GetFolder();
			excelDocumentCreator.ExportDataToExcel(titles, data, filePath, "СамолетыВыписка");
		}
	}
}
