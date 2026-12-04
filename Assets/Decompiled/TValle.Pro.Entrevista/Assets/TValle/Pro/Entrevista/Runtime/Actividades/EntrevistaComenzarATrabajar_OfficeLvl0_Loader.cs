using Assets.Productos.Juegos.Reception.Scripts;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders.Abstracts;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public sealed class EntrevistaComenzarATrabajar_OfficeLvl0_Loader : TValleActividadEnNuevoHorarioLoader<EntrevistaComenzarATrabajar>
	{
		protected override int officeLvl => 0;

		protected override EscenaDeRecepcionJuego mainSceneDeRecepcionJuego => EscenaDeRecepcionJuego.office0InterviewVacia;

		protected override float phoneAndCameraScreenEmissionModifier => 50f;

		protected override bool tryToKeepScenesAlive => false;
	}
}
