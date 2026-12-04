using Assets.Productos.Juegos.Reception.Scripts;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public class MeetingHiredFemaleModel_OfficeLvl2_Loader : TValleActividadEnOfficeLoader<EntrevistaScoreFemaleFromPool>
	{
		protected override int officeLvl => 2;

		protected override EscenaDeRecepcionJuego mainSceneDeRecepcionJuego => EscenaDeRecepcionJuego.office2MeetingHeroina;

		protected override float phoneAndCameraScreenEmissionModifier => 120f;

		protected override bool tryToKeepScenesAlive => false;
	}
}
