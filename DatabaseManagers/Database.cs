using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SQLite;
using System.Linq;

namespace DatabaseManagers
{
	public class Database
	{
		#region SINGLETON

		private static Database _instance;
		public static Database Instance
		{
			get
			{
				if (_instance == null)
					_instance = new Database();

				return _instance;
			}
		}

		#endregion

		#region CONNECTION

		/// <summary> Cоединение с базой данных </summary>
		private SQLiteConnection _connection;

		#endregion

		public static UserData CurrentUser { get; private set; }

		private Database()
		{
			CurrentUser = new UserData()
			{
				Id = -1
			};

			string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
			_connection = new SQLiteConnection(connectionString);
		}

		#region DATABASE_COMMAND

		/// <summary> Выполнение запроса в базу данных </summary>
		public DataTable GetRequest(string requestString)
		{
			if (_connection.State != ConnectionState.Open)
				_connection.Open();

			if (_connection.State != ConnectionState.Open)
				throw new Exception("Не удается выполнить подключение");

			SQLiteDataAdapter adapter = new SQLiteDataAdapter(requestString, _connection);
			DataTable dataTable = new DataTable();
			adapter.Fill(dataTable);

			return dataTable;
		}

		/// <summary> Выполнение команды в базу данных </summary>
		public void ExecuteCommand(string command)
		{
			if (_connection.State != ConnectionState.Open)
				_connection.Open();

			if (_connection.State != ConnectionState.Open)
				throw new Exception("Не удается выполнить подключение");

			SQLiteCommand SqlCommand = new SQLiteCommand(command, _connection);
			SqlCommand.ExecuteNonQuery();
		}

		/// <summary> Выполнение команды в базу данных с возвратом идентификатора </summary>
		public int ExecuteScalar(string command)
		{
			long id = -1;

			if (_connection.State != ConnectionState.Open)
				_connection.Open();

			if (_connection.State != ConnectionState.Open)
				throw new Exception("Не удается выполнить подключение");

			SQLiteCommand SqlCommand = new SQLiteCommand(command, _connection);
			id = (long)SqlCommand.ExecuteScalar();

			return (int)id;
		}

		#endregion

		#region USERS

		public void UserRegistration(UserData userData)
		{
			string login = userData.Login;
			string password = userData.Password;

			if (login == "")
				throw new Exception("Логин - пусто");

			if (password.Length <= 5)
				throw new Exception("Необходима длина пароля больше 5");

			password = DataEncryption.Encrypt(password);

			string checkRequest = $"SELECT * FROM users WHERE login = '{login}'";
			var checkResult = GetRequest(checkRequest);

			if (checkResult.Rows.Count > 0)
				throw new Exception("Пользователь с таким логином уже существует");

			string command = $"INSERT INTO users (login, password) VALUES ('{login}', '{password}');";
			ExecuteCommand(command);
		}

		public int UserAuthorization(UserData userData)
		{
			string login = userData.Login;
			string password = userData.Password;

			password = DataEncryption.Encrypt(password);

			string request = $"SELECT * FROM users WHERE login = '{login}' AND password = '{password}'";
			var result = new RequestHandler(GetRequest(request));

			if (result.TableRowsCount == 0)
				throw new Exception("Неверный логин или пароль");

			userData = new UserData()
			{
				Id = result.GetValue<int>("user_id"),
				Login = result.GetValue<string>("login"),
				Password = ""
			};

			CurrentUser = userData;

			return userData.Id;
		}

		public void UserPasswordChange(int userId, string login, string password)
		{
			string command = $"UPDATE users SET login = '{login}', password = '{DataEncryption.Encrypt(password)}' WHERE user_id = {userId};";
			ExecuteCommand(command);
		}

		public List<UserData> GetUsersList()
		{
			string request = "SELECT * FROM users;";
			var result = GetRequest(request);


			List<UserData> users = new List<UserData>();

			for (int i = 0; i < result.Rows.Count; i++)
			{
				RequestHandler tableData = new RequestHandler(result);
				tableData.SetRow(i);

				UserData user = new UserData()
				{
					Id = tableData.GetValue<int>("user_id"),
					Login = tableData.GetValue<string>("login"),
				};

				users.Add(user);
			}

			return users;
		}

		public UserData GetUser(int userId)
		{
			string request = $"SELECT * FROM users WHERE user_id = {userId};";
			var result = GetRequest(request);

			RequestHandler tableData = new RequestHandler(result);

			UserData userData = new UserData()
			{
				Id = userId,
				Login = tableData.GetValue<string>("login"),
				Password = DataEncryption.Decrypt(tableData.GetValue<string>("password"))
			};

			return userData;
		}

		#endregion

		#region MENU_AND_ACCESS

