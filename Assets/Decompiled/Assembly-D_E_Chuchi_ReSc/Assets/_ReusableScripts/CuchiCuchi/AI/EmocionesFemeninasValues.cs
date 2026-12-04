using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Serializable]
	public struct EmocionesFemeninasValues
	{
		[SerializeField]
		private bool m_loaded;

		public float arousal;

		public float consentToHero;

		public float desHielo;

		public EmocionesHumanasValuesOld humanasValues;

		public static EmocionesFemeninasValues emptyValid => new EmocionesFemeninasValues
		{
			m_loaded = true,
			humanasValues = EmocionesHumanasValuesOld.emptyValid
		};

		public bool loaded
		{
			get
			{
				if (m_loaded)
				{
					return humanasValues.loaded;
				}
				return false;
			}
		}

		internal EmocionesFemeninasValues(EmocionesFemeninasBase emos)
		{
			humanasValues = emos.ObtenerModsHumanosOld();
			arousal = emos.arousal.value.mod;
			consentToHero = emos.consentToHero.value.mod;
			desHielo = emos.desHielo.value.mod;
			m_loaded = true;
		}

		internal EmocionesFemeninasValues(EmocionesFemeninasBase emos, bool NoLimitado)
			: this(emos)
		{
			if (NoLimitado)
			{
				arousal = emos.arousal.valorNoLimitado / 100f;
				consentToHero = emos.consentToHero.valorNoLimitado / 100f;
				desHielo = emos.desHielo.valorNoLimitado / 100f;
			}
		}
	}
}
