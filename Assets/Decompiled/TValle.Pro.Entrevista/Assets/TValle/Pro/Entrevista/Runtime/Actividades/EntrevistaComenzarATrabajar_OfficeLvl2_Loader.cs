using Assets.Productos.Juegos.Reception.Scripts;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders.Abstracts;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public sealed class EntrevistaComenzarATrabajar_OfficeLvl2_Loader : TValleActividadEnNuevoHorarioLoader<EntrevistaComenzarATrabajar>
	{
		protected override int officeLvl => 2;

		protected override EscenaDeRecepcionJuego mainSceneDeRecepcionJuego => EscenaDeRecepcionJuego.office2InterviewVacia;

		protected override float phoneAndCameraScreenEmissionModifier => 120f;

		protected override bool tryToKeepScenesAlive => false;
	}
}
