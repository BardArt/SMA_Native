using Assets.Productos.Juegos.Reception.Scripts;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public class MeetingHiredFemaleModel_OfficeLvl0_Loader : TValleActividadEnOfficeLoader<EntrevistaScoreFemaleFromPool>
	{
		protected override int officeLvl => 0;

		protected override EscenaDeRecepcionJuego mainSceneDeRecepcionJuego => EscenaDeRecepcionJuego.office0MeetingHeroina;

		protected override float phoneAndCameraScreenEmissionModifier => 50f;

		protected override bool tryToKeepScenesAlive => false;
	}
}
