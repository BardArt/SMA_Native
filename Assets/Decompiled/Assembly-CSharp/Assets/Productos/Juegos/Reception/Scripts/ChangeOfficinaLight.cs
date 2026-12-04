using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts
{
	public class ChangeOfficinaLight : MonoBehaviour
	{
		public bool turnOn;

		private void Start()
		{
			if (Singleton<SceneEntrevistaObjetos>.IsInScene)
			{
				Singleton<SceneEntrevistaObjetos>.instance.luzDeOfficina.isTurnOn = turnOn;
			}
		}
	}
}
