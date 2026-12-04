namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public abstract class TValleActividadSavedWihtinTheSceneLoader<T_Actividad> : TValleActividadLoader where T_Actividad : TValleActividadSavedWithinTheScene
	{
		protected override Actividad GetActividadInstance()
		{
			return TValleActividadSavedWithinTheScene.lastAwaken;
		}
	}
}
