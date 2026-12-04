using System;
using System.Collections.Generic;

namespace com.ootii.Actors.Inventory
{
	[Serializable]
	public class BasicInventorySet
	{
		public string _ID = "";

		public bool _IsEnabled = true;

		public int _Stance = -1;

		public int _DefaultForm = -1;

		public List<BasicInventorySetItem> Items = new List<BasicInventorySetItem>();

		public string ID
		{
			get
			{
				return _ID;
			}
			set
			{
				_ID = value;
			}
		}

		public bool IsEnabled
		{
			get
			{
				return _IsEnabled;
			}
			set
			{
				_IsEnabled = value;
			}
		}

		public int Stance
		{
			get
			{
				return _Stance;
			}
			set
			{
				_Stance = value;
			}
		}

		public int DefaultForm
		{
			get
			{
				return _DefaultForm;
			}
			set
			{
				_DefaultForm = value;
			}
		}
	}
}
