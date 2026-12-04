using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public abstract class DisplayableArgumentoDeEfecto<T> : ArgumentoDeEfecto<T>, IDisplayableArgumentoDeEfecto, IDisplayableArgCategorable where T : DisplayableArgumentoDeEfecto<T>
	{
		[SerializeField]
		private bool flagUpdateNonLocalizedText;

		[SerializeField]
		private bool flagUpdateNonLocalizedTextNext;

		public string nonLocalizedText;

		public abstract DisplayableBuffCategory displayableBuffType { get; }

		public bool flagUpdateNonLocalizedTextV2
		{
			get
			{
				return flagUpdateNonLocalizedTextNext;
			}
			set
			{
				flagUpdateNonLocalizedTextNext = value;
			}
		}

		public bool AlwaysUpdateNonLocalizedText
		{
			get
			{
				return flagUpdateNonLocalizedText;
			}
			set
			{
				flagUpdateNonLocalizedText = value;
			}
		}

		public string NonLocalizedText(DisplayableBuff buff)
		{
			if (flagUpdateNonLocalizedTextV2 || AlwaysUpdateNonLocalizedText || string.IsNullOrWhiteSpace(nonLocalizedText))
			{
				nonLocalizedText = GenerateNonLocalizedText(buff);
				flagUpdateNonLocalizedTextV2 = false;
			}
			return nonLocalizedText;
		}

		protected abstract string GenerateNonLocalizedText(DisplayableBuff buff);
	}
}
