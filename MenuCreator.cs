using DatabaseManagers;
using DLL_Behavior;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AirlineManager
{
	public class MenuCreator
	{
		public MenuCreator()
		{ }

		private ToolStripMenuItem CreateToolStripMenu(MenuData menuData)
		{
			ToolStripMenuItem menuItem = new ToolStripMenuItem();
			menuItem.Text = menuData.Name;

			if (menuData.DLL != null)
				menuItem = ToolStripMenuInit(menuItem, menuData);

			return menuItem;
		}

		private ToolStripMenuItem ToolStripMenuInit(ToolStripMenuItem menuItem, MenuData menuData)
		{
			UserAccess menuAccess = new UserAccess()
			{
				Read = menuData.Read,
				Write = menuData.Write,
				Edit = menuData.Edit,
				Delete = menuData.Delete,
			};

			var menu = DllLoader.LoadFormFromDLL(menuData.DLL, menuData.Key.Split('.')[0], menuData.Key.Split('.')[1], menuAccess);
			menuItem.Click += new EventHandler(menu.Call);

			if (!menuData.Read)
				menuItem.Enabled = false;

			return menuItem;
		}

		public List<ToolStripMenuItem> MenuCreate(List<MenuData> menus)
		{
			List<ToolStripMenuItem> menu = new List<ToolStripMenuItem>();
			Dictionary<int, ToolStripMenuItem> menuTools = new Dictionary<int, ToolStripMenuItem>();

			List<ToolStripMenuItem> parentsMenu = new List<ToolStripMenuItem>();

			foreach (MenuData menuData in menus.Where(m => m.MenuParentId == 0))
			{
				try
				{
					ToolStripMenuItem menuItem = CreateToolStripMenu(menuData);
					menu.Add(menuItem);
					parentsMenu.Add(menuItem);
					menuTools.Add(menuData.MenuId, menuItem);
				}
				catch (Exception ex)
				{
					DialogsManager.ShowErrorMessage(ex.Message);
				}
			}

			var otherMenu = menus.OrderBy(m => m.MenuParentId);

			foreach (MenuData menuData in menus.Where(m => m.MenuParentId != 0).OrderBy(m => m.MenuParentId))
			{
				try
				{
					ToolStripMenuItem menuItem = CreateToolStripMenu(menuData);
					menu.Add(menuItem);
					menuTools[menuData.MenuParentId].DropDownItems.Add(menuItem);
					menuTools.Add(menuData.MenuId, menuItem);
				}
				catch (Exception ex)
				{
					DialogsManager.ShowErrorMessage(ex.Message);
				}
			}

			parentsMenu = parentsMenu.Where(m => m.DropDownItems.Count > 0).ToList();
			return parentsMenu;
		}
	}
}
