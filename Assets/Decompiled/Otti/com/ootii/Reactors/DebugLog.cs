using System;
using UnityEngine;
using com.ootii.Base;

namespace com.ootii.Reactors
{
	[Serializable]
	[BaseName("Debug Log")]
	[BaseDescription("Writes a debug statement to the console.")]
	public class DebugLog : ReactorAction
	{
		public string _Text = "";

		public string Text
		{
			get
			{
				return _Text;
			}
			set
			{
				_Text = value;
			}
		}

		public DebugLog()
		{
		}

		public DebugLog(GameObject rOwner)
			: base(rOwner)
		{
		}

		public override bool Activate()
		{
			base.Activate();
			string text = ((mOwner != null) ? mOwner.name : "");
			int num = ((mMessage != null) ? mMessage.ID : 0);
			Debug.Log($"[{Time.time:f3}] name:{text} id:{num} msg:{_Text}");
			Deactivate();
			return true;
		}
	}
}
