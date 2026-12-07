using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

using Miszou.ToolManager;

namespace ToolManagerDemo
{
	public partial class Form1 : Form
	{
		protected Miszou.ToolManager.Tools mTools;

		public Form1()
		{
			InitializeComponent();
			InitializeTools();

			listBox1.SelectedIndex = 0;
			textBox1.Text =
				"This contrived list of items corresponds to the $(SearchTerm) macro. To test it, " +
				"simply select a word in the list and then launch either the Dictionary or Thesaurus tools.\r\n\r\n" +
				"The Notepad tool will prompt you for a filename to edit. Notice that any macros you enter are " +
				"automtically expanded, so you can always see the command that will be executed.\r\n\r\n" +
				"The Calculator tool will launch immediately, as it requires no command-line arguments.\r\n\r\n" +
				"The \"Who am I?\" tool simply outputs your computer name and username in a command window, " +
				"using Macros to obtain the information.\r\n\r\n" +
				"The Windows Explorer tool is a \"fixed\" tool. This means that it cannot be modified by your end user. " +
				"This is only really useful for controlled corporate environments, where you can guarantee the availability "+
				"of specific tools to your users. In this case, it opens a new instance of Windows Explorer with " +
				"the ToolManagerDemo program selected.\r\n\r\n" +
				"Note: You can use Directory or Command macros in any of the Command, Arguments or Initial Directory fields, " +
				"and they will be expanded correctly, even though the popup macro lists appear next to a single control. " + 
				"For example, the Dictionary tool uses a Command Argument macro in the command itself, and the " +
				"Windows Explorer tool uses a Directory macro as an argument.";
		}

		protected void InitializeTools()
		{
			// List of Command Macros supported by your application
			List<Macro> macroList = new List<Macro>();
			macroList.Add(new Macro("$(SearchTerm)", "Search Term"));
			macroList.Add(new Macro(string.Empty, string.Empty));
			macroList.Add(new Macro("$(Date)", "System Date"));
			macroList.Add(new Macro("$(Time)", "System Time"));
			macroList.Add(new Macro(string.Empty, string.Empty));
			macroList.Add(new Macro("$(ComputerName)", "Computer Name" ));
			macroList.Add(new Macro("$(UserName)", "User Name"));

			// Folder macros
			List<Macro> folderList = new List<Macro>();
			folderList.Add(new Macro("$(AppDir)", "Application Directory"));
			folderList.Add(new Macro("$(ProgramFiles)", "Program Files"));
			folderList.Add(new Macro("$(MyDocuments)", "My Documents"));

			// Tool images
			ImageList imageList = new ImageList();
			imageList.Images.Add("Calculator", global::ToolManagerDemo.Properties.Resources.IMG_CALC);
			imageList.Images.Add("Console", global::ToolManagerDemo.Properties.Resources.IMG_CONSOLE);
			imageList.Images.Add("Pencil", global::ToolManagerDemo.Properties.Resources.IMG_PENCIL);

			// Ordinarily, we should load the tools from a folder that a non-priveleged user can
			// write to, such as Environment.SpecialFolder.LocalApplicationData.
			// However, for the purposes of this Demo project and the lack of a proper installation package,
			// the Tool data is stored in the application folder instead.
			string strFile = Path.Combine( Application.StartupPath, "Tools.xml");

			// Create the ToolManager
			mTools = new Tools(strFile,
				macroList, folderList, new Tools.MacroExpander(ExpandToolMacros), imageList);

			// Load the Fixed tools.
			// This file can be stored in an area that non-priveleged users cannot write to, such 
			// as the application installation folder.
			string strFixedTools = Path.Combine( Application.StartupPath, "FixedTools.xml" );
			mTools.LoadFixedTools(strFixedTools);

			// Add the tools to the menu and toolbar
			mTools.BuildToolMenu(mnuTools, 0);
			mTools.BuildToolBar(toolStrip1, 2, false, ToolStripItemDisplayStyle.ImageAndText);
		}

		/// <summary>
		/// Delegate that is called by the ToolManager when Macro Expansion is required.
		/// It is up to you to define appropriate behavior here, as the ToolManager has no
		/// idea of the meaning of your macros.
		/// </summary>
		/// <param name="str"></param>
		/// <returns></returns>
		protected String ExpandToolMacros(String str)
		{
			// Command Expansion
			str = str.Replace("$(SearchTerm)", listBox1.Items[ listBox1.SelectedIndex ].ToString() );
			str = str.Replace("$(Date)", DateTime.Today.ToShortDateString());
			str = str.Replace("$(Time)", DateTime.Now.ToShortTimeString());
			str = str.Replace("$(ComputerName)", SystemInformation.ComputerName );
			str = str.Replace("$(UserName)", Environment.UserName);

			// Folder Expansion
			str = str.Replace("$(AppDir)", Application.StartupPath);
			str = str.Replace("$(ProgramFiles)", Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles));
			str = str.Replace("$(MyDocuments)", Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));

			return str;
		}

		/// <summary>
		/// Open the Tool Editor
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void mnuTools_Click(object sender, EventArgs e)
		{
			if (mTools.Edit(Tools.EditFlags.AllowLockedUIEdit | Tools.EditFlags.PromptToSave | Tools.EditFlags.ShowToolBarButton) == DialogResult.OK)
			{
				// Remove the old tools from the menu/toolbar
				mTools.RemoveToolMenu(mnuTools);
				mTools.RemoveToolBar(toolStrip1);

				// Add the new tool defintions
				mTools.BuildToolMenu(mnuTools, 0);
				mTools.BuildToolBar(toolStrip1, 2, false, ToolStripItemDisplayStyle.ImageAndText);
			}
		}

		#region BoilerPlate Command Handlers
		private void mnuExit_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void aboutToolStripMenuItem1_Click(object sender, EventArgs e)
		{
			MessageBox.Show(
				"ToolManager Demo Application\r\n\r\n" +
				"www.miszou.com",
				"About",
				MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
		#endregion
	}
}