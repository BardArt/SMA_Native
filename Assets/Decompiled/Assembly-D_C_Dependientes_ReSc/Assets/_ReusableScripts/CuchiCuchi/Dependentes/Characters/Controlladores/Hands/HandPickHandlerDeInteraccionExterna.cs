using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands
{
	public abstract class HandPickHandlerDeInteraccionExterna : HandPickHandlerBase
	{
		protected Interaccion m_interaccion;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_interaccion = GetComponentInParent<Interaccion>();
			m_interaccion.addedTo += M_interaccion_addedTo;
			m_interaccion.removingFrom += M_interaccion_removingFrom;
			m_interaccion.removedFrom += M_interaccion_removedFrom;
		}

		private void M_interaccion_addedTo(Interaccion arg1, IInteraccionesDeCharacter arg2)
		{
			OnAddedToUser(arg2);
		}

		private void M_interaccion_removingFrom(Interaccion arg1, IInteraccionesDeCharacter arg2)
		{
			OnRemovingFromUser(arg2);
			if (m_interaccion.ejecutandose)
			{
				m_interaccion.Detener();
			}
		}

		private void M_interaccion_removedFrom(Interaccion arg1, IInteraccionesDeCharacter arg2)
		{
			OnRemovedFromUser(arg2);
		}

		protected abstract void OnAddedToUser(IInteraccionesDeCharacter character);

		protected abstract void OnRemovingFromUser(IInteraccionesDeCharacter character);

		protected abstract void OnRemovedFromUser(IInteraccionesDeCharacter character);
	}
}