		public List<MenuData> GetMenuList()
		{
			string request = "SELECT * FROM dll_menu_items WHERE is_default = 0;";
			var result = GetRequest(request);

			List<MenuData> menuList = new List<MenuData>(0);

			for (int i = 0; i < result.Rows.Count; i++)
			{
				RequestHandler tableData = new RequestHandler(result);
				tableData.SetRow(i);

				MenuData menuData = new MenuData()
				{
					MenuId = tableData.GetValue<int>("menu_id"),
					Name = tableData.GetValue<string>("menu_name"),
					DLL = tableData.GetValue<string>("dll"),
					Key = tableData.GetValue<string>("method_name"),
					MenuParentId = tableData.GetValue<int>("parent_menu_id"),
					Default = tableData.GetValue<int>("is_default") > 0,
				};

				menuList.Add(menuData);
			}

			return menuList;
		}

		public List<MenuData> GetUserMenuList(int userId)
		{
			string request = $"SELECT * FROM users_menu_access_list WHERE user_id = {userId} OR is_default = 1 OR dll IS NULL;";
			var result = GetRequest(request);

			List<MenuData> menuList = new List<MenuData>(0);

			RequestHandler tableData = new RequestHandler(result);

			for (int i = 0; i < result.Rows.Count; i++)
			{
				tableData.SetRow(i);

				bool isDefault = tableData.GetValue<int>("is_default") > 0;

				MenuData menuData = new MenuData()
				{
					MenuId = tableData.GetValue<int>("menu_id"),
					Name = tableData.GetValue<string>("menu_name"),
					DLL = tableData.GetValue<string>("dll"),
					Key = tableData.GetValue<string>("method_name"),
					MenuParentId = tableData.GetValue<int>("parent_menu_id"),
					Default = tableData.GetValue<int>("is_default") > 0,

					Read = tableData.GetValue<int>("read") > 0 || isDefault,
					Write = tableData.GetValue<int>("write") > 0 || isDefault,
					Edit = tableData.GetValue<int>("edit") > 0 || isDefault,
					Delete = tableData.GetValue<int>("delete") > 0 || isDefault

				};

				menuList.Add(menuData);
			}

			menuList = menuList.Where(m => m.DLL != null || menuList.Any(c => c.MenuParentId == m.MenuId)).ToList();
			return menuList;
		}

		public void AddMenuAccess(MenuData menuData)
		{
			string checkRequest = $"SELECT * FROM menu_access_list WHERE user_id = {menuData.UserId} AND menu_id = {menuData.MenuId};";
			var result = GetRequest(checkRequest);

			if (result.Rows.Count > 0)
				throw new Exception("Данный доступ уже открыт");

			string command = $"INSERT INTO menu_access (user_id, menu_id, read, write, edit, [delete]) VALUES ({menuData.UserId}, {menuData.MenuId}, {(menuData.Read ? 1 : 0)}, {(menuData.Write ? 1 : 0)}, {(menuData.Edit ? 1 : 0)}, {(menuData.Delete ? 1 : 0)});";
			ExecuteCommand(command);
		}

		public void EditMenuAccess(MenuData menuData)
		{
			string checkRequest = $"SELECT * FROM menu_access_list WHERE user_id = {menuData.UserId} AND menu_id = {menuData.MenuId} And access_id != {menuData.Id};";
			var result = GetRequest(checkRequest);

			if (result.Rows.Count > 0)
				throw new Exception("Данный доступ уже открыт");

			string command = $"UPDATE menu_access " +
				$"SET user_id = {menuData.UserId}, " +
				$"menu_id = {menuData.MenuId}, " +
				$"read = {(menuData.Read ? 1 : 0)}," +
				$"write = {(menuData.Write ? 1 : 0)}," +
				$"edit = {(menuData.Edit ? 1 : 0)}," +
				$"[delete] = {(menuData.Delete ? 1 : 0)} " +
				$"WHERE access_id = {menuData.Id};";

			ExecuteCommand(command);
		}

		public void DeleteMenuAccess(int accessId)
		{
			string command = $"DELETE FROM menu_access_list WHERE access_id = {accessId};";
			ExecuteCommand(command);
		}

