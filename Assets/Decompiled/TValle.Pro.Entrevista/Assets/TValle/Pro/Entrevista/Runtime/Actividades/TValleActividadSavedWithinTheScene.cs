namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public abstract class TValleActividadSavedWithinTheScene : TValleActividad
	{
		private static TValleActividadSavedWithinTheScene m_lastAwaken;

		public static TValleActividadSavedWithinTheScene lastAwaken => m_lastAwaken;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_lastAwaken = this;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_lastAwaken == this)
			{
				m_lastAwaken = null;
			}
		}
	}
}
