using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface IZonaErogenaInformer
	{
		float frameMovement { get; }

		Vector3 worldPosition { get; }

		Vector3 worldNormal { get; }

		ZonaErogenaSensibilidad sensibilidad { get; }

		ZonaErogenaPrivacidad privacidad { get; }

		ZonaErogenaMaxPlacer maxPlacer { get; }

		ZonaErogenaUbicacion ubicacion { get; }
	}
}
