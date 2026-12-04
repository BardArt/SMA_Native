using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Sonidos
{
	public abstract class ReproductorDeSonidosUnaVez<TISonidoUnaVez> : ReproductorDeSonidos where TISonidoUnaVez : class, ISonidoUnaVez
	{
		public bool usarSlotsAleatoriamente;

		protected List<TISonidoUnaVez> m_slotsDisponibles;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			LoadSlots(ref m_slotsDisponibles);
		}

		public override void ActualizarSlots(bool force)
		{
			for (int i = 0; i < m_slotsDisponibles.Count; i++)
			{
				TISonidoUnaVez val = m_slotsDisponibles[i];
				if (val != null && (!val.autoActualizandose || force))
				{
					m_slotsDisponibles[i]?.Actualizar();
				}
			}
		}

		[Obsolete("RegistrarPedido", true)]
		protected void RegistrarColision(SonidoProductor other, Vector3 point, float velocidad, SonidoMods mods, object extraData)
		{
			RegistrarPedido(other, point, velocidad, mods, extraData);
		}

		protected sealed override void OnResolverPedidos()
		{
			if (m_pedidosEnFrame.Count <= 0)
			{
				return;
			}
			if (usarSlotsAleatoriamente)
			{
				m_slotsDisponibles.Shuffle();
			}
			for (int i = 0; i < m_slotsDisponibles.Count; i++)
			{
				if (m_pedidosEnFrame.Count != 0)
				{
					TISonidoUnaVez val = m_slotsDisponibles[i];
					if (val != null && !val.sonando)
					{
						SonidoProductor key = m_pedidosEnFrame.Dequeue();
						PedidoDeReporduccion pedido = m_pedidosEnFrameDicc[key];
						SendPedido(ref pedido, val);
						m_pedidosEnFrameDicc[key] = pedido;
					}
				}
			}
		}

		private void SendPedido(ref PedidoDeReporduccion pedido, TISonidoUnaVez slot)
		{
			PrepararSonido(ref pedido, slot);
			slot.Play();
			UsadoSlot(slot);
		}

		protected virtual void UsadoSlot(TISonidoUnaVez sonido)
		{
		}
	}
}
