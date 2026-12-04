using System;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Sonidos;
using Assets._ReusableScripts.Sonidos.Modificadores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Shapes.Sonidos.Modificadores.BlendingWeights
{
	public class ModificadorDeSonidoBlendingWeightSegunBodyFatFemale : ModificadorDePreparacionDeSlotExtraDataDeSonido
	{
		[Serializable]
		public class Config
		{
			public float fatToMinWeight;

			public float fatToMaxWeight;

			public float minWeight;

			public float maxWeight;

			public float outPowerVol = 1f;

			public float inPowerVol = 1f;
		}

		[ReadOnlyUI]
		[SerializeField]
		private Skin m_body;

		private bool m_existePiel;

		[SerializeField]
		private float m_currentBodyFat;

		[SerializeField]
		private float m_currentMod;

		public bool overrideBodyFatValue;

		[Range(-1f, 1f)]
		public float overridedBodyFatValue;

		private ShapeKey m_fat_n;

		private ShapeKey m_fat_p;

		public Config config = new Config();

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_body = this.GetComponentEnRoot<FemaleSkins>()?.skinPartes?.body;
			m_existePiel = m_body != null;
			if (m_existePiel)
			{
				m_fat_n = new ShapeKey(MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_Fat_n);
				m_fat_p = new ShapeKey(MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_Fat_p);
			}
		}

		private float BodyFatValue()
		{
			if (!m_existePiel || overrideBodyFatValue)
			{
				return overridedBodyFatValue;
			}
			float num = Mathf.Lerp(0f, -1f, m_fat_n.GetValor(m_body.skinnedMeshRenderer) / 100f);
			float num2 = Mathf.Lerp(0f, 1f, m_fat_p.GetValor(m_body.skinnedMeshRenderer) / 100f);
			return num + num2;
		}

		protected override void OnPreparandoSlotDeSonidoExtraData(ref ReproductorDeSonidos.PedidoDeReporduccion pedido, ISonido slot, ref object extraData, object sender)
		{
			if (extraData is SonidoBlendingExtraData sonidoBlendingExtraData)
			{
				m_currentBodyFat = BodyFatValue();
				m_currentMod = ModificadorDeRegistroDeSonido.Lerp(config.fatToMinWeight, config.fatToMaxWeight, config.minWeight, config.maxWeight, config.outPowerVol, config.inPowerVol, m_currentBodyFat);
				if (sonidoBlendingExtraData.wasSet)
				{
					sonidoBlendingExtraData.SetValue(m_currentMod * sonidoBlendingExtraData.blendWeight.Value);
				}
				else
				{
					sonidoBlendingExtraData.SetValue(m_currentMod);
				}
			}
		}
	}
}
