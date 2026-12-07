using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Miszou.ToolManager
{
	/// <summary>
	/// Dialog to prompt the user for command arguments before exectutio
	/// </summary>
	internal partial class ToolPromptDlg : Form
	{
		#region Member Variables
		protected Tool _tool;
		#endregion

		#region Constructors
		/// <summary>
		/// Default Constructor
		/// </summary>
		internal ToolPromptDlg( )
		{
			InitializeComponent();
		}

		/// <summary>
		/// Constructor that initializes the ToolPromptDlg with an instance of a Tool
		/// </summary>
		/// <param name="tool"></param>
		internal ToolPromptDlg(Tool tool)
		{
			_tool = tool;
			InitializeComponent();
			InitializeDialog();
		}
		#endregion

		#region Initialization
		/// <summary>
		/// Initialize the Dialog before display
		/// </summary>
		protected void InitializeDialog()
		{
			// Replace & with empty string and replace && with single &
			// This is necessary because the tool may have an '&' in the name, which would be used
			// as a keyboard shortcut from the menu.
			this.Text = _tool.Title.Replace("&&", "\t");
			this.Text = this.Text.Replace("&", "");
			this.Text = this.Text.Replace("\t", "&");

			txtCmd.Text = _tool.Command + " " + _tool.Args;

			// Initialize the macro list
			InitializeMacros( _tool.CommandMacros, contextMenuArgs );
		}

		/// <summary>
		/// Initializes the pop-up menu for the application-specific macros
		/// </summary>
		/// <param name="macroList">The list of macros</param>
		/// <param name="menu">The menu to use for the macro items</param>
		protected void InitializeMacros(List<Macro> macroList, ContextMenuStrip menu)
		{
			if (macroList.Count == 0)
			{
				btnArgs.Enabled = false;
				return;
			}

			menu.Items.Clear();
			foreach (Macro macro in macroList)
			{
				ToolStripItem item = null;

				// Macros with an empty string for a name are interpreted as separators
				if (macro.Name.CompareTo(string.Empty) == 0)
					item = new ToolStripSeparator();
				else
				{
					item = menu.Items.Add(macro.Description);
					item.Tag = macro;
					item.Click += new EventHandler(CommandItem_Click);
				}
				menu.Items.Add(item);
			}
		}
		#endregion

		#region ToolPromptDlg Propterties
		/// <summary>
		/// Returns the arguments string, before macro expansion has taken place
		/// </summary>
		internal string Arguments
		{
			get { return txtArgs.Text; }
		}
		#endregion

		#region Command Handlers
		/// <summary>
		/// Replaces the selected text in the arguemnts textbox, with the macro name when a 
		/// macro is picked from the pop-up menu.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		void CommandItem_Click(object sender, EventArgs e)
		{
			ToolStripItem item = sender as ToolStripItem;
			if (item != null)
			{
				Macro macro = item.Tag as Macro;
				if (macro != null)
				{
					txtArgs.SelectedText = macro.Name;
				}
			}
		}

		/// <summary>
		/// Updates the CommandLine textbox with the complete command that will be executed.
		/// Calls the application-defined ToolManager.Tools.MacroExpander delegate to expand
		/// the macros.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void txtArgs_TextChanged(object sender, EventArgs e)
		{
			if ( _tool._cmdExpander == null )
				txtCmd.Text = _tool.Command + " " + txtArgs.Text;
			else
				txtCmd.Text = _tool.Command + " " + _tool._cmdExpander( txtArgs.Text );
		}

		/// <summary>
		/// Shows the pop-up list of macros when the button is clicked
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void btnArgs_Click(object sender, EventArgs e)
		{
			Point p = this.PointToScreen(btnArgs.Location);
			contextMenuArgs.Show(p.X, p.Y + btnArgs.Height);
		}
		#endregion
	}
}