		public List<MenuData> GetAccessList()
		{
			string request = $"SELECT * FROM menu_access_list";
			var result = GetRequest(request);

			List<MenuData> menuList = new List<MenuData>(0);

			RequestHandler tableData = new RequestHandler(result);

			for (int i = 0; i < result.Rows.Count; i++)
			{
				tableData.SetRow(i);

				bool Default = tableData.GetValue<int>("is_default") > 0;

				MenuData menuData = new MenuData()
				{
					Id = tableData.GetValue<int>("access_id"),
					MenuId = tableData.GetValue<int>("menu_id"),
					Name = tableData.GetValue<string>("menu_name"),
					DLL = tableData.GetValue<string>("dll"),
					Key = tableData.GetValue<string>("method_name"),
					MenuParentId = tableData.GetValue<int>("parent_menu_id"),
					Default = Default,

					UserId = tableData.GetValue<int>("user_id"),
					UserLogin = tableData.GetValue<string>("login"),

					Read = tableData.GetValue<int>("read") > 0 || Default,
					Write = tableData.GetValue<int>("write") > 0 || Default,
					Edit = tableData.GetValue<int>("edit") > 0 || Default,
					Delete = tableData.GetValue<int>("delete") > 0 || Default

				};

				menuList.Add(menuData);
			}

			return menuList;


		}

		#endregion

		#region CITIES

		public void AddCity(CatalogData catalogData)
		{
			if (catalogData.Name == "")
				throw new Exception("Название - пустое");

			if (GetCitiesList().Any(c => c.Name == catalogData.Name))
				throw new Exception("Данное название уже используется");

			string command = $"INSERT INTO cities (city_name) VALUES ('{catalogData.Name}');";
			ExecuteCommand(command);
		}

		public void EditCity(CatalogData catalogData)
		{
			if (catalogData.Name == "")
				throw new Exception("Название - пустое");

			if (GetCitiesList().Any(c => c.Name == catalogData.Name && c.Id != catalogData.Id))
				throw new Exception("Данное название уже используется");

			string command = $"UPDATE cities SET city_name = '{catalogData.Name}' WHERE city_id = {catalogData.Id};";
			ExecuteCommand(command);
		}

		public void DeleteCity(CatalogData catalogData)
		{
			var airports = GetAirportsList();

			if (airports.Any(a => a.CityId == catalogData.Id))
				throw new Exception("В городе находится аэропорт");

			string command = $"DELETE FROM cities WHERE city_id = {catalogData.Id};";
			ExecuteCommand(command);
		}

		public List<CatalogData> GetCitiesList()
		{
			List<CatalogData> list = new List<CatalogData>();

			string requestCommand = "SELECT * FROM cities";
			RequestHandler request = new RequestHandler(GetRequest(requestCommand));

			for (int i = 0; i < request.TableRowsCount; i++)
			{
				request.SetRow(i);

				list.Add(new CatalogData()
				{
					Id = request.GetValue<int>("city_id"),
					Name = request.GetValue<string>("city_name")
				});
			}

			return list;
		}

		#endregion

		#region JOBS

		public void AddJob(CatalogData catalogData)
		{
			if (catalogData.Name == "")
				throw new Exception("Название - пустое");

			if (GetJobsList().Any(c => c.Name == catalogData.Name))
				throw new Exception("Данное название уже используется");

			string command = $"INSERT INTO jobs (job_name) VALUES ('{catalogData.Name}');";
			ExecuteCommand(command);
		}

		public void EditJob(CatalogData catalogData)
		{
			if (catalogData.Name == "")
				throw new Exception("Название - пустое");

			if (GetJobsList().Any(d => d.Name == catalogData.Name && d.Id != catalogData.Id))
				throw new Exception("Данное название уже используется");

			string command = $"UPDATE jobs SET job_name = '{catalogData.Name}' WHERE job_id = {catalogData.Id};";
			ExecuteCommand(command);
		}

		public void DeleteJob(CatalogData catalogData)
		{
			var employees = GetEmployeesList();

			if (employees.Any(e => e.JobId == catalogData.Id))
				throw new Exception("Данная должность используется работником");

			string command = $"DELETE FROM jobs WHERE job_id = {catalogData.Id};";
			ExecuteCommand(command);
		}

		public List<CatalogData> GetJobsList()
		{
			List<CatalogData> list = new List<CatalogData>();

			string requestCommand = "SELECT * FROM jobs";
			RequestHandler request = new RequestHandler(GetRequest(requestCommand));

			for (int i = 0; i < request.TableRowsCount; i++)
			{
				request.SetRow(i);

				list.Add(new CatalogData()
				{
					Id = request.GetValue<int>("job_id"),
					Name = request.GetValue<string>("job_name")
				});
			}

			return list;
		}

		#endregion

		#region TYPES

		public void AddType(CatalogData catalogData)
		{
			if (catalogData.Name == "")
				throw new Exception("Название - пустое");

			if (GetTypesList().Any(d => d.Name == catalogData.Name))
				throw new Exception("Данное название уже используется");

			string command = $"INSERT INTO airliner_types (type_name) VALUES ('{catalogData.Name}');";
			ExecuteCommand(command);
		}

