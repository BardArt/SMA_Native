using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Buffers
{
	public abstract class BufferDeMaxEmocion<TEmocion> : BufferDeMaxEmocion where TEmocion : Emocion
	{
		private Emocion m_emocion;

		public Emocion emocion => m_emocion;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_emocion = GetComponent<TEmocion>();
			if (m_emocion == null)
			{
				throw new ArgumentNullException("m_emocion", "m_emocion null reference.");
			}
		}
	}
	[RequireComponent(typeof(Emocion))]
	public abstract class BufferDeMaxEmocion : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		private GlobalUpdater.UpdateType m_updateEvent = GlobalUpdater.UpdateType.onAI4;

		private Emocion m_baseEmocion;

		[SerializeField]
		private BufferDeMaxValue m_BufferDeMaxValue = new BufferDeMaxValue();

		public override GlobalUpdater.UpdateType? updateEvent1 => m_updateEvent;

		public Emocion baseEmocion => m_baseEmocion;

		public void Add(IBufferDeMaxValueListiner listiner)
		{
			m_BufferDeMaxValue.Add(listiner);
		}

		public void Remove(IBufferDeMaxValueListiner listiner)
		{
			m_BufferDeMaxValue.Remove(listiner);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_baseEmocion = GetComponent<Emocion>();
			if (m_baseEmocion == null)
			{
				throw new ArgumentNullException("m_emocion", "m_emocion null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_baseEmocion.onMaxValue += M_emocion_onMaxValue;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_baseEmocion != null)
			{
				m_baseEmocion.onMaxValue -= M_emocion_onMaxValue;
			}
		}

		private void M_emocion_onMaxValue(Emocion obj)
		{
			m_BufferDeMaxValue.OnMaxValue();
		}

		public override void OnUpdateEvent1()
		{
			m_BufferDeMaxValue.DoUpdate();
		}
	}
}
