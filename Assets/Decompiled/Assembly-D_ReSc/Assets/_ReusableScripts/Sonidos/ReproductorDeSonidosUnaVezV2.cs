using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Sonidos
{
	public abstract class ReproductorDeSonidosUnaVezV2<TISonidoUnaVez> : ReproductorDeSonidosV2 where TISonidoUnaVez : class, ISonidoUnaVez
	{
		[SerializeField]
		[ReadOnlyUI]
		protected TISonidoUnaVez m_lastUsed;

		public bool usarSlotsAleatoriamente;

		protected List<TISonidoUnaVez> m_slotsDisponibles;

		public event ReproductorActualizandoSlotsHandler actualizandoSlots;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			LoadSlots(ref m_slotsDisponibles);
		}

		public override void ActualizarSlots(bool force)
		{
			float volumenMod = 1f;
			float pitchMod = 1f;
			this.actualizandoSlots?.Invoke(ref volumenMod, ref pitchMod);
			for (int i = 0; i < m_slotsDisponibles.Count; i++)
			{
				TISonidoUnaVez val = m_slotsDisponibles[i];
				if (val != null && (!val.autoActualizandose || force))
				{
					m_slotsDisponibles[i]?.Actualizar(volumenMod, pitchMod);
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
					if (val != null && !val.sonando && val != m_lastUsed)
					{
						SonidoProductor key = m_pedidosEnFrame.Dequeue();
						ReproductorDeSonidos.PedidoDeReporduccion pedido = m_pedidosEnFrameDicc[key];
						SendPedido(ref pedido, val);
						m_pedidosEnFrameDicc[key] = pedido;
					}
				}
			}
		}

		private void SendPedido(ref ReproductorDeSonidos.PedidoDeReporduccion pedido, TISonidoUnaVez slot)
		{
			PrepararSonido(ref pedido, slot);
			slot.Play();
			UsadoSlot(slot);
		}

		protected virtual void UsadoSlot(TISonidoUnaVez sonido)
		{
			m_lastUsed = sonido;
		}
	}
}
