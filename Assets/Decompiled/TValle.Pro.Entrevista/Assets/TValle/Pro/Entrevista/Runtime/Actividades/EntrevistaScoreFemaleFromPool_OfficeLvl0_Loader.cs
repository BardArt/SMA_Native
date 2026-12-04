using Assets.Productos.Juegos.Reception.Scripts;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public sealed class EntrevistaScoreFemaleFromPool_OfficeLvl0_Loader : TValleActividadEnOfficeLoader<EntrevistaScoreFemaleFromPool>
	{
		protected override int officeLvl => 0;

		protected override EscenaDeRecepcionJuego mainSceneDeRecepcionJuego => EscenaDeRecepcionJuego.office0InterviewHeroina;

		protected override float phoneAndCameraScreenEmissionModifier => 50f;

		protected override bool tryToKeepScenesAlive => false;
	}
}
