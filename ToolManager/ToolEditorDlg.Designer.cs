namespace Miszou.ToolManager
{
	partial class ToolEditorDlg
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ToolEditorDlg));
			this.contextMenuDirs = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.chkPrompt = new System.Windows.Forms.CheckBox();
			this.txtInitialDir = new System.Windows.Forms.TextBox();
			this.txtArgs = new System.Windows.Forms.TextBox();
			this.btnBrowse = new System.Windows.Forms.Button();
			this.txtCommand = new System.Windows.Forms.TextBox();
			this.txtTitle = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.btnMoveDown = new System.Windows.Forms.Button();
			this.btnMoveUp = new System.Windows.Forms.Button();
			this.btnDelete = new System.Windows.Forms.Button();
			this.btnAdd = new System.Windows.Forms.Button();
			this.lstTools = new System.Windows.Forms.ListBox();
			this.label1 = new System.Windows.Forms.Label();
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnOK = new System.Windows.Forms.Button();
			this.contextMenuArgs = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.txtLockMessage = new System.Windows.Forms.TextBox();
			this.panelLocked = new System.Windows.Forms.Panel();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.btnArgs = new System.Windows.Forms.Button();
			this.btnDir = new System.Windows.Forms.Button();
			this.label6 = new System.Windows.Forms.Label();
			this.chkControl = new System.Windows.Forms.CheckBox();
			this.chkALT = new System.Windows.Forms.CheckBox();
			this.chkShift = new System.Windows.Forms.CheckBox();
			this.cboHotKey = new System.Windows.Forms.ComboBox();
			this.labelImage = new System.Windows.Forms.Label();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.panelBottom = new System.Windows.Forms.Panel();
			this.label7 = new System.Windows.Forms.Label();
			this.panelTop = new System.Windows.Forms.Panel();
			this.chkToolButton = new System.Windows.Forms.CheckBox();
			this.panelImages = new System.Windows.Forms.Panel();
			this.cboImage = new Miszou.ToolManager.ImageCombo();
			this.panelLocked.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.panelBottom.SuspendLayout();
			this.panelTop.SuspendLayout();
			this.panelImages.SuspendLayout();
			this.SuspendLayout();
			// 
			// contextMenuDirs
			// 
			this.contextMenuDirs.Name = "contextMenuDirs";
			this.contextMenuDirs.Size = new System.Drawing.Size(61, 4);
			// 
			// chkPrompt
			// 
			this.chkPrompt.AutoSize = true;
			this.chkPrompt.Location = new System.Drawing.Point(106, 105);
			this.chkPrompt.Name = "chkPrompt";
			this.chkPrompt.Size = new System.Drawing.Size(126, 17);
			this.chkPrompt.TabIndex = 38;
			this.chkPrompt.Text = "&Prompt for arguments";
			this.chkPrompt.UseVisualStyleBackColor = true;
			this.chkPrompt.CheckedChanged += new System.EventHandler(this.chkPrompt_CheckedChanged);
			// 
			// txtInitialDir
			// 
			this.txtInitialDir.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.txtInitialDir.Location = new System.Drawing.Point(106, 79);
			this.txtInitialDir.Name = "txtInitialDir";
			this.txtInitialDir.Size = new System.Drawing.Size(219, 20);
			this.txtInitialDir.TabIndex = 36;
			this.txtInitialDir.TextChanged += new System.EventHandler(this.txtInitialDir_TextChanged);
			// 
			// txtArgs
			// 
			this.txtArgs.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.txtArgs.Location = new System.Drawing.Point(106, 53);
			this.txtArgs.Name = "txtArgs";
			this.txtArgs.Size = new System.Drawing.Size(219, 20);
			this.txtArgs.TabIndex = 33;
			this.txtArgs.TextChanged += new System.EventHandler(this.txtArgs_TextChanged);
			// 
			// btnBrowse
			// 
			this.btnBrowse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.btnBrowse.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnBrowse.Location = new System.Drawing.Point(331, 26);
			this.btnBrowse.Name = "btnBrowse";
			this.btnBrowse.Size = new System.Drawing.Size(24, 21);
			this.btnBrowse.TabIndex = 31;
			this.btnBrowse.Text = "...";
			this.btnBrowse.UseVisualStyleBackColor = true;
			this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
			// 
			// txtCommand
			// 
			this.txtCommand.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.txtCommand.Location = new System.Drawing.Point(106, 26);
			this.txtCommand.Name = "txtCommand";
			this.txtCommand.Size = new System.Drawing.Size(219, 20);
			this.txtCommand.TabIndex = 30;
			this.txtCommand.TextChanged += new System.EventHandler(this.txtCommand_TextChanged);
			// 
			// txtTitle
			// 
			this.txtTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.txtTitle.Location = new System.Drawing.Point(106, 0);
			this.txtTitle.Name = "txtTitle";
			this.txtTitle.Size = new System.Drawing.Size(248, 20);
			this.txtTitle.TabIndex = 28;
			this.txtTitle.TextChanged += new System.EventHandler(this.txtTitle_TextChanged);
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(0, 86);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(79, 13);
			this.label5.TabIndex = 35;
			this.label5.Text = "&Initial Directory:";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(0, 60);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(60, 13);
			this.label4.TabIndex = 32;
			this.label4.Text = "A&rguments:";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(0, 34);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(57, 13);
			this.label3.TabIndex = 29;
			this.label3.Text = "&Command:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(0, 7);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(30, 13);
			this.label2.TabIndex = 27;
			this.label2.Text = "&Title:";
			// 
			// btnMoveDown
			// 
			this.btnMoveDown.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.btnMoveDown.Location = new System.Drawing.Point(279, 117);
			this.btnMoveDown.Name = "btnMoveDown";
			this.btnMoveDown.Size = new System.Drawing.Size(75, 23);
			this.btnMoveDown.TabIndex = 26;
			this.btnMoveDown.Text = "Move &Down";
			this.btnMoveDown.UseVisualStyleBackColor = true;
			this.btnMoveDown.Click += new System.EventHandler(this.btnMoveDown_Click);
			// 
			// btnMoveUp
			// 
			this.btnMoveUp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.btnMoveUp.Location = new System.Drawing.Point(279, 88);
			this.btnMoveUp.Name = "btnMoveUp";
			this.btnMoveUp.Size = new System.Drawing.Size(75, 23);
			this.btnMoveUp.TabIndex = 25;
			this.btnMoveUp.Text = "Move &Up";
			this.btnMoveUp.UseVisualStyleBackColor = true;
			this.btnMoveUp.Click += new System.EventHandler(this.btnMoveUp_Click);
			// 
			// btnDelete
			// 
			this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.btnDelete.Location = new System.Drawing.Point(279, 45);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(75, 23);
			this.btnDelete.TabIndex = 24;
			this.btnDelete.Text = "&Delete";
			this.btnDelete.UseVisualStyleBackColor = true;
			this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
			// 
			// btnAdd
			// 
			this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.btnAdd.Location = new System.Drawing.Point(279, 16);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(75, 23);
			this.btnAdd.TabIndex = 23;
			this.btnAdd.Text = "&Add";
			this.btnAdd.UseVisualStyleBackColor = true;
			this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
			// 
			// lstTools
			// 
			this.lstTools.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
						| System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.lstTools.FormattingEnabled = true;
			this.lstTools.IntegralHeight = false;
			this.lstTools.Location = new System.Drawing.Point(0, 16);
			this.lstTools.Name = "lstTools";
			this.lstTools.Size = new System.Drawing.Size(273, 124);
			this.lstTools.TabIndex = 22;
			this.lstTools.SelectedIndexChanged += new System.EventHandler(this.lstTools_SelectedIndexChanged);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(0, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(82, 13);
			this.label1.TabIndex = 21;
			this.label1.Text = "Me&nu Contents:";
			// 
			// btnCancel
			// 
			this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Location = new System.Drawing.Point(289, 381);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(75, 23);
			this.btnCancel.TabIndex = 40;
			this.btnCancel.Text = "Cancel";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
			// 
			// btnOK
			// 
			this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.btnOK.Location = new System.Drawing.Point(209, 381);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new System.Drawing.Size(75, 23);
			this.btnOK.TabIndex = 39;
			this.btnOK.Text = "OK";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			// 
			// contextMenuArgs
			// 
			this.contextMenuArgs.Name = "contextMenuArgs";
			this.contextMenuArgs.Size = new System.Drawing.Size(61, 4);
			// 
			// txtLockMessage
			// 
			this.txtLockMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.txtLockMessage.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.txtLockMessage.Location = new System.Drawing.Point(22, 3);
			this.txtLockMessage.Multiline = true;
			this.txtLockMessage.Name = "txtLockMessage";
			this.txtLockMessage.ReadOnly = true;
			this.txtLockMessage.Size = new System.Drawing.Size(162, 30);
			this.txtLockMessage.TabIndex = 41;
			this.txtLockMessage.Text = "The selected tool is locked and cannot be modified or removed.";
			// 
			// panelLocked
			// 
			this.panelLocked.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.panelLocked.Controls.Add(this.pictureBox1);
			this.panelLocked.Controls.Add(this.txtLockMessage);
			this.panelLocked.Location = new System.Drawing.Point(15, 381);
			this.panelLocked.Name = "panelLocked";
			this.panelLocked.Size = new System.Drawing.Size(187, 34);
			this.panelLocked.TabIndex = 42;
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = global::Miszou.ToolManager.Properties.Resources.IMG_ERROR;
			this.pictureBox1.Location = new System.Drawing.Point(0, 0);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(16, 16);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this.pictureBox1.TabIndex = 42;
			this.pictureBox1.TabStop = false;
			// 
			// btnArgs
			// 
			this.btnArgs.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.btnArgs.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnArgs.Image = ((System.Drawing.Image)(resources.GetObject("btnArgs.Image")));
			this.btnArgs.Location = new System.Drawing.Point(330, 54);
			this.btnArgs.Name = "btnArgs";
			this.btnArgs.Size = new System.Drawing.Size(24, 20);
			this.btnArgs.TabIndex = 34;
			this.btnArgs.UseVisualStyleBackColor = true;
			this.btnArgs.Click += new System.EventHandler(this.btnArgs_Click);
			// 
			// btnDir
			// 
			this.btnDir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.btnDir.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDir.Image = ((System.Drawing.Image)(resources.GetObject("btnDir.Image")));
			this.btnDir.Location = new System.Drawing.Point(331, 80);
			this.btnDir.Name = "btnDir";
			this.btnDir.Size = new System.Drawing.Size(24, 20);
			this.btnDir.TabIndex = 37;
			this.btnDir.UseVisualStyleBackColor = true;
			this.btnDir.Click += new System.EventHandler(this.btnDir_Click);
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(0, 150);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(48, 13);
			this.label6.TabIndex = 43;
			this.label6.Text = "Hot &Key:";
			// 
			// chkControl
			// 
			this.chkControl.AutoSize = true;
			this.chkControl.Location = new System.Drawing.Point(106, 149);
			this.chkControl.Name = "chkControl";
			this.chkControl.Size = new System.Drawing.Size(41, 17);
			this.chkControl.TabIndex = 44;
			this.chkControl.Text = "Ctrl";
			this.chkControl.UseVisualStyleBackColor = true;
			// 
			// chkALT
			// 
			this.chkALT.AutoSize = true;
			this.chkALT.Location = new System.Drawing.Point(151, 149);
			this.chkALT.Name = "chkALT";
			this.chkALT.Size = new System.Drawing.Size(38, 17);
			this.chkALT.TabIndex = 45;
			this.chkALT.Text = "Alt";
			this.chkALT.UseVisualStyleBackColor = true;
			// 
			// chkShift
			// 
			this.chkShift.AutoSize = true;
			this.chkShift.Location = new System.Drawing.Point(195, 149);
			this.chkShift.Name = "chkShift";
			this.chkShift.Size = new System.Drawing.Size(47, 17);
			this.chkShift.TabIndex = 46;
			this.chkShift.Text = "Shift";
			this.chkShift.UseVisualStyleBackColor = true;
			// 
			// cboHotKey
			// 
			this.cboHotKey.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.cboHotKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboHotKey.FormattingEnabled = true;
			this.cboHotKey.Location = new System.Drawing.Point(249, 143);
			this.cboHotKey.Name = "cboHotKey";
			this.cboHotKey.Size = new System.Drawing.Size(105, 21);
			this.cboHotKey.TabIndex = 47;
			// 
			// labelImage
			// 
			this.labelImage.AutoSize = true;
			this.labelImage.Location = new System.Drawing.Point(0, 8);
			this.labelImage.Name = "labelImage";
			this.labelImage.Size = new System.Drawing.Size(73, 13);
			this.labelImage.TabIndex = 48;
			this.labelImage.Text = "Button Image:";
			// 
			// groupBox1
			// 
			this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.groupBox1.Location = new System.Drawing.Point(-2, 127);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(362, 7);
			this.groupBox1.TabIndex = 50;
			this.groupBox1.TabStop = false;
			// 
			// panelBottom
			// 
			this.panelBottom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.panelBottom.Controls.Add(this.label7);
			this.panelBottom.Controls.Add(this.txtTitle);
			this.panelBottom.Controls.Add(this.btnBrowse);
			this.panelBottom.Controls.Add(this.txtArgs);
			this.panelBottom.Controls.Add(this.label2);
			this.panelBottom.Controls.Add(this.txtInitialDir);
			this.panelBottom.Controls.Add(this.btnDir);
			this.panelBottom.Controls.Add(this.btnArgs);
			this.panelBottom.Controls.Add(this.groupBox1);
			this.panelBottom.Controls.Add(this.label4);
			this.panelBottom.Controls.Add(this.label3);
			this.panelBottom.Controls.Add(this.cboHotKey);
			this.panelBottom.Controls.Add(this.txtCommand);
			this.panelBottom.Controls.Add(this.label5);
			this.panelBottom.Controls.Add(this.chkShift);
			this.panelBottom.Controls.Add(this.chkPrompt);
			this.panelBottom.Controls.Add(this.chkALT);
			this.panelBottom.Controls.Add(this.label6);
			this.panelBottom.Controls.Add(this.chkControl);
			this.panelBottom.Location = new System.Drawing.Point(10, 158);
			this.panelBottom.Name = "panelBottom";
			this.panelBottom.Size = new System.Drawing.Size(354, 166);
			this.panelBottom.TabIndex = 52;
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(8, 126);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(82, 13);
			this.label7.TabIndex = 51;
			this.label7.Text = "Display Settings";
			// 
			// panelTop
			// 
			this.panelTop.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
						| System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.panelTop.Controls.Add(this.label1);
			this.panelTop.Controls.Add(this.lstTools);
			this.panelTop.Controls.Add(this.btnAdd);
			this.panelTop.Controls.Add(this.btnDelete);
			this.panelTop.Controls.Add(this.btnMoveUp);
			this.panelTop.Controls.Add(this.btnMoveDown);
			this.panelTop.Location = new System.Drawing.Point(10, 12);
			this.panelTop.Name = "panelTop";
			this.panelTop.Size = new System.Drawing.Size(354, 140);
			this.panelTop.TabIndex = 53;
			// 
			// chkToolButton
			// 
			this.chkToolButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.chkToolButton.AutoSize = true;
			this.chkToolButton.Location = new System.Drawing.Point(116, 358);
			this.chkToolButton.Name = "chkToolButton";
			this.chkToolButton.Size = new System.Drawing.Size(149, 17);
			this.chkToolButton.TabIndex = 54;
			this.chkToolButton.Text = "Add this tool to the toolbar";
			this.chkToolButton.UseVisualStyleBackColor = true;
			// 
			// panelImages
			// 
			this.panelImages.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.panelImages.Controls.Add(this.labelImage);
			this.panelImages.Controls.Add(this.cboImage);
			this.panelImages.Location = new System.Drawing.Point(10, 330);
			this.panelImages.Name = "panelImages";
			this.panelImages.Size = new System.Drawing.Size(355, 22);
			this.panelImages.TabIndex = 52;
			// 
			// cboImage
			// 
			this.cboImage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this.cboImage.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cboImage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboImage.FormattingEnabled = true;
			this.cboImage.Location = new System.Drawing.Point(106, 0);
			this.cboImage.Name = "cboImage";
			this.cboImage.Size = new System.Drawing.Size(249, 21);
			this.cboImage.TabIndex = 51;
			// 
			// ToolEditorDlg
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(376, 416);
			this.ControlBox = false;
			this.Controls.Add(this.panelTop);
			this.Controls.Add(this.panelLocked);
			this.Controls.Add(this.btnCancel);
			this.Controls.Add(this.panelImages);
			this.Controls.Add(this.chkToolButton);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.panelBottom);
			this.MinimumSize = new System.Drawing.Size(384, 443);
			this.Name = "ToolEditorDlg";
			this.ShowInTaskbar = false;
			this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "External Tools";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ToolEditorDlg_FormClosing);
			this.panelLocked.ResumeLayout(false);
			this.panelLocked.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.panelBottom.ResumeLayout(false);
			this.panelBottom.PerformLayout();
			this.panelTop.ResumeLayout(false);
			this.panelTop.PerformLayout();
			this.panelImages.ResumeLayout(false);
			this.panelImages.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.ContextMenuStrip contextMenuDirs;
		private System.Windows.Forms.CheckBox chkPrompt;
		private System.Windows.Forms.Button btnDir;
		private System.Windows.Forms.Button btnArgs;
		private System.Windows.Forms.TextBox txtInitialDir;
		private System.Windows.Forms.TextBox txtArgs;
		private System.Windows.Forms.Button btnBrowse;
		private System.Windows.Forms.TextBox txtCommand;
		private System.Windows.Forms.TextBox txtTitle;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button btnMoveDown;
		private System.Windows.Forms.Button btnMoveUp;
		private System.Windows.Forms.Button btnDelete;
		private System.Windows.Forms.Button btnAdd;
		private System.Windows.Forms.ListBox lstTools;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnCancel;
		private System.Windows.Forms.Button btnOK;
		private System.Windows.Forms.ContextMenuStrip contextMenuArgs;
		private System.Windows.Forms.TextBox txtLockMessage;
		private System.Windows.Forms.Panel panelLocked;
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.CheckBox chkControl;
		private System.Windows.Forms.CheckBox chkALT;
		private System.Windows.Forms.CheckBox chkShift;
		private System.Windows.Forms.ComboBox cboHotKey;
		private System.Windows.Forms.Label labelImage;
		private System.Windows.Forms.GroupBox groupBox1;
		private ImageCombo cboImage;
		private System.Windows.Forms.Panel panelBottom;
		private System.Windows.Forms.Panel panelTop;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.CheckBox chkToolButton;
		private System.Windows.Forms.Panel panelImages;
	}
}