using System;
using System.Linq;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.Succion.Sonidos
{
	public sealed class ReproductorDeSonidosDeLiberacionDePresion : ReproductorDeSonidosUnaVezV2<SonidoUnaVez>
	{
		public sealed override int updateEvent1Index => 72;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_slots = GetComponentsInChildren<SonidoUnaVez>().Cast<UnityEngine.Object>().ToList();
		}

		public void RegistrarPedido(SonidoProductor productor, Vector3 worldPosition, float presionLiberada)
		{
			RegistrarPedido(productor, worldPosition, presionLiberada, SonidoMods.@default, null);
		}

		public override void OnUpdateEvent1()
		{
			AfterRegistro();
			ActualizarSlots(force: false);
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
