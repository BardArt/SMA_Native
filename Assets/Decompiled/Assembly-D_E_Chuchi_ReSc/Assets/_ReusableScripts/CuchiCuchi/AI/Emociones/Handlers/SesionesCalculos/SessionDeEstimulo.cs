using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos
{
	public abstract class SessionDeEstimulo : CustomUpdatedMonobehaviourBase, IActivable
	{
		[Serializable]
		public class Config
		{
			public float maximoTiempoDeDuracion = float.MaxValue;

			public float tiempoNecesarioParaComenzarSession = 0.75f;

			public float maximoTiempoDeInactividadParaTerminarSesion = 2.5f;

			public float tickCoolDown = 0.1f;
		}

		[SerializeField]
		[ReadOnlyUI]
		private Emocion m_emo;

		[SerializeField]
		private Config m_baseConfig = new Config();

		[SerializeField]
		[Range(0f, 1000f)]
		protected double m_prioridad = 1.0;

		private EmocionesFemeninas m_emos;

		public virtual Emocion emocion => m_emo;

		public Config baseConfig => m_baseConfig;

		bool IActivable.activado
		{
			get
			{
				return base.isActiveAndEnabled;
			}
			set
			{
				base.enabled = value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_emo = GetComponentInParent<Emocion>();
			if (m_emo == null)
			{
				throw new ArgumentNullException("m_emo", "m_emo null reference.");
			}
			m_emos = m_emo.GetComponentInParent<EmocionesFemeninas>();
			if (m_emos == null)
			{
				throw new ArgumentNullException("m_emos", "m_emos null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			SubscribeToUpdateEmociones();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			UnsubscribeToUpdateEmociones();
		}

		protected virtual void SubscribeToUpdateEmociones()
		{
			m_emos.updateEmociones1 += UpdateEmociones;
		}

		protected virtual void UnsubscribeToUpdateEmociones()
		{
			if (m_emos != null)
			{
				m_emos.updateEmociones1 -= UpdateEmociones;
			}
		}

		protected void UpdateEmociones(EmocionesFemeninas obj)
		{
			OnEmocionesUpdating();
		}

		protected abstract void OnEmocionesUpdating();
	}
}
