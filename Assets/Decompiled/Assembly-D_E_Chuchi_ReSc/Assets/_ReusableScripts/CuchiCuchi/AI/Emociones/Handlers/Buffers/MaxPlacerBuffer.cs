using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.ReductoresEnMaxValue.Abstracts;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Buffers
{
	public class MaxPlacerBuffer : BufferDeMaxEmocion<PlacerBase>, IOrgasmoBuffer
	{
		private ReductorDeEmocionValueEnMaxEmocionValue m_ReductorDeEmocionValueEnMaxEmocionValue;

		public bool enOrgasmo => base.emocion.valueAtMax;

		public event Action<object> onOrgasmoTick
		{
			add
			{
				m_ReductorDeEmocionValueEnMaxEmocionValue.chekeandoSiPuedeReducir += value;
			}
			remove
			{
				m_ReductorDeEmocionValueEnMaxEmocionValue.chekeandoSiPuedeReducir -= value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ReductorDeEmocionValueEnMaxEmocionValue = GetComponentInChildren<ReductorDeEmocionValueEnMaxEmocionValue>();
			if (m_ReductorDeEmocionValueEnMaxEmocionValue == null)
			{
				throw new ArgumentNullException("m_ReductorDeEmocionValueEnMaxEmocionValue", "m_ReductorDeEmocionValueEnMaxEmocionValue null reference.");
			}
		}
	}
}
