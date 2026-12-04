using Assets.Base.Behaviours.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts
{
	public class SceneEntrevistaObjetos : Singleton<SceneEntrevistaObjetos>
	{
		public Light mainSpotLight;

		public TurnOnOff luzDeOfficina;
	}
}
