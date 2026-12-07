using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Miszou.ToolManager
{
	public partial class ToolEditorDlg : Form
	{
		#region Member Variables
		protected int _prevIndex = -1;
		protected bool _bUpdatingList = false;
		protected bool _bUpdatingText = false;
		protected bool _bChanged = false;
		protected bool _bAllowClose = true;
		protected Tools.EditFlags _flags;
		protected Tools _tools;

		// Delegate method to expand the macros.
		protected delegate void ClickHander(object sender, EventArgs e);
		#endregion

		#region Constructors
		internal ToolEditorDlg()
		{
			InitializeComponent();
		}

		/// <summary>
		/// Construct the ToolEditorDlg to allow the user to manage their list of Tools.
		/// </summary>
		/// <param name="toolList">The list of Tools to be managed by this Dialog</param>
		/// <param name="bPromptToSave">Boolean indiating whether to prompt the user if
		/// changes are made and then cancel is pressed</param>
		internal ToolEditorDlg(Tools toolList, Tools.EditFlags flags, ImageList imgList)
		{
			InitializeComponent();

			_tools = toolList;
			_flags = flags;
			this.MinimumSize = new Size(384, 427);
			
			InitializeImageList(imgList);
			InitializeShortcutKeys();
			InitializeToolList();

			if ( ( ( _flags & Tools.EditFlags.ShowToolBarButton ) != Tools.EditFlags.ShowToolBarButton ) ||
				imgList == null)
			{
				int nHeight = HideControl(chkToolButton);
				panelImages.Top += nHeight;
			}

			// Initialize the command and Directory macro lists
			InitializeMacros(
				_tools.CommandMacros,
				contextMenuArgs,
				new Miszou.ToolManager.ToolEditorDlg.ClickHander( CommandItem_Click ) );
			InitializeMacros(
				_tools.DirectoryMacros,
				contextMenuDirs,
				new Miszou.ToolManager.ToolEditorDlg.ClickHander( DirectoryItem_Click ) );

			// Initial state of the window...
			UpdateControlState();
			_bChanged = false;
		}
		#endregion

		#region Initialization
		/// <summary>
		/// Make a copy of the Tools list so that we can modify it and rollback
		/// to the original, if the dialog is cancelled
		/// </summary>
		protected void InitializeToolList()
		{
			foreach (Tool tool in _tools)
				lstTools.Items.Add( new Tool( tool ) );
			if (lstTools.Items.Count > 0)
				RestoreTool(0);
		}

		protected void InitializeShortcutKeys()
		{
			cboHotKey.Items.Add(Keys.None);
			for (Keys key = Keys.A; key <= Keys.Z; key++)
				cboHotKey.Items.Add(key);
			for (Keys key = Keys.D0; key <= Keys.D0; key++)
				cboHotKey.Items.Add(key);
			for (Keys key = Keys.NumPad0; key <= Keys.NumPad9; key++)
				cboHotKey.Items.Add(key);
			for (Keys key = Keys.F1; key <= Keys.F12; key++)
				cboHotKey.Items.Add(key);
			cboHotKey.SelectedIndex = 0;
		}

		protected void InitializeImageList(ImageList imgList)
		{
			if (imgList == null)
				HideControl(panelImages);
			else
				cboImage.SetImageList(imgList);
		}

		protected int HideControl(Control ctl)
		{
			int nHeight = ( ctl.Height + ( panelBottom.Top - panelTop.Bottom ) );
			panelTop.Height += nHeight;
			panelBottom.Top += nHeight;
			Size sz = this.MinimumSize;
			sz.Height -= nHeight;
			this.MinimumSize = sz;
			this.Height -= nHeight;
			ctl.Visible = false;
			return nHeight;
		}
		#endregion

		#region Macro Handling
		/// <summary>
		/// Adds the Macros in the macroList to the specified menu
		/// </summary>
		/// <param name="macroList">List of macros to add</param>
		/// <param name="menu">The menu to which to add the macros</param>
		/// <param name="handler">A Handler function to be invoked when the user clicks a macro item in a menu</param>
		protected void InitializeMacros(List<Macro> macroList, ContextMenuStrip menu, ClickHander handler)
		{
			menu.Items.Clear();
			foreach (Macro macro in macroList)
			{
				ToolStripItem item = null;
				// Macros with string.Empty as their name are interpreted as Separator items.
				if (macro.Name.CompareTo(string.Empty) == 0)
					item = new ToolStripSeparator();
				else
				{
					item = menu.Items.Add(macro.Description);
					item.Tag = macro;
					item.Click += new EventHandler(handler);
				}
				menu.Items.Add(item);
			}
		}

		/// <summary>
		/// Command handler that replaces the current selection in the Arguments textbox with the
		/// macro name, when a Command macro is selected.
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
		/// Command handler that replaces the text in the Directory textbox with the
		/// macro name, when a Directory macro is selected.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		void DirectoryItem_Click(object sender, EventArgs e)
		{
			ToolStripItem item = sender as ToolStripItem;
			if (item != null)
			{
				Macro macro = item.Tag as Macro;
				if (macro != null)
				{
					txtInitialDir.Text = macro.Name;
				}
			}
		}
		#endregion

		#region Add / Delete
		/// <summary>
		/// Add a new Tool to the list
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void btnAdd_Click(object sender, EventArgs e)
		{
			SaveTool(_prevIndex);
			Tool tool = new Tool(
				"[New Tool " + lstTools.Items.Count.ToString() + "]",
				_tools );
			int nIndex = lstTools.Items.Add( tool );
			RestoreTool(nIndex);
		}

		/// <summary>
		/// Delete the currently selected Tool from the list
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void btnDelete_Click(object sender, EventArgs e)
		{
			if (lstTools.SelectedIndex != -1)
			{
				int nIndex = lstTools.SelectedIndex;
				_bUpdatingList = true;
				lstTools.Items.Remove(lstTools.Items[lstTools.SelectedIndex]);
				_bUpdatingList = false;
				RestoreTool(nIndex < lstTools.Items.Count ? nIndex : lstTools.Items.Count - 1);
			}
			UpdateControlState();
		}
		#endregion

		#region Update Tools when ListBox Selection changes
		/// <summary>
		/// When the selecteditem in the listbox changes, save the current values and 
		/// populate the dialog controls with the newly selected Tool values.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void lstTools_SelectedIndexChanged(object sender, EventArgs e)
		{
			SaveTool(_prevIndex);
			RestoreTool(lstTools.SelectedIndex);

			UpdateControlState();

			_prevIndex = lstTools.SelectedIndex;
		}

		/// <summary>
		/// Saves the current Tool values into the Tool at the given index in the ListBox
		/// </summary>
		/// <param name="nIndex"></param>
		protected void SaveTool(int nIndex)
		{
			// Don't try to save the current Tool values if we are messing with the list indexes...
			if (_bUpdatingList)
				return;

			_bUpdatingText = true;

			// Remember the old tool values
			if (nIndex != -1)
			{
				Tool prevTool = lstTools.Items[nIndex] as Tool;
				if (prevTool != null)
				{
					if (prevTool.Title != txtTitle.Text ||
						prevTool.Command != txtCommand.Text ||
						prevTool.Args != txtArgs.Text ||
						prevTool.InitialDir != txtInitialDir.Text ||
						prevTool.Prompt != chkPrompt.Checked ||
						prevTool.ImageIndex != cboImage.SelectedImageIndex ||
						prevTool.ShortcutKey != this.ShortcutKey ||
						prevTool.ShowOnToolbar != chkToolButton.Checked )
						_bChanged = true;
					prevTool.Title = txtTitle.Text;
					prevTool.Command = txtCommand.Text;
					prevTool.Args = txtArgs.Text;
					prevTool.InitialDir = txtInitialDir.Text;
					prevTool.Prompt = chkPrompt.Checked;
					prevTool.ImageIndex = cboImage.SelectedImageIndex;
					prevTool.ShortcutKey = this.ShortcutKey;
					prevTool.ShowOnToolbar = chkToolButton.Checked;
				}
			}
			_bUpdatingText = false;
		}

		/// <summary>
		/// Copy the Tool values out of the tool at the specified index and
		/// put them into the dialog controls for editing.
		/// </summary>
		/// <param name="nIndex"></param>
		protected void RestoreTool(int nIndex)
		{
			// Don't try to restore the current Tool values if we are messing with the list indexes...
			if (_bUpdatingList)
				return;

			_bUpdatingText = true;

			// Load up the new tool values
			lstTools.SelectedIndex = nIndex;

			// Copy the tool values
			if (lstTools.SelectedIndex != -1)
			{
				Tool tool = lstTools.Items[nIndex] as Tool;
				if (tool != null)
				{
					txtTitle.Text = tool.Title;
					txtArgs.Text = tool.Args;
					txtCommand.Text = tool.Command;
					txtInitialDir.Text = tool.InitialDir;
					chkPrompt.Checked = tool.Prompt;
					cboImage.SelectedImageIndex = tool.ImageIndex;
					this.ShortcutKey = tool.ShortcutKey;
					chkToolButton.Checked = tool.ShowOnToolbar;
				}
			}
			// No Tool is selected, so blank the dialog controls
			else
			{
				txtTitle.Text = string.Empty;
				txtArgs.Text = string.Empty;
				txtCommand.Text = string.Empty;
				txtInitialDir.Text = string.Empty;
				chkPrompt.Checked = false;
				cboImage.SelectedIndex = -1;
				this.ShortcutKey = Keys.None;
				chkToolButton.Checked = false;
			}
			_bUpdatingText = false;
		}

		/// <summary>
		/// Maintain a sensible state for the dialog controls
		/// </summary>
		protected void UpdateControlState()
		{
			if (_bUpdatingList)
				return;

			bool bLocked = (lstTools.SelectedIndex != -1 && ((Tool)lstTools.Items[lstTools.SelectedIndex]).Locked);

			txtTitle.ReadOnly = !(lstTools.SelectedIndex != -1 && !bLocked);
			txtCommand.ReadOnly = !(lstTools.SelectedIndex != -1 && !bLocked);
			txtArgs.ReadOnly = !(lstTools.SelectedIndex != -1 && !bLocked);
			txtInitialDir.ReadOnly = !(lstTools.SelectedIndex != -1 && !bLocked);
			btnBrowse.Enabled = (lstTools.SelectedIndex != -1 && !bLocked);
			btnArgs.Enabled = (_tools.CommandMacros.Count > 0 && lstTools.SelectedIndex != -1 && !bLocked);
			btnDir.Enabled = (_tools.DirectoryMacros.Count > 0 && lstTools.SelectedIndex != -1 && !bLocked);
			btnDelete.Enabled = (lstTools.SelectedIndex != -1 && !bLocked);
			btnMoveUp.Enabled = (lstTools.SelectedIndex > 0);
			btnMoveDown.Enabled = (lstTools.SelectedIndex >= 0 && lstTools.SelectedIndex < lstTools.Items.Count - 1);
			chkPrompt.Enabled = (lstTools.SelectedIndex != -1 && !bLocked);

			// UI appearance
			bool bAllowLockedUIEdit = ((_flags & Tools.EditFlags.AllowLockedUIEdit) == Tools.EditFlags.AllowLockedUIEdit);
			cboImage.Enabled = (lstTools.SelectedIndex != -1 && ( !bLocked || bAllowLockedUIEdit ) );
			chkALT.Enabled = (lstTools.SelectedIndex != -1 && ( !bLocked || bAllowLockedUIEdit ) );
			chkShift.Enabled = (lstTools.SelectedIndex != -1 && ( !bLocked || bAllowLockedUIEdit ) );
			chkControl.Enabled = (lstTools.SelectedIndex != -1 && ( !bLocked || bAllowLockedUIEdit ) );
			cboHotKey.Enabled = (lstTools.SelectedIndex != -1 && ( !bLocked || bAllowLockedUIEdit ) );
			chkToolButton.Enabled = (lstTools.SelectedIndex != -1 && ( !bLocked || bAllowLockedUIEdit ) );

			panelLocked.Visible = bLocked;
		}
		#endregion

		#region Shortcut Key Helper
		protected Keys ShortcutKey
		{
			get
			{	
				return
					( chkALT.Checked ? Keys.Alt : 0 ) |
					( chkControl.Checked ? Keys.Control : 0 ) |
					( chkShift.Checked ? Keys.Shift : 0 ) |
					( (Keys)cboHotKey.Items[ cboHotKey.SelectedIndex ] );
			}
			set
			{
				chkALT.Checked = ((value & Keys.Alt) != 0);
				chkControl.Checked = ((value & Keys.Control) != 0);
				chkShift.Checked = ((value & Keys.Shift) != 0);
				cboHotKey.SelectedIndex = cboHotKey.FindStringExact( ((Keys)(value & ~(Keys.Alt|Keys.Control|Keys.Shift))).ToString() );
			}
		}
		#endregion

		#region TextChanged Event Handlers
		private void txtTitle_TextChanged(object sender, EventArgs e)
		{
			// Don't worry about this event if we changed the text programmatically...
			if (_bUpdatingText)
				return;

			// Hideous hackery begins...
			// Basically, If an item in a listbox changes, such that the listbox needs to update its display,
			// the update will never happen. object.ToString() is called when the item is first added to the
			// listbox and subsequent changes to the underlying item do not trigger the listbox to call ToString()
			// again.
			// So, the 'workaround' is to remove the item from the listbox and then re-insert it at its original
			// position. Unfortunately, this plays havoc with all the ItemChanged event handlers, so we have to be
			// very careful when removing/inserting the item. Therefore, we have several boolean flags (such as
			// _bUpdatingList) that prevent updates from occurring when we are modifying the list programmatically.
			int nIndex = lstTools.SelectedIndex;
			Tool tool = lstTools.Items[ lstTools.SelectedIndex ] as Tool;
			if (tool != null)
			{
				_bUpdatingList = true;
				lstTools.Items.RemoveAt(nIndex);
				_bUpdatingList = false;
				tool.Title = txtTitle.Text;
				lstTools.Items.Insert(nIndex, tool);
				RestoreTool(nIndex);
				_bChanged = true;
			}
		}

		private void txtCommand_TextChanged(object sender, EventArgs e)
		{
			if (!_bUpdatingText )
				_bChanged = true;
		}

		private void txtArgs_TextChanged(object sender, EventArgs e)
		{
			if (!_bUpdatingText)
				_bChanged = true;
		}

		private void txtInitialDir_TextChanged(object sender, EventArgs e)
		{
			if (!_bUpdatingText)
				_bChanged = true;
		}

		private void chkPrompt_CheckedChanged(object sender, EventArgs e)
		{
			if (!_bUpdatingText)
				_bChanged = true;
		}
		#endregion

		#region Change Tool Order
		/// <summary>
		/// Move the selected Tool up one position
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void btnMoveUp_Click(object sender, EventArgs e)
		{
			MoveTool(-1);
		}

		/// <summary>
		/// Move the selected Tool down one position
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void btnMoveDown_Click(object sender, EventArgs e)
		{
			MoveTool(1);
		}

		/// <summary>
		/// Move the selected Tool up or down.
		/// </summary>
		/// <param name="nOffset"></param>
		protected void MoveTool(int nOffset)
		{
			// Remove the Tool from the List
			_bUpdatingList = true;
			int nIndex = lstTools.SelectedIndex;
			Tool tool = lstTools.Items[nIndex] as Tool;
			lstTools.Items.Remove(lstTools.Items[nIndex]);

			// Reinsert the Tool at the new position
			lstTools.Items.Insert(nIndex + nOffset, tool);
			_bUpdatingList = false;
			RestoreTool(nIndex + nOffset);
		}
		#endregion

		#region Button Command Handlers
		private void btnBrowse_Click(object sender, EventArgs e)
		{
			OpenFileDialog dlg = new OpenFileDialog();
			dlg.Filter = "All Executables (*.exe;*.com;*.pif;*.bat;*.cmd)|*.exe;*.com;*.pif;*.bat;*.cmd|" +
				"Command Files (*.cmd)|*.cmd|" +
				"Information Files (*.pif)|*.pif|" +
				"Batch Files (*.bat;*.cmd)|*.bat;*.cmd|" +
				"All Files (*.*)|*.*";
			dlg.Multiselect = false;
			dlg.ReadOnlyChecked = true;
			if (dlg.ShowDialog() == DialogResult.OK)
				txtCommand.Text = dlg.FileName;
		}

		private void btnArgs_Click(object sender, EventArgs e)
		{
			Point p = panelBottom.PointToScreen( btnArgs.Location);
			contextMenuArgs.Show(p.X, p.Y + btnArgs.Height);
		}

		private void btnDir_Click(object sender, EventArgs e)
		{
			Point p = panelBottom.PointToScreen(btnDir.Location);
			contextMenuDirs.Show(p.X, p.Y + btnDir.Height);
		}
		#endregion

		#region OK / Cancel
		/// <summary>
		/// OK button was clicked, so save changes and close the dialog
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void btnOK_Click(object sender, EventArgs e)
		{
			SaveChanges();
		}

		/// <summary>
		/// Cancel button was clicked.
		/// If there are changes and we are supposed to prompt the user, throw up a message box.
		/// Otherwise, just close the dialog without saving anything.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void btnCancel_Click(object sender, EventArgs e)
		{
			if (_bChanged && ( _flags & Tools.EditFlags.PromptToSave ) == Tools.EditFlags.PromptToSave )
			{
				switch (MessageBox.Show(
				"Do you want to save your changes",
				Application.ProductName,
				MessageBoxButtons.YesNoCancel,
				MessageBoxIcon.Question,
				MessageBoxDefaultButton.Button1))
				{
					case DialogResult.Yes:
						SaveChanges();
						this.DialogResult = DialogResult.OK;
						break;

					case DialogResult.No:
						this.DialogResult = DialogResult.Cancel;
						break;

					case DialogResult.Cancel:
						_bAllowClose = false;
						return;
				}
			}
			else
				this.DialogResult = DialogResult.Cancel;
			this.Close();
		}

		/// <summary>
		/// Copy our modified Tools back into the main Tools list
		/// </summary>
		protected void SaveChanges()
		{
			SaveTool(lstTools.SelectedIndex);
			_tools.Clear();
			foreach (Object obj in lstTools.Items)
			{
				Tool tool = obj as Tool;
				if (tool != null)
					_tools.Add(tool);
			}
		}

		/// <summary>
		/// If the user cancels the Prompt dialog, the dialog will still try to close.
		/// This handler will prevent the dialog from closing, if the Prompt message is cancelled.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void ToolEditorDlg_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (!_bAllowClose)
			{
				_bAllowClose = true;
				e.Cancel = true;
			}
		}
		#endregion
	}
}