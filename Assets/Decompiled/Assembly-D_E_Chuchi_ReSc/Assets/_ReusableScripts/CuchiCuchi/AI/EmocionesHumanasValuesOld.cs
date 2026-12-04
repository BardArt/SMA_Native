using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Serializable]
	public struct EmocionesHumanasValuesOld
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

		public static EmocionesHumanasValuesOld emptyValid => new EmocionesHumanasValuesOld
		{
			m_loaded = true
		};

		public bool loaded => m_loaded;

		internal EmocionesHumanasValuesOld(EmocionesHumanasBase emos)
		{
			m_loaded = true;
			alegria = emos.alegria.value.mod;
			fear = emos.fear.value.mod;
			placer = emos.placer.value.mod;
			dolor = emos.dolor.value.mod;
			decepcion = emos.decepcion.value.mod;
			boredom = emos.boredom.value.mod;
			rage = emos.rage.value.mod;
			alivio = emos.alivio.value.mod;
		}

		internal EmocionesHumanasValuesOld(EmocionesHumanasBase emos, bool NoLimitado)
			: this(emos)
		{
			if (NoLimitado)
			{
				alegria = emos.alegria.valorNoLimitado / 100f;
				fear = emos.fear.valorNoLimitado / 100f;
				placer = emos.placer.valorNoLimitado / 100f;
				dolor = emos.dolor.valorNoLimitado / 100f;
				decepcion = emos.decepcion.valorNoLimitado / 100f;
				boredom = emos.boredom.valorNoLimitado / 100f;
				rage = emos.rage.valorNoLimitado / 100f;
				alivio = emos.alivio.valorNoLimitado / 100f;
			}
		}
	}
}
