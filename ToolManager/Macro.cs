using System;
using System.Collections.Generic;
using System.Text;

namespace Miszou.ToolManager
{
	/// <summary>
	/// Macro Helper class that defines what a Macro looks like.
	/// The actual work of expanding macros is done by the application via a delegate function, 
	/// since the application is the only thing that knows the meanings of the macros and how
	/// to expand them.
	/// If necessary, you can add additional members to this class to support your application
	/// requirements. For example, an image could be added to be displayed on the popup menu that
	/// lists the Macros.
	/// </summary>
	public class Macro
	{
		#region Member Variables
		protected string _name;
		protected string _description;
		#endregion

		#region Constructor
		public Macro(string name, string description)
		{
			_name = name;
			_description = description;
		}
		#endregion

		#region Macro Properties
		public string Name
		{
			get { return _name; }
			set { _name = value; }
		}

		public string Description
		{
			get { return _description; }
			set { _description = value; }
		}
		#endregion
	}
}