		public void EditType(CatalogData catalogData)
		{
			if (catalogData.Name == "")
				throw new Exception("Название - пустое");

			if (GetTypesList().Any(d => d.Name == catalogData.Name && d.Id != catalogData.Id))
				throw new Exception("Данное название уже используется");

			string command = $"UPDATE airliner_types SET type_name = '{catalogData.Name}' WHERE type_id = {catalogData.Id};";
			ExecuteCommand(command);
		}

		public void DeleteType(CatalogData catalogData)
		{
			if (GetAirliners().Any(a => a.TypeId == catalogData.Id))
				throw new Exception("Данный тип используется в базе");

			string command = $"DELETE FROM airliner_types WHERE type_id = {catalogData.Id};";
			ExecuteCommand(command);
		}

		public List<CatalogData> GetTypesList()
		{
			List<CatalogData> list = new List<CatalogData>();

			string requestCommand = "SELECT * FROM airliner_types";
			RequestHandler request = new RequestHandler(GetRequest(requestCommand));

			for (int i = 0; i < request.TableRowsCount; i++)
			{
				request.SetRow(i);

				list.Add(new CatalogData()
				{
					Id = request.GetValue<int>("type_id"),
					Name = request.GetValue<string>("type_name")
				});
			}

			return list;
		}

		#endregion

		#region TICKET_CLASS

		public void AddClass(CatalogData catalogData)
		{
			if (catalogData.Name == "")
				throw new Exception("Название - пустое");

			if (GetClasssList().Any(d => d.Name == catalogData.Name))
				throw new Exception("Данное название уже используется");

			string command = $"INSERT INTO ticket_classes (class_name) VALUES ('{catalogData.Name}');";
			ExecuteCommand(command);
		}

		public void EditClass(CatalogData catalogData)
		{
			if (catalogData.Name == "")
				throw new Exception("Название - пустое");

			if (GetClasssList().Any(d => d.Name == catalogData.Name && d.Id != catalogData.Id))
				throw new Exception("Данное название уже используется");

			string command = $"UPDATE ticket_classes SET class_name = '{catalogData.Name}' WHERE class_id = {catalogData.Id};";
			ExecuteCommand(command);
		}

		public void DeleteClass(CatalogData catalogData)
		{
			if (GetTicketsList().Any(t => t.ClassId == catalogData.Id))
				throw new Exception("В базе зарегистрированны билеты с данным классом");

			string command = $"DELETE FROM ticket_classes WHERE class_id = {catalogData.Id};";
			ExecuteCommand(command);
		}

		public List<CatalogData> GetClasssList()
		{
			List<CatalogData> list = new List<CatalogData>();

			string requestCommand = "SELECT * FROM ticket_classes";
			RequestHandler request = new RequestHandler(GetRequest(requestCommand));

			for (int i = 0; i < request.TableRowsCount; i++)
			{
				request.SetRow(i);

				list.Add(new CatalogData()
				{
					Id = request.GetValue<int>("class_id"),
					Name = request.GetValue<string>("class_name")
				});
			}

			return list;
		}

		#endregion

		#region AIRPORST

		public void AddAirport(AirportData airportData)
		{
			if (airportData.Name == "")
				throw new Exception("Название - пустое");

			string command = $"INSERT INTO airports (airport_name, city_id) VALUES ('{airportData.Name}', {airportData.CityId});";
			ExecuteCommand(command);
		}

		public void EditAirport(AirportData airportData)
		{
			if (airportData.Name == "")
				throw new Exception("Название - пустое");

			string command = $"UPDATE airports SET city_id = {airportData.CityId}, airport_name = '{airportData.Name}'  WHERE airport_id = {airportData.Id};";
			ExecuteCommand(command);
		}

		public void DeleteAirport(AirportData airportData)
		{
			var routesPoints = GetRoutePoints();

			if (routesPoints.Any(p => p.Id == airportData.Id))
				throw new Exception("Аэропорт участвует в маршруте");

			if (GetAirliners().Any(a => a.AirportId == airportData.Id))
				throw new Exception("В базе аэропорта закреплен(-ы) самолет(-ы)");

			string command = $"DELETE FROM airports WHERE airport_id = {airportData.Id};";
			ExecuteCommand(command);
		}

		public List<AirportData> GetAirportsList()
		{
			List<AirportData> list = new List<AirportData>();

			string requestCommand = "SELECT * FROM airports a JOIN cities c ON a.city_id = c.city_id";
			RequestHandler request = new RequestHandler(GetRequest(requestCommand));

			for (int i = 0; i < request.TableRowsCount; i++)
			{
				request.SetRow(i);

				list.Add(new AirportData()
				{
					Id = request.GetValue<int>("airport_id"),
					Name = request.GetValue<string>("airport_name"),
					CityId = request.GetValue<int>("city_id"),
					CityName = request.GetValue<string>("city_name"),
				});
			}

			return list;
		}

