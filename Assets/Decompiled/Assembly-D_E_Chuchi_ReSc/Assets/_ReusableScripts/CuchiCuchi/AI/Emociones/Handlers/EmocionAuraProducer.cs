using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	[RequireComponent(typeof(EmocionesHumanasBase))]
	public class EmocionAuraProducer : CustomMonobehaviour
	{
		[Serializable]
		public class Aura
		{
			public ReaccionHumana reaccion;

			[SerializeField]
			private ModificableDeFloat m_sumadorDeValor = new ModificableDeFloat(0f);

			[SerializeField]
			private ModificableDeFloat m_multiplicadorDeValor = new ModificableDeFloat(1f);

			[SerializeField]
			private ModificableDeFloat m_sumadorDeAumento = new ModificableDeFloat(0f);

			[SerializeField]
			private ModificableDeFloat m_multiplicadorDeAumento = new ModificableDeFloat(1f);

			public ModificableDeFloat sumadorDeValor => m_sumadorDeValor;

			public ModificableDeFloat multiplicadorDeValor => m_multiplicadorDeValor;

			public ModificableDeFloat sumadorDeAumento => m_sumadorDeAumento;

			public ModificableDeFloat multiplicadorDeAumento => m_multiplicadorDeAumento;
		}

		private EmocionesHumanasBase m_emos;

		private Character m_Character;

		private DiccionaryEnum<ReaccionHumana, Aura> m_auras = new DiccionaryEnum<ReaccionHumana, Aura>((ReaccionHumana x) => (int)x);

		[SerializeField]
		private List<Aura> m_aurasDEBUG = new List<Aura>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_emos = GetComponent<EmocionesHumanasBase>();
			m_Character = this.GetComponentEnRoot<Character>();
		}

		public Aura GetAura(ReaccionHumana reacc)
		{
			if (!m_auras.TryGetValue(reacc, out var value))
			{
				return null;
			}
			return value;
		}

		public Aura GetAuraNotNull(ReaccionHumana reacc)
		{
			if (!m_auras.TryGetValue(reacc, out var value))
			{
				value = new Aura();
				value.reaccion = reacc;
				m_auras.Add(reacc, value);
			}
			return value;
		}
	}
}
