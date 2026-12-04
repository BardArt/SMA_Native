using System;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Checkers
{
	public class UserInteraccionPuedeEjecutarse : CustomUpdatedMonobehaviourBase
	{
		public bool puedeEjecutarse = true;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Interaccion componentInParent = GetComponentInParent<Interaccion>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("inter", "inter null reference.");
			}
			componentInParent.onPuedeEjecutarse += Inter_onPuedeEjecutarse;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			Interaccion componentInParent = GetComponentInParent<Interaccion>();
			if (!(componentInParent == null))
			{
				componentInParent.onPuedeEjecutarse -= Inter_onPuedeEjecutarse;
			}
		}

		private void Inter_onPuedeEjecutarse(Interaccion.AbortingArgs args, object sender)
		{
			if (!puedeEjecutarse)
			{
				args.Abort();
			}
		}
	}
}