		#endregion

		#region AIRLINERS

		public void Add(AirlinerData airlinerData)
		{
			airlinerData.ImageData = airlinerData.ImageData ?? new byte[0];

			using (var commandImage = new SQLiteCommand($"INSERT INTO airliners(type_id, airport_id, date, check_date, foto) VALUES({airlinerData.TypeId}, {airlinerData.AirportId}, '{airlinerData.Date.ToShortDateString()}', '{airlinerData.CheckDate.ToShortDateString()}', (@image));", _connection))
			{
				commandImage.Parameters.AddWithValue("@image", airlinerData.ImageData);
				commandImage.ExecuteNonQuery();
			}
		}

		public void Edit(AirlinerData airlinerData)
		{
			airlinerData.ImageData = airlinerData.ImageData ?? new byte[0];

			using (var commandImage = new SQLiteCommand($"UPDATE airliners SET type_id = {airlinerData.TypeId}, airport_id = {airlinerData.AirportId}, date = '{airlinerData.Date.ToShortDateString()}',check_date = '{airlinerData.CheckDate.ToShortDateString()}' , foto = (@image) WHERE airliner_id = {airlinerData.Id};", _connection))
			{
				commandImage.Parameters.AddWithValue("@image", airlinerData.ImageData);
				commandImage.ExecuteNonQuery();
			}
		}

		public void Delete(AirlinerData airlinerData)
		{
			if (GetFlightsList().Any(f => f.AirplaneId == airlinerData.Id))
				throw new Exception("Данный самолет заявлен для полетов");

			string commandString = $"DELETE FROM airliners WHERE airliner_id = {airlinerData.Id};";
			ExecuteCommand(commandString);
		}

		public List<AirlinerData> GetAirliners()
		{
			List<AirlinerData> airliners = new List<AirlinerData>();

			string requestCommand = "SELECT * FROM airliners a JOIN airliner_types t On a.type_id = t.type_id JOIN airports p ON p.airport_id = a.airport_id JOIN cities c ON c.city_id = p.city_id";
			RequestHandler request = new RequestHandler(GetRequest(requestCommand));

			for (int i = 0; i < request.TableRowsCount; i++)
			{
				request.SetRow(i);

				AirlinerData airliner = new AirlinerData()
				{
					ImageData = request.GetValue<byte[]>("foto"),
					Id = request.GetValue<int>("airport_id"),
					TypeId = request.GetValue<int>("type_id"),
					TypeName = request.GetValue<string>("type_name"),
					AirportId = request.GetValue<int>("airport_id"),
					AirportName = request.GetValue<string>("airport_name"),
					CityId = request.GetValue<int>("city_id"),
					CityName = request.GetValue<string>("city_name"),
					Date = Convert.ToDateTime(request.GetValue<string>("date")),
					CheckDate = Convert.ToDateTime(request.GetValue<string>("check_date")),
				};
				airliners.Add(airliner);
			}

			return airliners;
		}

		#endregion

		#region EMPLOYEE

		public void AddEmployee(EmployeeData employeeData)
		{
			if (employeeData.FullName.Split(' ').Where(s => !string.IsNullOrWhiteSpace(s)).ToList().Count != 3)
				throw new Exception("ФИО должно состоять из 3 слов, разделенных пробелами");

			string command = $"INSERT INTO employees (full_name, job_id) VALUES ('{employeeData.FullName}', {employeeData.JobId});";
			ExecuteCommand(command);
		}

		public void EditEmployee(EmployeeData employeeData)
		{
			if (employeeData.FullName.Split(' ').Where(s => !string.IsNullOrWhiteSpace(s)).ToList().Count != 3)
				throw new Exception("ФИО должно состоять из 3 слов, разделенных пробелами");

			string command = $"UPDATE employees SET full_name = '{employeeData.FullName}', job_id = '{employeeData.JobId}' WHERE employee_id = {employeeData.Id};";
			ExecuteCommand(command);
		}

		public void DeleteEmployee(EmployeeData employeeData)
		{
			if (GetFlightEmployees().Any(fe => fe.Id == employeeData.Id))
				throw new Exception("Данный сотрудник заявлен на полеты");

			ExecuteCommand($"DELETE FROM flights_employees WHERE employee_id = {employeeData.Id};");
			ExecuteCommand($"DELETE FROM employees WHERE employee_id = {employeeData.Id};");
		}

