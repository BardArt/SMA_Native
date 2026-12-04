using System;
using Assets.TValle.BeachGirl.Runtime;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync
{
	[Serializable]
	public class ValorDePhoneme
	{
		[SerializeField]
		[ReadOnlyUI]
		private Phoneme m_phoneme;

		public float valor;

		public Phoneme phoneme => m_phoneme;

		public ValorDePhoneme(Phoneme neme)
		{
			m_phoneme = neme;
		}
	}
}
