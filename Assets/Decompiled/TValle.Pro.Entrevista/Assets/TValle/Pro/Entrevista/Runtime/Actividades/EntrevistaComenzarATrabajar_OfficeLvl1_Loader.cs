using Assets.Productos.Juegos.Reception.Scripts;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders.Abstracts;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public sealed class EntrevistaComenzarATrabajar_OfficeLvl1_Loader : TValleActividadEnNuevoHorarioLoader<EntrevistaComenzarATrabajar>
	{
		protected override int officeLvl => 1;

		protected override EscenaDeRecepcionJuego mainSceneDeRecepcionJuego => EscenaDeRecepcionJuego.office1InterviewVacia;

		protected override float phoneAndCameraScreenEmissionModifier => 1f;

		protected override bool tryToKeepScenesAlive => false;
	}
}