		public List<EmployeeData> GetEmployeesList()
		{
			List<EmployeeData> list = new List<EmployeeData>();

			string requestCommand = "SELECT * FROM employees e JOIN jobs j ON e.job_id = j.job_id;";
			RequestHandler request = new RequestHandler(GetRequest(requestCommand));

			for (int i = 0; i < request.TableRowsCount; i++)
			{
				request.SetRow(i);

				list.Add(new EmployeeData()
				{
					Id = request.GetValue<int>("employee_id"),
					FullName = request.GetValue<string>("full_name"),
					JobId = request.GetValue<int>("job_id"),
					JobName = request.GetValue<string>("job_name"),
				});
			}

			return list;
		}


		#endregion

		#region CLIENTS

		public void AddClient(ClientData clientData)
		{
			if (clientData.FullName.Split(' ').Where(s => !string.IsNullOrWhiteSpace(s)).ToList().Count != 3)
				throw new Exception("ФИО должно состоять из 3 слов, разделенных пробелами");


            if (GetClientsList().Any(c => c.IdInfo == clientData.IdInfo))
                throw new Exception("Данный документ уже находится в базе");

            if (GetClientsList().Any(c => c.IdInfo == clientData.IdInfo && c.Id != clientData.Id))
                throw new Exception("Данный документ уже находится в базе");

            string command = $"INSERT INTO clients (full_name, id_number, id_info, id_date) " +
				$"VALUES ('{clientData.FullName}', '{DataEncryption.Encrypt(clientData.IdNumber)}','{DataEncryption.Encrypt(clientData.IdInfo)}','{DataEncryption.Encrypt(clientData.IdDate.ToShortDateString())}');";
			ExecuteCommand(command);
		}

		public void EditClient(ClientData clientData)
		{
			if (clientData.FullName.Split(' ').Where(s => !string.IsNullOrWhiteSpace(s)).ToList().Count != 3)
				throw new Exception("ФИО должно состоять из 3 слов, разделенных пробелами");

            string command = $"UPDATE clients SET full_name = '{clientData.FullName}', id_number = '{DataEncryption.Encrypt(clientData.IdNumber)}', id_info = '{DataEncryption.Encrypt(clientData.IdInfo)}', id_date = '{clientData.IdDate.ToShortDateString()}' WHERE client_id = {clientData.Id};";
			ExecuteCommand(command);
		}

		public void DeleteClient(ClientData clientData)
		{
			if (GetTicketsList().Any(t => t.ClientId == clientData.Id))
				throw new Exception("На балансе клиента есть купленные билеты");

			string command = $"DELETE FROM clients WHERE client_id = {clientData.Id};";
			ExecuteCommand(command);
		}

		public List<ClientData> GetClientsList()
		{
			List<ClientData> list = new List<ClientData>(0);

			string requestCommand = "SELECT * FROM clients_info;";
			RequestHandler request = new RequestHandler(GetRequest(requestCommand));

			for (int i = 0; i < request.TableRowsCount; i++)
			{
				request.SetRow(i);

				DateTime date = Convert.ToDateTime(DataEncryption.Decrypt(request.GetValue<string>("id_date")));

				list.Add(new ClientData()
				{
					Id = request.GetValue<int>("client_id"),
					FullName = request.GetValue<string>("full_name"),
					IdNumber = DataEncryption.Decrypt(request.GetValue<string>("id_number")),
					IdInfo = DataEncryption.Decrypt(request.GetValue<string>("id_info")),
					IdDate = date,
					TicketsCount = request.GetValue<int>("tickets_count"),
					TicketsSumPrice = request.GetValue<float>("tickets_sum")
				});
			}

			return list;
		}

		#endregion

		#region ROUTES

		public void Add(RouteData routeData, List<AirportData> airports)
		{
			if (routeData.Name == "")
				throw new Exception("Название - пустое");

			if (GetRoutes().Any(d => d.Name == routeData.Name))
				throw new Exception("Данное название уже используется");

			string command = $"INSERT INTO routes (route_name) VALUES ('{routeData.Name}');";
			ExecuteCommand(command);

			int routeId = LastInsertRowId();

			foreach (var airport in airports)
			{
				command = $"INSERT INTO routes_points (airport_id, route_id) VALUES ({airport.Id}, {routeId});";
				ExecuteCommand(command);
			}
		}

		public void Edit(RouteData routeData, List<AirportData> airports)
		{
			if (routeData.Name == "")
				throw new Exception("Название - пустое");

			string command = $"UPDATE routes SET route_name = '{routeData.Name}' WHERE route_id = {routeData.Id};";
			ExecuteCommand(command);

			ExecuteCommand($"DELETE FROM routes_points WHERE route_id = {routeData.Id};");

			foreach (var airport in airports)
			{
				command = $"INSERT INTO routes_points (airport_id, route_id) VALUES ({airport.Id}, {routeData.Id});";
				ExecuteCommand(command);
			}
		}

