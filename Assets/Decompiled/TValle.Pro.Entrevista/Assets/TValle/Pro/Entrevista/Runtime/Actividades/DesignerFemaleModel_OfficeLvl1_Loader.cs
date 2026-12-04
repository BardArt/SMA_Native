using Assets.Productos.Juegos.Reception.Scripts;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public class DesignerFemaleModel_OfficeLvl1_Loader : TValleActividadEnOfficeJustGeometryLoader<FemaleDesignerActivity>
	{
		private static readonly EscenaDeRecepcionJuego[] PostExtraScenes = new EscenaDeRecepcionJuego[1] { EscenaDeRecepcionJuego.designerGamePlayLogic };

		protected override int officeLvl => 1;

		protected override EscenaDeRecepcionJuego mainSceneDeRecepcionJuego => EscenaDeRecepcionJuego.entrevistaSingle;

		protected override float phoneAndCameraScreenEmissionModifier => 1f;

		protected override EscenaDeRecepcionJuego[] postExtraScenes => PostExtraScenes;

		protected override bool tryToKeepScenesAlive => false;
	}
}
