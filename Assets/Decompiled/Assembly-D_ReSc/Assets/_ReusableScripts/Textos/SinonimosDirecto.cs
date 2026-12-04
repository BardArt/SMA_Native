using System;
using System.Globalization;
using UnityEngine;

namespace Assets._ReusableScripts.Textos
{
	[Serializable]
	public sealed class SinonimosDirecto : SinonimosBase
	{
		[SerializeField]
		private string target;

		[ReadOnlyUI]
		public string fixedTarget;

		public void FixText()
		{
			fixedTarget = target.Trim();
			fixedTarget = target.ToLower(CultureInfo.InvariantCulture);
		}

		public string GetItemOriginal()
		{
			return fixedTarget;
		}
	}
}