		public void Delete(RouteData routeData) 
		{
			if (GetFlightsList().Any(f => f.RouteId == routeData.Id))
				throw new Exception("Данный маршрут используется");

			ExecuteCommand($"DELETE FROM routes_points WHERE route_id = {routeData.Id};");
			ExecuteCommand($"DELETE FROM routes WHERE route_id = {routeData.Id};");
		}

		public List<RouteData> GetRoutes()
		{
			List<RouteData> list = new List<RouteData>();

			string requestCommand = $"SELECT * FROM routes_info";
			RequestHandler request = new RequestHandler(GetRequest(requestCommand));

			for (int i = 0; i < request.TableRowsCount; i++)
			{
				request.SetRow(i);

				list.Add(new RouteData()
				{
					Id = request.GetValue<int>("route_id"),
					Name = request.GetValue<string>("route_name"),
					PointCount = request.GetValue<int>("points_count"),
				});
			}

			return list;
		}

		public List<AirportData> GetRoutePoints(int routeId)
		{
			List<AirportData> list = new List<AirportData>();

			string requestCommand = $"SELECT * FROM routes_points_list WHERE route_id = {routeId}";
			RequestHandler request = new RequestHandler(GetRequest(requestCommand));

			for (int i = 0; i < request.TableRowsCount; i++)
			{
				request.SetRow(i);

				list.Add(new AirportData()
				{
					Id = request.GetValue<int>("airport_id"),
					Name = request.GetValue<string>("airport_name"),
					CityName = request.GetValue<string>("city_name"),
					CityId = request.GetValue<int>("city_id"),
				});
			}

			return list;
		}

		public List<AirportData> GetRoutePoints()
		{
			List<AirportData> list = new List<AirportData>();

			string requestCommand = $"SELECT * FROM routes_points_list";
			RequestHandler request = new RequestHandler(GetRequest(requestCommand));

			for (int i = 0; i < request.TableRowsCount; i++)
			{
				request.SetRow(i);

				list.Add(new AirportData()
				{
					Id = request.GetValue<int>("airport_id"),
					Name = request.GetValue<string>("airport_name"),
					CityName = request.GetValue<string>("city_name"),
					CityId = request.GetValue<int>("city_id"),
				});
			}

			return list;
		}

		#endregion

		#region FLIGHT

		public void AddFlight(FlightData flightData, List<EmployeeData> employees)
		{
			string command = $"INSERT INTO flights (route_id, airplane_id, date) VALUES ({flightData.RouteId}, {flightData.AirplaneId}, '{flightData.DateTime}');";
			ExecuteCommand(command);

			int id = LastInsertRowId();

			foreach (var employee in employees)
			{
				string empCommand = $"INSERT INTO flights_employees (flight_id, employee_id) VALUES ({id}, {employee.Id});";
				ExecuteCommand(empCommand);
			}
		}

		public void EditFlight(FlightData flightData, List<EmployeeData> employees)
		{
			string deleteCommand = $"DELETE FROM flights_employees WHERE flight_id = {flightData.Id};";
			ExecuteCommand(deleteCommand);

			string command = $"UPDATE flights SET route_id = {flightData.RouteId}, airplane_id = {flightData.AirplaneId}, date = '{flightData.DateTime}' WHERE flight_id = {flightData.Id};";
			ExecuteCommand(command);

			foreach (var employee in employees)
			{
				string empCommand = $"INSERT INTO flights_employees (flight_id, employee_id) VALUES ({flightData.Id}, {employee.Id});";
				ExecuteCommand(empCommand);
			}

		}

		public void DeteleFlight(FlightData flightData)
		{
			if (GetTicketsList().Any(t => t.FlightId == flightData.Id))
				throw new Exception("На данный полет куплены билеты");

			string deleteCommand = $"DELETE FROM flights_employees WHERE flight_id = {flightData.Id};";
			ExecuteCommand(deleteCommand);

			string deleteTicketsCommand = $"DELETE FROM tickets WHERE flight_id = {flightData.Id};";
			ExecuteCommand(deleteTicketsCommand);

			string command = $"DELETE FROM flights WHERE flight_id = {flightData.Id};";
			ExecuteCommand(command);
		}

		public List<FlightData> GetFlightsList()
		{
			List<FlightData> list = new List<FlightData>();

			string requestCommand = "SELECT * FROM flights f JOIN routes r ON f.route_id = r.route_id JOIN airliners a ON a.airliner_id = f.airplane_id";
			RequestHandler request = new RequestHandler(GetRequest(requestCommand));

			for (int i = 0; i < request.TableRowsCount; i++)
			{
				request.SetRow(i);

				list.Add(new FlightData()
				{
					Id = request.GetValue<int>("flight_id"),
					RouteId = request.GetValue<int>("route_id"),
					RouteName = request.GetValue<string>("route_name"),
					AirplaneId = request.GetValue<int>("airplane_id"),
					DateTime = request.GetValue<string>("date"),
				});
			}

			return list;
		}

