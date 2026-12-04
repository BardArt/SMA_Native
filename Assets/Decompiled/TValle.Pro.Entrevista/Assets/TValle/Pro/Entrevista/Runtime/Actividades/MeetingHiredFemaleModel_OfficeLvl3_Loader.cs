using Assets.Productos.Juegos.Reception.Scripts;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public class MeetingHiredFemaleModel_OfficeLvl3_Loader : TValleActividadEnOfficeLoader<EntrevistaScoreFemaleFromPool>
	{
		protected override int officeLvl => 3;

		protected override EscenaDeRecepcionJuego mainSceneDeRecepcionJuego => EscenaDeRecepcionJuego.office3MeetingHeroina;

		protected override float phoneAndCameraScreenEmissionModifier => 1f;

		protected override bool tryToKeepScenesAlive => false;
	}
}
