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
	public class Tool
	{
		#region Member Variables
		protected String _title;
		protected String _args;
		protected String _initialDir;
		protected String _command;
		protected int _imageIndex;
		protected ToolManager.Tools _tools; 
		protected bool _prompt = false;
		protected bool _bLocked = false;
		protected System.Windows.Forms.Keys _shortcutKey;
		protected bool _toolbar;
		
		internal Tools.MacroExpander _cmdExpander;
		#endregion

		#region Constructors
		/// <summary>
		/// Default Constructor
		/// </summary>
		internal Tool()
		{
		}

		/// <summary>
		/// Simple constructor used by the ToolEditorDlg when the user is creating a new tool definition
		/// </summary>
		/// <param name="title"></param>
		/// <param name="tools"></param>
		internal Tool(String title, Tools tools)
		{
			_title = title;
			_tools = tools;
			_cmdExpander = _tools.MacroDelegate;
			_imageIndex = -1;
		}

		/// <summary>
		/// Complex Constructor called by Tools.LoadTools to reconstruct the tool definitions from file
		/// </summary>
		/// <param name="title">Title of the tool.</param>
		/// <param name="command">The Command to execute</param>
		/// <param name="args">The Arguments to pass to the command</param>
		/// <param name="initialDir">The initial directory to start from, when the tools executed</param>
		/// <param name="prompt">Boolean value indicating whether to prompt the user for arguments.</param>
		/// <param name="fnCmdMacroExpander">Application-defined delegate for expanding the Command macros.</param>
		/// <param name="tools">The Tools object that this Tool is being added to.</param>
		internal Tool(String title, String command, String args, String initialDir, bool prompt, int imageIndex,
			Keys shortcutKey, bool toolbar, Tools.MacroExpander fnMacroExpander, ToolManager.Tools tools )
		{
			_title = title;
			_command = command;
			_args = args;
			_initialDir = initialDir;
			_prompt = prompt;
			_imageIndex = imageIndex;
			_shortcutKey = shortcutKey;
			_toolbar = toolbar;
			_cmdExpander = fnMacroExpander;
			_tools = tools;
		}

		/// <summary>
		/// Copy constructor
		/// </summary>
		/// <param name="tool">A Tool object that is copied into this Tool</param>
		internal Tool(Tool tool)
		{
			this._title = tool._title;
			this._command = tool._command;
			this._args = tool._args;
			this._initialDir = tool._initialDir;
			this._prompt = tool._prompt;
			this._cmdExpander = tool._cmdExpander;
			this._tools = tool._tools;
			this._bLocked = tool._bLocked;
			this._imageIndex = tool._imageIndex;
			this._shortcutKey = tool._shortcutKey;
			this._toolbar = tool._toolbar;
		}
		#endregion

		#region object Overrides
		public override String ToString()
		{
			return Title;
		}
		#endregion

		#region Tool Methods
		/// <summary>
		/// Executes this Tool
		/// </summary>
		public void Execute()
		{
			string strArgs = _args;
			string strDir = _initialDir;
			string strCmd = _command;

			// Prompt the user for arguments?
			if (_prompt)
			{
				ToolPromptDlg dlg = new ToolPromptDlg( this );
				if (dlg.ShowDialog() == DialogResult.OK)
					strArgs = dlg.Arguments;
				else
					return;
			}

			// Expand the macros
			if (_cmdExpander != null)
			{
				strArgs = _cmdExpander(strArgs);
				strDir = _cmdExpander(strDir);
				strCmd = _cmdExpander(strCmd);
			}

			// Execute the Tool
			try
			{
				System.Diagnostics.ProcessStartInfo pInfo = new System.Diagnostics.ProcessStartInfo(strCmd, strArgs);
				pInfo.ErrorDialog = true;
				pInfo.WorkingDirectory = strDir;
				System.Diagnostics.Process.Start(pInfo);
			}
			// Process.Start may throw an exception if the Tool fails to start. We have already handled this by setting
			// pInfo.ErrorDialog = true, so any further exceptions can be ignored...
			catch (Exception e)
			{
			}
		}

		/// <summary>
		/// Locks the tool against changes by the user.
		/// This method is called by Tools.LoadTools when loading the vendor-supplied, non-modifiable tool definitions
		/// </summary>
		/// <param name="bLocked"></param>
		internal void LockTool( bool bLocked )
		{
			_bLocked = bLocked;
		}
		#endregion

		#region Tool Properties
		public String Title
		{
			get { return _title; }
			set { _title = value; }
		}

		public String Command
		{
			get { return _command; }
			set { _command = value; }
		}

		public String Args
		{
			get { return _args; }
			set { _args = value; }
		}

		public String InitialDir
		{
			get { return _initialDir; }
			set { _initialDir = value; }
		}

		public bool Prompt
		{
			get { return _prompt; }
			set { _prompt = value; }
		}

		public int ImageIndex
		{
			get { return _imageIndex; }
			set { _imageIndex = value; }
		}

		public Keys ShortcutKey
		{
			get { return _shortcutKey; }
			set { _shortcutKey = value; }
		}

		public bool ShowOnToolbar
		{
			get { return _toolbar; }
			set { _toolbar = value; }			
		}

		public bool Locked
		{
			get { return _bLocked; }
		}

		public string ShortcutDisplayString
		{
			get
			{
				StringBuilder sb = new StringBuilder();
				if ((_shortcutKey & ~Keys.Control) !=_shortcutKey)
					AppendString(ref sb,"Ctrl");
				if ((_shortcutKey & ~Keys.Alt) != _shortcutKey)
					AppendString(ref sb, "Alt");
				if ((_shortcutKey & ~Keys.Shift) != _shortcutKey)
					AppendString(ref sb, "Shift");
				AppendString(ref sb, ((Keys)(_shortcutKey & ~(Keys.Alt | Keys.Control | Keys.Shift))).ToString());
				return sb.ToString();
			}
		}

		protected void AppendString(ref StringBuilder sb, string strAppend)
		{
			if (sb.Length > 0)
				sb.Append("+");
			sb.Append(strAppend);
		}

		/// <summary>
		/// Returns the list of CommandMacros from the containing Tools list.
		/// </summary>
		internal List<Macro> CommandMacros
		{
			get { return _tools.CommandMacros; }
		}

		#endregion
	}
}
