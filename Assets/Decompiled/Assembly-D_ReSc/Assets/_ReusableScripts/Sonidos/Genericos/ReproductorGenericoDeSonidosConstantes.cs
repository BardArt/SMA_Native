using System;
using UnityEngine;

namespace Assets._ReusableScripts.Sonidos.Genericos
{
	public sealed class ReproductorGenericoDeSonidosConstantes : ReproductorDeSonidosConstantes<ISonidoConstanteConFlag>
	{
		public void Registrar(SonidoProductor other, Vector3 point, float velocidad, SonidoMods mods, object extraData)
		{
			RegistrarPedido(other, point, velocidad, mods, extraData);
		}

		public void PostRegistro()
		{
			AfterRegistro();
		}

		protected override object ResolverConflictoDeExtraData(object old, object @new)
		{
			if (old != null || @new != null)
			{
				throw new NotImplementedException();
			}
			return null;
		}
	}
}
