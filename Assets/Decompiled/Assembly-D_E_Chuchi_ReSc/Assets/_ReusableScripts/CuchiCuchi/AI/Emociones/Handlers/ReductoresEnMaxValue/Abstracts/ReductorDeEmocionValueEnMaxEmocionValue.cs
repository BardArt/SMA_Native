using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Buffers;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.ReductoresEnMaxValue.Abstracts
{
	[RequireComponent(typeof(CongeladorDeEmocionEnMaxValue))]
	public class ReductorDeEmocionValueEnMaxEmocionValue : CustomMonobehaviour, IBufferDeMaxValueListiner
	{
		public float congelarPorTiempo = 5f;

		public float reducirHasta = 50f;

		[SerializeField]
		private ModificableDeBool m_puedeReducirValue = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[SerializeField]
		private ModificableDeFloat m_congelarPorTiempoModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_reducirHastaModificable = new ModificableDeFloat(1f);

		private Emocion m_emocion;

		private CongeladorDeEmocionEnMaxValue m_congelador;

		private BufferDeMaxEmocion m_buffer;

		private CoolDown m_descongelar = new CoolDown();

		public ModificableDeBool puedeReducirValue => m_puedeReducirValue;

		public ModificableDeFloat congelarPorTiempoModificable => m_congelarPorTiempoModificable;

		public ModificableDeFloat reducirHastaModificable => m_reducirHastaModificable;

		public event Action<object> chekeandoSiPuedeReducir;

		public event Action<object> congelandoEmocion;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_emocion = GetComponentInParent<Emocion>();
			if (m_emocion == null)
			{
				throw new ArgumentNullException("m_emocion", "m_emocion null reference.");
			}
			m_congelador = GetComponent<CongeladorDeEmocionEnMaxValue>();
			m_buffer = GetComponentInParent<BufferDeMaxEmocion>();
			if (m_buffer == null)
			{
				throw new ArgumentNullException("m_buffer", "m_buffer null reference.");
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
		}

		void IBufferDeMaxValueListiner.OnEnqueue()
		{
			if (m_descongelar.isOn)
			{
				Debug.LogError("ReductorDeEmocionValueEnMaxEmocionValue no es compatible con doble Enqueue", this);
			}
			this.congelandoEmocion?.Invoke(this);
			m_congelador.Freeze();
			m_descongelar.ApplyNext(m_congelarPorTiempoModificable.ModificarValor(congelarPorTiempo.Random(0.1f)));
		}

		bool IBufferDeMaxValueListiner.OnMaxValue()
		{
			this.chekeandoSiPuedeReducir?.Invoke(this);
			bool flag = !m_descongelar.isOn && base.enabled;
			if (flag)
			{
				flag = m_puedeReducirValue.And(flag);
			}
			if (!flag)
			{
				return false;
			}
			m_congelador.UnFreeze();
			float valor = reducirHasta;
			valor = m_reducirHastaModificable.ModificarValor(valor);
			valor = Mathf.Clamp(valor, 0f, 99f);
			if (m_emocion.value.total >= valor)
			{
				m_emocion.SetValueNextUpdate(valor);
			}
			m_emocion.flagToOnMaxValue = true;
			return true;
		}

		string IBufferDeMaxValueListiner.name => base.name;
	}
}
