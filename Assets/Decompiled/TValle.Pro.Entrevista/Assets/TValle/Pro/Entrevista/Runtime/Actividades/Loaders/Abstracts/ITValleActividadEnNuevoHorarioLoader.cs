namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders.Abstracts
{
	public interface ITValleActividadEnNuevoHorarioLoader : IActividadLoader
	{
		bool flagDontChangeTime { set; }
	}
}
