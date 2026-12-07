using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace Miszou.ToolManager
{
	internal class ImageCombo : ComboBox
	{
		protected ImageList _imageList;

		internal void SetImageList( ImageList imgList )
		{
			_imageList = imgList;

			// Initialize the ImageCombo
			this.Items.Clear();
			this.Items.Add(new ImageComboItem(string.Empty, -1));
			foreach (string strKey in _imageList.Images.Keys)
				this.Items.Add(new ImageComboItem(strKey, _imageList.Images.IndexOfKey( strKey ) ));
		}

		public ImageCombo()
		{
			DrawMode = DrawMode.OwnerDrawFixed;
		}

		internal int SelectedImageIndex
		{
			get
			{
				if (SelectedIndex == -1 || Items[SelectedIndex] == null)
					return -1;
				return ((ImageComboItem)Items[SelectedIndex]).ImageIndex;
			}
			set
			{
				for (int nIndex = 0; nIndex < this.Items.Count; nIndex++ )
				{
					ImageComboItem item = (ImageComboItem)this.Items[nIndex];
					if (item.ImageIndex == value)
					{
						this.SelectedIndex = nIndex;
						return;
					}
					this.SelectedIndex = -1;
				}
			}			
		}

		protected override void OnDrawItem(DrawItemEventArgs ea)
		{
			ea.DrawBackground();
			ea.DrawFocusRectangle();

			if (ea.Index != -1 )
			{
				ImageComboItem item = (ImageComboItem)Items[ea.Index];

				if (item.ImageIndex != -1)
				{
					_imageList.Draw(ea.Graphics, ea.Bounds.Left, ea.Bounds.Top, item.ImageIndex);
					ea.Graphics.DrawString(item.Text, ea.Font, new
						SolidBrush(ea.ForeColor), ea.Bounds.Left + _imageList.ImageSize.Width, ea.Bounds.Top);
				}
				else
				{
					ea.Graphics.DrawString(item.Text, ea.Font, new
						SolidBrush(ea.ForeColor), ea.Bounds.Left, ea.Bounds.Top);
				}
			}

			base.OnDrawItem(ea);
		}
	}

	internal class ImageComboItem
	{
		protected string _text;
		protected int _imageIndex;

		internal ImageComboItem(string text, int imageIndex)
		{
			_text = text;
			_imageIndex = imageIndex;
		}

		internal string Text
		{
			get { return _text; }
			set { _text = value; }
		}

		internal int ImageIndex
		{
			get { return _imageIndex; }
			set { _imageIndex = value; }
		}

		public override string ToString()
		{
			return _text;
		}
	}
}