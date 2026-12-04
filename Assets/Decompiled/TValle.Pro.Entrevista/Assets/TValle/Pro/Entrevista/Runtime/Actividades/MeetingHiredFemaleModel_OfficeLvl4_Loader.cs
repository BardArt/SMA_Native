using Assets.Productos.Juegos.Reception.Scripts;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public class MeetingHiredFemaleModel_OfficeLvl4_Loader : TValleActividadEnOfficeLoader<EntrevistaScoreFemaleFromPool>
	{
		protected override int officeLvl => 4;

		protected override EscenaDeRecepcionJuego mainSceneDeRecepcionJuego => EscenaDeRecepcionJuego.office4MeetingHeroina;

		protected override float phoneAndCameraScreenEmissionModifier => 750f;

		protected override bool tryToKeepScenesAlive => false;
	}
}
