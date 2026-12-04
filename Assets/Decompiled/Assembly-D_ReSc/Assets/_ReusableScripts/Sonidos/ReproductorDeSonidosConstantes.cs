using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Sonidos
{
	public abstract class ReproductorDeSonidosConstantes<TSonidoConstanteConFlag> : ReproductorDeSonidos where TSonidoConstanteConFlag : class, ISonidoConstanteConFlag
	{
		protected List<TSonidoConstanteConFlag> m_slotsDisponibles;

		private Dictionary<Component, TSonidoConstanteConFlag> m_lastUsing = new Dictionary<Component, TSonidoConstanteConFlag>();

		private static List<Component> m_temp1 = new List<Component>();

		private static List<TSonidoConstanteConFlag> m_temp2 = new List<TSonidoConstanteConFlag>();

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			LoadSlots(ref m_slotsDisponibles);
		}

		public override void ActualizarSlots(bool force)
		{
			for (int i = 0; i < m_slotsDisponibles.Count; i++)
			{
				TSonidoConstanteConFlag val = m_slotsDisponibles[i];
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
			try
			{
				int num = m_pedidosEnFrame.Count;
				while (num > 0)
				{
					try
					{
						SonidoProductor sonidoProductor = m_pedidosEnFrame.Dequeue();
						if (sonidoProductor != null && m_lastUsing.ContainsKey(sonidoProductor))
						{
							TSonidoConstanteConFlag val = m_lastUsing[sonidoProductor];
							if (val == null)
							{
								m_pedidosEnFrame.Enqueue(sonidoProductor);
								continue;
							}
							m_temp1.Add(sonidoProductor);
							m_temp2.Add(val);
							PedidoDeReporduccion pedido = m_pedidosEnFrameDicc[sonidoProductor];
							SendPedido(ref pedido, val);
							m_pedidosEnFrameDicc[sonidoProductor] = pedido;
						}
						else
						{
							m_pedidosEnFrame.Enqueue(sonidoProductor);
						}
					}
					finally
					{
						num--;
					}
				}
				m_lastUsing.Clear();
				if (m_pedidosEnFrame.Count <= 0)
				{
					return;
				}
				for (int i = 0; i < m_slotsDisponibles.Count; i++)
				{
					if (m_pedidosEnFrame.Count != 0)
					{
						TSonidoConstanteConFlag val2 = m_slotsDisponibles[i];
						if (val2 != null && !val2.continuarFlag)
						{
							SonidoProductor sonidoProductor2 = m_pedidosEnFrame.Dequeue();
							m_temp1.Add(sonidoProductor2);
							m_temp2.Add(val2);
							PedidoDeReporduccion pedido2 = m_pedidosEnFrameDicc[sonidoProductor2];
							SendPedido(ref pedido2, val2);
							m_pedidosEnFrameDicc[sonidoProductor2] = pedido2;
						}
					}
				}
			}
			finally
			{
				for (int j = 0; j < m_temp1.Count; j++)
				{
					m_lastUsing.Add(m_temp1[j], m_temp2[j]);
				}
				m_temp1.Clear();
				m_temp2.Clear();
			}
		}

		private void SendPedido(ref PedidoDeReporduccion pedido, TSonidoConstanteConFlag slot)
		{
			slot.continuarFlag = true;
			PrepararSonido(ref pedido, slot);
		}
	}
}
