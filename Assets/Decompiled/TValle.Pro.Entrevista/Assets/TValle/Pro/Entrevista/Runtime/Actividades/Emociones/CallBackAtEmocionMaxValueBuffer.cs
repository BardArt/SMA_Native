using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Buffers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.ReductoresEnMaxValue.Abstracts;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades.Emociones
{
	public abstract class CallBackAtEmocionMaxValueBuffer<TEmocion> : CustomMonobehaviour, IBufferDeMaxValueListiner where TEmocion : Emocion
	{
		private BufferDeMaxEmocion<TEmocion> m_buffer;

		private ReductorDeEmocionValueEnMaxEmocionValue m_reductor;

		private ModificadorDeBool m_puedeReducirValor;

		private Character m_character;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_buffer = this.GetComponentEnRoot<BufferDeMaxEmocion<TEmocion>>();
			if (m_buffer == null)
			{
				throw new ArgumentNullException("m_buffer", "m_buffer null reference. emo: " + typeof(TEmocion).Name + " char: " + m_character.name);
			}
			m_reductor = m_buffer.GetComponentInChildren<ReductorDeEmocionValueEnMaxEmocionValue>();
			if (m_reductor == null)
			{
				throw new ArgumentNullException("m_reductor", "m_reductor null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_buffer.Add(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_buffer != null)
			{
				m_buffer.Remove(this);
			}
			Clear();
		}

		private void Clear()
		{
			m_puedeReducirValor?.TryRemoverDeOwner();
			m_puedeReducirValor = null;
		}

		void IBufferDeMaxValueListiner.OnEnqueue()
		{
		}

		bool IBufferDeMaxValueListiner.OnMaxValue()
		{
			if (!base.isActiveAndEnabled)
			{
				Clear();
				return true;
			}
			if (m_puedeReducirValor == null)
			{
				m_puedeReducirValor = m_reductor.puedeReducirValue.ObtenerModificadorNotNull(this);
			}
			if (Singleton<ActividadesManager>.instance.OnEmotionMaxValueBuffer(m_character, m_buffer.emocion))
			{
				Clear();
				return true;
			}
			m_puedeReducirValor.valor.valor = false;
			return false;
		}

		string IBufferDeMaxValueListiner.name => base.name;
	}
}
