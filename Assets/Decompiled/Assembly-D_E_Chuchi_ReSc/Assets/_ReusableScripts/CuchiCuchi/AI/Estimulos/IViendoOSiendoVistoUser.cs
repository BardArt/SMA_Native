using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	public interface IViendoOSiendoVistoUser
	{
		Transform camara { get; }

		Transform cabeza { get; }

		Transform ojoIzqierdo { get; }

		Transform ojoDerecho { get; }

		Vector3 ojoIzqierdoDireccion { get; }

		Vector3 ojoIzqierdoPosicion { get; }

		Vector3 ojoDerechoDireccion { get; }

		Vector3 ojoDerechoPosicion { get; }

		float maxDistance { get; }

		float maxDistanceIgnorandoAngulo { get; }

		float maxAngleDeVision { get; }

		float scala { get; }
	}
}
