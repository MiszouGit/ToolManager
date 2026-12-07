using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Data;
using System.Windows.Forms;
using System.Drawing;

namespace Miszou.ToolManager
{
	public class Tools : IEnumerable, IEnumerator
	{
		#region Member Variables
		protected List<Tool> toolList = new List<Tool>();
		protected List<Macro> commandMacroList = new List<Macro>();
		protected List<Macro> directoryMacroList = new List<Macro>();
		protected int nCurrent = 0;
		protected Hashtable htTools = new Hashtable();
		protected String mStrFile;
		protected ImageList imageList = new ImageList();
		protected Hashtable mFixedToolInfo = new Hashtable();

		protected MacroExpander _fnMacroExpander;
		#endregion

		[Flags()]
		public enum EditFlags
		{
			PromptToSave = 1,
			ShowToolBarButton = 2,
			AllowLockedUIEdit = 4
		}

		protected class MenuInfo
		{
			public int _offset;
			public int _toolCount;

			public MenuInfo(int offset, int toolCount)
			{
				_offset = offset;
				_toolCount = toolCount;
			}
		}

		#region Delegate for expanding the macros immediately before execution
		public delegate string MacroExpander(string sMacro);
		#endregion

		#region Constructors
		/// <summary>
		/// Constructs a Tools instance from the provided file.
		/// If the file does not exist, it is created when the ToolEditor is invoked by the user.
		/// </summary>
		/// <param name="strToolFile">Name of the file to use for persistence of user created tools.</param>
		public Tools(string strToolFile)
		{
			LoadTools( strToolFile, null, false );
		}

		/// <summary>
		/// Constructs a Tools instance from the provided file and initializes the applications Macro list.
		/// If the file does not exist, it is created when the ToolEditor is invoked by the user.
		/// </summary>
		/// <param name="strToolFile">Name of the file to use for persistence of user created tools.</param>
		/// <param name="cmdMacros">List of application specific ToolManager.Macro objects</param>
		/// <param name="fnCmdMacroExpander">Delegate function that will be called by the ToolManager when the macros need to be expanded.</param>
		public Tools( string strToolFile, List<Macro> cmdMacros, MacroExpander fnMacroExpander, ImageList imgList )
		{
			LoadTools(strToolFile, fnMacroExpander, false );
			commandMacroList = cmdMacros;
			imageList = imgList;
		}

		/// <summary>
		/// Constructs a Tools instance from the provided file and initializes the applications Macro and Directory lists.
		/// If the file does not exist, it is created when the ToolEditor is invoked by the user.
		/// </summary>
		/// <param name="strToolFile">Name of the file to use for persistence of user created tools.</param>
		/// <param name="cmdMacros">List of application specific ToolManager.Macro objects</param>
		/// <param name="fnCmdMacroExpander">Delegate function that will be called by the ToolManager when the macros need to be expanded.</param>
		/// <param name="dirMacros">List of application specific ToolManager Macro object that represent directory paths</param>
		/// <param name="fnDirMacroExpander">Delegate function that will be called by the ToolManager when the directory macros need to be expanded.</param>
		public Tools(string strToolFile, List<Macro> cmdMacros, List<Macro> dirMacros, MacroExpander fnMacroExpander, ImageList imgList )
		{
			LoadTools(strToolFile, fnMacroExpander, false );
			commandMacroList = cmdMacros;
			directoryMacroList = dirMacros;
			imageList = imgList;
		}
		#endregion

		#region Public Tool Creators
		public Tool CreateTool()
		{
			return CreateTool(string.Empty);
		}

		public Tool CreateTool(String title)
		{
			Tool tool = new Tool(title, this);
			Add(tool);
			return tool;
		}

		public Tool CreateTool(String title, String command, String args, String initialDir, bool prompt,
			Tools.MacroExpander fnMacroExpander)
		{
			Tool tool = new Tool(title, command, args, initialDir, prompt, -1, 0, false, fnMacroExpander, this);
			Add(tool);
			return tool;
		}

		public Tool CreateTool(String title, String command, String args, String initialDir, bool prompt,
			int imageIndex, Keys shortcutKey, bool showOnToolbar, Tools.MacroExpander fnMacroExpander )
		{
			Tool tool = new Tool(title, command, args, initialDir, prompt, imageIndex, shortcutKey, showOnToolbar, fnMacroExpander, this);
			Add(tool);
			return tool;
		}
		#endregion

