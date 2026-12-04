using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Buffers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.ReductoresEnMaxValue.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Emociones.Conversaciones.Abstracts
{
	public abstract class StartConversacionAtEmocionMaxValue<TEmocion> : StartConversacionPorEmocionBase, IBufferDeMaxValueListiner where TEmocion : Emocion
	{
		private BufferDeMaxEmocion<TEmocion> m_buffer;

		private ReductorDeEmocionValueEnMaxEmocionValue m_reductor;

		private ModificadorDeBool m_puedeReducirValor;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_buffer = this.GetComponentEnRoot<BufferDeMaxEmocion<TEmocion>>();
			if (m_buffer == null)
			{
				throw new ArgumentNullException("m_buffer", "m_buffer null reference.");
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
			int num;
			if (m_CharacterPuedeConversar?.puedeConversar ?? true)
			{
				num = ((!base.conversando) ? 1 : 0);
				if (num != 0)
				{
					StartConversacion();
					Clear();
					return (byte)num != 0;
				}
			}
			else
			{
				num = 0;
			}
			m_puedeReducirValor.valor.valor = false;
			return (byte)num != 0;
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Emular Emocion Al Max",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			((IBufferDeMaxValueListiner)this).OnMaxValue();
		}

		string IBufferDeMaxValueListiner.name => base.name;
	}
}
