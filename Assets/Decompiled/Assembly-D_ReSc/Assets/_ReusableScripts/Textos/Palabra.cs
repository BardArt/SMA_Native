using System;
using System.Globalization;
using UnityEngine;

namespace Assets._ReusableScripts.Textos
{
	[Serializable]
	public class Palabra
	{
		public string text;

		[NonSerialized]
		public string textPrimeraMayus;

		private const float minChance = 0.0001f;

		[Range(0.0001f, 100f)]
		public float chance = 50f;

		public RestriccionDeEdad restriccion;

		public void FixChance()
		{
			if (chance < 0.0001f)
			{
				chance = 0.0001f;
			}
		}

		public void FixText()
		{
			text = text.Trim();
			text = text.ToLower(CultureInfo.InvariantCulture);
		}

		public void Init()
		{
			textPrimeraMayus = text.FirstLetterToUpperCaseOthersToLower();
		}

		public virtual T Copy<T>() where T : Palabra
		{
			return (T)MemberwiseClone();
		}
	}
}
