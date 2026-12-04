using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Serializable]
	public struct EmocionesHumanasValues
	{
		[SerializeField]
		private bool m_loaded;

		public float alegria;

		public float fear;

		public float placer;

		public float dolor;

		public float decepcion;

		public float boredom;

		public float rage;

		public float alivio;

		[Header("fem")]
		public float arousal;

		public float consentToHero;

		public float desHielo;

		[Header("male")]
		public float asco;

		public static EmocionesHumanasValues emptyValid => new EmocionesHumanasValues
		{
			m_loaded = true
		};

		public bool loaded => m_loaded;

		internal EmocionesHumanasValues(EmocionesHumanasBase emos)
		{
			m_loaded = true;
			alegria = (emos.alegria?.value.mod).GetValueOrDefault();
			fear = (emos.fear?.value.mod).GetValueOrDefault();
			placer = (emos.placer?.value.mod).GetValueOrDefault();
			dolor = (emos.dolor?.value.mod).GetValueOrDefault();
			decepcion = (emos.decepcion?.value.mod).GetValueOrDefault();
			boredom = (emos.boredom?.value.mod).GetValueOrDefault();
			rage = (emos.rage?.value.mod).GetValueOrDefault();
			alivio = (emos.alivio?.value.mod).GetValueOrDefault();
			if (emos is IEmocionesMasculinas)
			{
				IEmocionesMasculinas emocionesMasculinas = (IEmocionesMasculinas)emos;
				asco = (emocionesMasculinas.asco?.value.mod).GetValueOrDefault();
			}
			else
			{
				asco = 0f;
			}
			if (emos is EmocionesFemeninasBase)
			{
				EmocionesFemeninasBase emocionesFemeninasBase = (EmocionesFemeninasBase)emos;
				arousal = (emocionesFemeninasBase.arousal?.value.mod).GetValueOrDefault();
				consentToHero = (emocionesFemeninasBase.consentToHero?.value.mod).GetValueOrDefault();
				desHielo = (emocionesFemeninasBase.desHielo?.value.mod).GetValueOrDefault();
			}
			else
			{
				arousal = 0f;
				consentToHero = 0f;
				desHielo = 0f;
			}
		}

		internal EmocionesHumanasValues(EmocionesHumanasBase emos, bool NoLimitado)
			: this(emos)
		{
			if (NoLimitado)
			{
				alegria = (emos.alegria?.valorNoLimitado).GetValueOrDefault() / 100f;
				fear = (emos.fear?.valorNoLimitado).GetValueOrDefault() / 100f;
				placer = (emos.placer?.valorNoLimitado).GetValueOrDefault() / 100f;
				dolor = (emos.dolor?.valorNoLimitado).GetValueOrDefault() / 100f;
				decepcion = (emos.decepcion?.valorNoLimitado).GetValueOrDefault() / 100f;
				boredom = (emos.boredom?.valorNoLimitado).GetValueOrDefault() / 100f;
				rage = (emos.rage?.valorNoLimitado).GetValueOrDefault() / 100f;
				alivio = (emos.alivio?.valorNoLimitado).GetValueOrDefault() / 100f;
				if (emos is IEmocionesMasculinas)
				{
					IEmocionesMasculinas emocionesMasculinas = (IEmocionesMasculinas)emos;
					asco = (emocionesMasculinas.asco?.valorNoLimitado).GetValueOrDefault() / 100f;
				}
				else
				{
					asco = 0f;
				}
				if (emos is EmocionesFemeninasBase)
				{
					EmocionesFemeninasBase emocionesFemeninasBase = (EmocionesFemeninasBase)emos;
					arousal = (emocionesFemeninasBase.arousal?.valorNoLimitado).GetValueOrDefault() / 100f;
					consentToHero = (emocionesFemeninasBase.consentToHero?.valorNoLimitado).GetValueOrDefault() / 100f;
					desHielo = (emocionesFemeninasBase.desHielo?.valorNoLimitado).GetValueOrDefault() / 100f;
				}
				else
				{
					arousal = 0f;
					consentToHero = 0f;
					desHielo = 0f;
				}
			}
		}
	}
}