		#region Tools properties
		/// <summary>
		/// Returns a Tool at the specified index
		/// </summary>
		/// <param name="nIndex"></param>
		/// <returns></returns>
		public Tool this[int nIndex]
		{
			get { return toolList[nIndex]; }
		}

		/// <summary>
		/// Returns the list of application-specific Command Macros
		/// </summary>
		internal List<Macro> CommandMacros
		{
			get { return commandMacroList; }
		}

		/// <summary>
		/// Returns the list of application-specific Directory Macros
		/// </summary>
		internal List<Macro> DirectoryMacros
		{
			get { return directoryMacroList; }
		}

		/// <summary>
		/// Returns the delegate used for macro expansion
		/// </summary>
		internal MacroExpander MacroDelegate
		{
			get { return _fnMacroExpander; }
		}
		#endregion

		/// <summary>
		/// Invoke the ToolManager.ToolEditorDlg to allow the user to manage their custom tools.
		/// </summary>
		/// <param name="bPromptToSave">If true, will cause the dialog to prompt to save changes if cancel is pressed</param>
		/// <returns></returns>
		public System.Windows.Forms.DialogResult Edit( EditFlags flags )
		{
			ToolEditorDlg dlg = new ToolEditorDlg(this, flags, imageList);
			System.Windows.Forms.DialogResult result = dlg.ShowDialog();
			if (result == System.Windows.Forms.DialogResult.OK)
				SaveTools(mStrFile);
			return result;
		}

		#region Persistence
		/// <summary>
		/// Loads the vendor-provided tool definitions that cannot be modified by the user.
		/// </summary>
		/// <remarks>
		/// This is most useful for in-house application developers who can provide links to a known set
		/// of tools to clients. It is not recommended for use by applications that are intended for public use,
		/// as users may become irritated that some items cannot be removed or modified.
		/// If you wish to provide a set of default tools to a public audience, it is recommended that your
		/// installer creates the XML data file with a predefined set of tools. This will allow end-users to
		/// remove tools that they do not need.
		/// </remarks>
		/// <param name="strFile"></param>
		public void LoadFixedTools( string strFile )
		{
			LoadTools(strFile, _fnMacroExpander, true);
		}

		/// <summary>
		/// Loads the Tool definitions from storage.
		/// </summary>
		/// <param name="strFile">Name of the file to use for saving/loading the tools.</param>
		/// <param name="fnCmdMacroExpander">Delegate that will be called to expand the command macros before the tools are executed</param>
		/// <param name="fnDirMacroExpander">Delegate that will be called to expand the directory macros before the tools are executed</param>
		/// <param name="bFixedTools">True, if we are loading the vendor-provided tool definitions that cannot be modified.</param>
		protected void LoadTools(string strFile, MacroExpander fnMacroExpander, bool bFixedTools)
		{
			// don't store the filename for the fixed tools - we only care about the user-defined tools for saving later...
			if ( !bFixedTools )
				mStrFile = strFile;

			// Remember the delegates, in case LoadFixedTools is called later...
			_fnMacroExpander = fnMacroExpander;

			// Open the file if it exists
			if (File.Exists(strFile))
			{
				ToolInfo ti = new ToolInfo();
				ti.ReadXml(strFile, XmlReadMode.IgnoreSchema);

				// Fill the ToolList with the correct number of dummy elements
				if (!bFixedTools)
				{
					toolList.Clear();
					for (int i = 0; i < ti.ToolData.Rows.Count + ti.FixedTool.Rows.Count; i++)
						toolList.Add(new Tool());
				}

				// Load the tools into their respective posistions in the pre-sized list
				foreach (ToolInfo.ToolDataRow row in ti.ToolData.Rows)
				{
					Tool tool = new Tool(row.Title, row.Command, row.Arguments, row.InitialDir,
						row.Prompt, row.ImageIndex, (Keys)row.ShortcutKey, row.ShowOnToolbar,
						fnMacroExpander, this);
					int nIndex = row.Index;

					if (bFixedTools)
					{
						ToolInfo.FixedToolRow fix = mFixedToolInfo[tool.Title] as ToolInfo.FixedToolRow;
						if (fix != null)
						{
							nIndex = fix.Index;
							tool.ShortcutKey = (Keys)fix.ShortcutKey;
							tool.ShowOnToolbar = fix.ShowOnToolbar;
							tool.ImageIndex = fix.ImageIndex;
						}
						tool.LockTool(true);
					}

					if (nIndex >= toolList.Count)
						toolList.Add(tool);
					else
						toolList[ nIndex ] = tool;
				}

				// Load the positions of the Fixed Tools, so they can be inserted into the correct positions
				if (!bFixedTools)
				{
					mFixedToolInfo.Clear();
					foreach (ToolInfo.FixedToolRow row in ti.FixedTool.Rows)
						mFixedToolInfo.Add(row.Title, row);
				}
			}
		}

