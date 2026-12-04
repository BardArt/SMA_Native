using System;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.ReductoresEnMaxValue
{
	public class CongeladorDeEmocionEnMaxValue : CustomUpdatedMonobehaviourBase
	{
		public bool congelando;

		private Emocion m_emocion;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_emocion = GetComponentInParent<Emocion>();
			if (m_emocion == null)
			{
				throw new ArgumentNullException("m_emocion", "m_emocion null reference.");
			}
			base.enabled = false;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
		}

		public void Freeze()
		{
			congelando = true;
			m_emocion.activado = false;
			base.enabled = true;
		}

		public void UnFreeze()
		{
			congelando = false;
			m_emocion.activado = true;
			base.enabled = false;
		}

		public override void OnUpdateEvent1()
		{
			if (congelando)
			{
				m_emocion.activado = false;
			}
		}
	}
}
