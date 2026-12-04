using System;
using Assets._ReusableScripts.Sonidos.Modificadores;
using UnityEngine;

namespace Assets._ReusableScripts.Sonidos.Blends.Modificadores
{
	public class ModificadorDeBlendWeightPorProximidadLocal : ModificadorDePreparacionDeSlotExtraDataDeSonido
	{
		[Serializable]
		public class Config
		{
			public float distanceToMinWeight;

			public float distanceToMaxWeight = 1f;

			public float minWeight;

			public float maxWeight = 1f;

			public float outPower = 1f;

			public float inPower = 1f;
		}

		[SerializeField]
		protected Transform m_target;

		[SerializeField]
		private float m_lastMod;

		public Config config = new Config();

		protected override void OnPreparandoSlotDeSonidoExtraData(ref ReproductorDeSonidos.PedidoDeReporduccion pedido, ISonido slot, ref object extraData, object sender)
		{
			if (extraData is SonidoBlendingExtraData sonidoBlendingExtraData && !(m_target == null))
			{
				float magnitude = m_target.InverseTransformPoint(pedido.point).magnitude;
				m_lastMod = 1f - ModificadorDeRegistroDeSonido.Lerp(config.distanceToMinWeight, config.distanceToMaxWeight, config.minWeight, config.maxWeight, config.outPower, config.inPower, magnitude);
				if (!sonidoBlendingExtraData.wasSet)
				{
					sonidoBlendingExtraData.SetValue(m_lastMod);
				}
				else
				{
					sonidoBlendingExtraData.SetValue(sonidoBlendingExtraData.blendWeight.Value * m_lastMod);
				}
			}
		}
	}
}