		/// <summary>
		/// Save the current toolset to the provided file
		/// </summary>
		/// <param name="strFile">Name of the file to use for saving the tool definitions.</param>
		protected void SaveTools(string strFile)
		{
			// don't do anything if we don't have a filename
			if (strFile == null || strFile.CompareTo(string.Empty) == 0)
				return;

			ToolInfo ti = new ToolInfo();

			int nIndex = 0;
			foreach (Tool tool in toolList)
			{
				// We don't save Locked (fixed) tools - we simply remember the position in the 
				// list, along with users UI settings
				if (tool.Locked)
				{
					ToolInfo.FixedToolRow row = ti.FixedTool.NewFixedToolRow();
					row.Title = tool.Title;
					row.ImageIndex = tool.ImageIndex;
					row.ShortcutKey = (int)tool.ShortcutKey;
					row.ShowOnToolbar = tool.ShowOnToolbar;
					row.Index = nIndex;
					ti.FixedTool.AddFixedToolRow( row );
				}
				// User-defined tool
				else
				{
					ToolInfo.ToolDataRow row = ti.ToolData.NewToolDataRow();
					row.Title = tool.Title;
					row.Command = tool.Command;
					row.Arguments = tool.Args;
					row.InitialDir = tool.InitialDir;
					row.Prompt = tool.Prompt;
					row.ImageIndex = tool.ImageIndex;
					row.ShortcutKey = (int)tool.ShortcutKey;
					row.ShowOnToolbar = tool.ShowOnToolbar;
					row.Index = nIndex;
					ti.ToolData.AddToolDataRow(row);
				}
				nIndex++;
			}

			// Create the output path and filename, if necessary
			string path = Path.GetDirectoryName(strFile);
			if (!Directory.Exists(path))
				Directory.CreateDirectory(path);

			// Write the application settings to disk
			ti.WriteXml(strFile, XmlWriteMode.IgnoreSchema);
		}
		#endregion

		#region Menu Management
		/// <summary>
		/// Adds the current tool definitions to a user-supplied ToolStripDropDownItem
		/// </summary>
		/// <param name="parentMenu">The menu to which to add the tool definitions. If null, the tools are not added to any menu.</param>
		/// <param name="nMenuIndex">The offset into the menu at which to add the tools.</param>
		public void BuildToolMenu(ToolStripDropDownItem parentMenu, int nMenuIndex )
		{
			int nToolCount = 0;
			if (parentMenu != null)
			{
				foreach (Tool tool in toolList)
				{
					ToolStripMenuItem item = CreateMenuItem(tool);
					parentMenu.DropDownItems.Insert(nToolCount + nMenuIndex, item);
					nToolCount++;
				}
			}
			htTools[ parentMenu ] = new MenuInfo( nMenuIndex, nToolCount );
		}

		protected ToolStripMenuItem CreateMenuItem(Tool tool)
		{
			ToolStripMenuItem item = new ToolStripMenuItem(tool.Title);
			if (tool.ImageIndex != -1 && imageList != null && imageList.Images.Count >= tool.ImageIndex)
				item.Image = imageList.Images[tool.ImageIndex];
			if (tool.ShortcutKey != Keys.None)
			{
				try
				{
					item.ShortcutKeys = tool.ShortcutKey;
					item.ShortcutKeyDisplayString = tool.ShortcutDisplayString;
				}
				catch
				{
				}
			}
			item.Tag = tool;
			item.Click += new EventHandler(Tool_Click);
			return item;
		}

