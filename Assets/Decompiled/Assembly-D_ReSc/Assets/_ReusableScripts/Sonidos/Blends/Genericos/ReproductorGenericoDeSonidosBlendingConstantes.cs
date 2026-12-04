using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Sonidos.Blends.Genericos
{
	public class ReproductorGenericoDeSonidosBlendingConstantes : ReproductorDeSonidosConstantes<ISonidoConstanteBlendingConFlag>
	{
		public float blendingWeightAdd;

		public float blendingWeightModificador = 1f;

		private SimplePoolDeClearables<SonidoBlendingExtraData> m_extraDataPool = new SimplePoolDeClearables<SonidoBlendingExtraData>();

		public void Registrar(SonidoProductor other, Vector3 point, float velocidad, SonidoMods mods, float blendingWeight)
		{
			SonidoBlendingExtraData item = m_extraDataPool.GetItem();
			RegistrarPedido(other, point, velocidad, mods, item);
			if (!item.wasSet)
			{
				item.SetValue((blendingWeight + blendingWeightAdd) * blendingWeightModificador);
			}
			else
			{
				item.SetValue(item.blendWeight.Value * ((blendingWeight + blendingWeightAdd) * blendingWeightModificador));
			}
		}

		public void PostRegistro()
		{
			AfterRegistro();
		}

		protected override void LoadExtraDataASlot(ref PedidoDeReporduccion pedido, ISonido slot, ref object extraData)
		{
			base.LoadExtraDataASlot(ref pedido, slot, ref extraData);
			if (extraData is SonidoBlendingExtraData sonidoBlendingExtraData && slot is ISonidoConstanteBlendingConFlag sonidoConstanteBlendingConFlag && sonidoBlendingExtraData.wasSet)
			{
				sonidoConstanteBlendingConFlag.blendWeight = sonidoBlendingExtraData.blendWeight.Value;
			}
		}

		protected override void LimpiandoPedidos()
		{
			base.LimpiandoPedidos();
			foreach (KeyValuePair<SonidoProductor, object> item in m_extradataDeProductorEnFrameDicc)
			{
				m_extraDataPool.ReturnItem(item.Value as SonidoBlendingExtraData);
			}
		}

		protected override object ResolverConflictoDeExtraData(object old, object @new)
		{
			SonidoBlendingExtraData sonidoBlendingExtraData = old as SonidoBlendingExtraData;
			SonidoBlendingExtraData sonidoBlendingExtraData2 = @new as SonidoBlendingExtraData;
			if (sonidoBlendingExtraData != null && sonidoBlendingExtraData2 != null)
			{
				SonidoBlendingExtraData item = m_extraDataPool.GetItem();
				if (sonidoBlendingExtraData.wasSet && sonidoBlendingExtraData2.wasSet)
				{
					item.SetValue(sonidoBlendingExtraData.blendWeight.Value * sonidoBlendingExtraData2.blendWeight.Value);
				}
				else if (sonidoBlendingExtraData.wasSet)
				{
					item.SetValue(sonidoBlendingExtraData.blendWeight.Value);
				}
				else if (sonidoBlendingExtraData2.wasSet)
				{
					item.SetValue(sonidoBlendingExtraData2.blendWeight.Value);
				}
				m_extraDataPool.ReturnItem(sonidoBlendingExtraData);
				m_extraDataPool.ReturnItem(sonidoBlendingExtraData2);
				return item;
			}
			if (sonidoBlendingExtraData != null)
			{
				SonidoBlendingExtraData item2 = m_extraDataPool.GetItem();
				if (sonidoBlendingExtraData.wasSet)
				{
					item2.SetValue(sonidoBlendingExtraData.blendWeight.Value);
				}
				m_extraDataPool.ReturnItem(sonidoBlendingExtraData);
				return item2;
			}
			if (sonidoBlendingExtraData2 != null)
			{
				SonidoBlendingExtraData item3 = m_extraDataPool.GetItem();
				if (sonidoBlendingExtraData2.wasSet)
				{
					item3.SetValue(sonidoBlendingExtraData2.blendWeight.Value);
				}
				m_extraDataPool.ReturnItem(sonidoBlendingExtraData2);
				return item3;
			}
			return null;
		}
	}
}
