using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Scenas
{
	[RequireComponent(typeof(InteraccionesEnScena))]
	public sealed class InteraccionesEnScenaUpdater : CustomUpdatedMonobehaviourBase
	{
		private InteraccionesEnScena m_InteraccionesEnScena;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_InteraccionesEnScena = GetComponent<InteraccionesEnScena>();
		}

		public override void OnUpdateEvent1()
		{
			m_InteraccionesEnScena.UpdateBuffered();
		}
	}
}
