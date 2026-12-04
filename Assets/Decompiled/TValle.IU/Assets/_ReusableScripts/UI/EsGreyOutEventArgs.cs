using System;

namespace Assets._ReusableScripts.UI
{
	[Serializable]
	public class EsGreyOutEventArgs : EventArgs
	{
		public bool esGreyOut;

		public bool greyedOutEsInvisible;
	}
}
