using UnityEngine;

namespace Assets._ReusableScripts.Sonidos
{
	public interface IReproductorDeSonidos
	{
		void RegistrarPedido(SonidoProductor other, Vector3 point, float input, SonidoMods mods, object extraData, bool ignorarChecks = false);
	}
}