		public List<EmployeeData> GetFlightEmployees()
		{
			List<EmployeeData> list = new List<EmployeeData>();
			var fullList = GetEmployeesList();

			string requestCommand = $"SELECT * FROM flights_employees;";
			RequestHandler request = new RequestHandler(GetRequest(requestCommand));

			for (int i = 0; i < request.TableRowsCount; i++)
			{
				request.SetRow(i);

				int employee_id = request.GetValue<int>("employee_id");
				list.Add(fullList.Find(e => e.Id == employee_id));
			}

			return list;
		}

		public List<EmployeeData> GetFlightEmployees(int flightId)
		{
			List<EmployeeData> list = new List<EmployeeData>();
			var fullList = GetEmployeesList();

			string requestCommand = $"SELECT * FROM flights_employees WHERE flight_id = {flightId};";
			RequestHandler request = new RequestHandler(GetRequest(requestCommand));

			for (int i = 0; i < request.TableRowsCount; i++)
			{
				request.SetRow(i);

				int employee_id = request.GetValue<int>("employee_id");
				list.Add(fullList.Find(e => e.Id == employee_id));
			}

			return list;
		}

		#endregion

		#region TICKET

		public void AddTicket(TicketData ticketData)
		{
			string command = $"INSERT INTO tickets (client_id, flight_id, class_id, price,airport_id, buy_date, start_dateTime, end_dateTime, cashbox, employee_id, seat_num) " +
				$"VALUES ({ticketData.ClientId}, {ticketData.FlightId}, {ticketData.ClassId}, {ticketData.Price}, {ticketData.AirportId}, '{ticketData.BuyDateString}', '{ticketData.StartDateTime}', '{ticketData.EndDateTime}', '{ticketData.CashBoxName}', {ticketData.EmployeeId}, '{ticketData.SeatNumber}');";
			ExecuteCommand(command);
		}

		public void EditTicket(TicketData ticketData)
		{
			string command = $"UPDATE tickets SET " +
				$"client_id = {ticketData.ClientId}, flight_id = {ticketData.FlightId}, class_id = {ticketData.ClassId}, price = {ticketData.Price}, airport_id = {ticketData.AirportId}, start_dateTime = '{ticketData.StartDateTime}', end_dateTime = '{ticketData.EndDateTime}', " +
				$"cashbox = '{ticketData.CashBoxName}', employee_id = {ticketData.EmployeeId}, seat_num = '{ticketData.SeatNumber}'" +
				$" WHERE ticket_id = {ticketData.Id};";
			ExecuteCommand(command);
		}

		public void DeteleTicket(TicketData ticketData)
		{
			string command = $"DELETE FROM tickets WHERE ticket_id = {ticketData.Id};";
			ExecuteCommand(command);
		}

		public List<TicketData> GetTicketsList()
		{
			List<TicketData> list = new List<TicketData>();

			string requestCommand = "SELECT * FROM tickets_info";
			RequestHandler request = new RequestHandler(GetRequest(requestCommand));

			for (int i = 0; i < request.TableRowsCount; i++)
			{
				request.SetRow(i);

				list.Add(new TicketData()
				{
					Id = request.GetValue<int>("ticket_id"),
					ClientId = request.GetValue<int>("client_id"),
					FlightId = request.GetValue<int>("flight_id"),
					ClassId = request.GetValue<int>("class_id"),
					Price = request.GetValue<float>("price"),
					AirportId = request.GetValue<int>("airport_id"),
					ClassName = request.GetValue<string>("class_name"),
					RouteName = request.GetValue<string>("route_name"),
					AirportName = request.GetValue<string>("airport_name"),
					ClientFullName = request.GetValue<string>("full_name"),
					BuyDate = Convert.ToDateTime(request.GetValue<string>("buy_date")),
					StartDateTime = request.GetValue<string>("start_dateTime"),
					EndDateTime = request.GetValue<string>("end_dateTime"),
					SeatNumber = request.GetValue<string>("seat_num"),
					CashBoxName = request.GetValue<string>("cashbox"),
					EmployeeId = request.GetValue<int>("employee_id"),
				});
			}

			return list;
		}

		#endregion

		#region LAST_INSERT

		public int LastInsertRowId()
		{
			string requestCommand = "SELECT last_insert_rowid() AS ID;";
			RequestHandler request = new RequestHandler(GetRequest(requestCommand));

			request.SetRow(0);
			return request.GetValue<int>("ID");
		}

		#endregion
	}
}