		/// <summary>
		/// Removes the tool definitions from the given menu and ToolStripDropDownButton.
		/// </summary>
		public void RemoveToolMenu(ToolStripDropDownItem parentMenu)
		{
			MenuInfo info = htTools[parentMenu] as MenuInfo;
			if (info != null)
			{
				int nToolCount = info._toolCount;
				while (nToolCount > 0)
				{
					if (parentMenu != null)
						parentMenu.DropDownItems.RemoveAt(info._offset);

					nToolCount--;
				}
				htTools.Remove( parentMenu );
			}
		}

		public void BuildToolBar(ToolStrip toolBar,int nIndex, bool bShowAllTools, ToolStripItemDisplayStyle style )
		{
			int nToolCount = 0;
			if (toolBar != null)
			{
				foreach (Tool tool in toolList)
				{
					if (tool.ShowOnToolbar || bShowAllTools)
					{
						ToolStripButton btn = CreateToolBarButton(tool, style);
						toolBar.Items.Insert(nIndex + nToolCount, btn);
						nToolCount++;
					}
				}
			}
			htTools[toolBar] = new MenuInfo( nIndex, nToolCount );
		}

		protected ToolStripButton CreateToolBarButton(Tool tool, ToolStripItemDisplayStyle style)
		{
			string strTitle = tool.Title.Replace("&&", "\t");
			strTitle = strTitle.Replace("&", "");
			strTitle = strTitle.Replace("\t", "&");

			ToolStripButton item = new ToolStripButton(strTitle);
			if (tool.ImageIndex != -1 && imageList != null && imageList.Images.Count >= tool.ImageIndex)
				item.Image = imageList.Images[tool.ImageIndex];
			item.Tag = tool;
			item.DisplayStyle = style;
			item.ToolTipText = strTitle;
			item.Text = strTitle; ;
			item.Click += new EventHandler(Tool_Click);
			return item;
		}

		public void RemoveToolBar(ToolStrip toolBar)
		{
			MenuInfo info = htTools[toolBar] as MenuInfo;
			if (info != null)
			{
				int nToolCount = info._toolCount;
				while (nToolCount > 0)
				{
					if (toolBar != null)
						toolBar.Items.RemoveAt(info._offset);
					nToolCount--;
				}
				htTools.Remove(toolBar);
			}
		}

		/// <summary>
		/// Executes the tool associated with the clicked menu item or toolbar button.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		protected void Tool_Click(object sender, EventArgs e)
		{
			ToolStripItem item = sender as ToolStripItem;
			if (item != null)
			{
				Tool tool = item.Tag as Tool;
				if (tool != null)
					tool.Execute();
			}
		}
		#endregion

		#region List Management Functions
		/// <summary>
		/// Returns the number of tools in the list
		/// </summary>
		public int Count
		{
			get { return toolList.Count; }
		}

		/// <summary>
		/// Add a new tool to the ToolManager
		/// </summary>
		/// <param name="tool"></param>
		internal void Add(Tool tool)
		{
			toolList.Add(tool);
		}

		/// <summary>
		/// Insert a new tool into the ToolManager
		/// </summary>
		/// <param name="nIndex"></param>
		/// <param name="tool"></param>
		internal void Insert(int nIndex, Tool tool)
		{
			toolList.Insert(nIndex, tool);
		}

		/// <summary>
		/// Remove the given tool from the ToolManager
		/// </summary>
		/// <param name="tool"></param>
		internal void Remove(Tool tool)
		{
			toolList.Remove(tool);
		}

		/// <summary>
		/// Remove the tool at the supplied index
		/// </summary>
		/// <param name="nIndex"></param>
		internal void RemoveAt(int nIndex)
		{
			toolList.RemoveAt(nIndex);
		}

		/// <summary>
		/// Remove all tool definitions from the ToolManager
		/// </summary>
		internal void Clear()
		{
			toolList.Clear();
		}
		#endregion

		#region IEnumerable and IEnumerator Implementations
		public IEnumerator GetEnumerator()
		{
			return (IEnumerator)this;
		}

		public bool MoveNext()
		{
			if (nCurrent < toolList.Count)
			{
				nCurrent++;
				return true;
			}
			else
			{
				Reset();
				return false;
			}
		}

		public object Current
		{
			get { return toolList[ nCurrent-1 ]; }
		}

		public void Reset()
		{
			nCurrent = 0;
		}
		#endregion
	}
}
