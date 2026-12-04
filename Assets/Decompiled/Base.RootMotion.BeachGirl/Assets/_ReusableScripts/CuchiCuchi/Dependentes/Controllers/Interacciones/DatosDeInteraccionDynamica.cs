using System;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public abstract class DatosDeInteraccionDynamica : CustomUpdatedMonobehaviourBase
	{
		public int interaccionID;

		public Interaccion interaccion;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (interaccion == null)
			{
				throw new ArgumentNullException("interaccion", "interaccion null reference.");
			}
			if (!interaccion.transform.IsChildOf(base.transform))
			{
				throw new InvalidOperationException();
			}
			interaccion.addedTo += OnAdded;
			interaccion.removedFrom += OnRemoved;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (interaccion != null)
			{
				interaccion.addedTo -= OnAdded;
				interaccion.removedFrom -= OnRemoved;
			}
		}

		protected abstract void OnAdded(Interaccion arg1, IInteraccionesDeCharacter arg2);

		protected abstract void OnRemoved(Interaccion arg1, IInteraccionesDeCharacter arg2);
	}
}
