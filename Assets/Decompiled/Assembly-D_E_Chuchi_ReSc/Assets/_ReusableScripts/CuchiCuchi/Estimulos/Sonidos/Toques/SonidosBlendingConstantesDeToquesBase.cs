using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Sonidos;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques
{
	public abstract class SonidosBlendingConstantesDeToquesBase<TSonidoConstanteConFlag> : SonidosConstantesDeToquesBase<TSonidoConstanteConFlag>, IReproductorDeBlendingSonidoDeToques, IReproductorDeSonidoDeToques, IReproductorDeSonidos, IReproductorDeBlendingSonidos where TSonidoConstanteConFlag : class, ISonidoConstanteBlendingConFlag
	{
		private SimplePoolDeClearables<SonidoBlendingExtraData> m_extraDataPool = new SimplePoolDeClearables<SonidoBlendingExtraData>();

		public event ModificarExtraDataDeBlendingSonidos registrandoToqueExtraData;

		protected override object ObtenerExtraData(ICharacterUnico by, EstimuloTactil estimulo, SonidoProductor productor)
		{
			if (base.ObtenerExtraData(by, estimulo, productor) != null)
			{
				throw new NotSupportedException();
			}
			SonidoBlendingExtraData item = m_extraDataPool.GetItem();
			this.registrandoToqueExtraData?.Invoke(estimulo, productor, item, this);
			return item;
		}

		protected override void LimpiandoPedidos()
		{
			base.LimpiandoPedidos();
			foreach (KeyValuePair<SonidoProductor, object> item in m_extradataDeProductorEnFrameDicc)
			{
				m_extraDataPool.ReturnItem(item.Value as SonidoBlendingExtraData);
			}
		}

		protected override void LoadExtraDataASlot(ref PedidoDeReporduccion pedido, ISonido slot, ref object extraData)
		{
			base.LoadExtraDataASlot(ref pedido, slot, ref extraData);
			if (extraData is SonidoBlendingExtraData sonidoBlendingExtraData && slot is TSonidoConstanteConFlag val && sonidoBlendingExtraData.wasSet)
			{
				val.blendWeight = sonidoBlendingExtraData.blendWeight.Value;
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
