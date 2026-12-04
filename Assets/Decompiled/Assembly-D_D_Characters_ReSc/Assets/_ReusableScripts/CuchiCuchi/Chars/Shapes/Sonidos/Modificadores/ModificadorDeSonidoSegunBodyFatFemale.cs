using System;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Sonidos;
using Assets._ReusableScripts.Sonidos.Modificadores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Shapes.Sonidos.Modificadores
{
	public class ModificadorDeSonidoSegunBodyFatFemale : ModificadorDeRegistroDeSonido
	{
		[Serializable]
		public class Config
		{
			public bool modificarVolumen = true;

			public float fatToMinVol;

			public float fatToMaxVol;

			public float minVol;

			public float maxVol;

			public float outPowerVol = 1f;

			public float inPowerVol = 1f;

			public bool modificarPitch = true;

			public float fatToMinPitch;

			public float fatToMaxPitch;

			public float minPitch;

			public float maxPitch;

			public float outPowerPitch = 1f;

			public float inPowerPitch = 1f;
		}

		[ReadOnlyUI]
		[SerializeField]
		private Skin m_body;

		private bool m_existePiel;

		[SerializeField]
		private float m_currentBodyFat;

		[SerializeField]
		private float m_currentVolMod;

		[SerializeField]
		private float m_currentPitchMod;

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

		protected override void OnRegistrandoPedido(ref ReproductorDeSonidos.PedidoDeReporduccion pedido, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender)
		{
			m_currentBodyFat = BodyFatValue();
			if (config.modificarVolumen)
			{
				m_currentVolMod = ModificadorDeRegistroDeSonido.LerpAlMedio(config.fatToMinVol, 0f, config.fatToMaxVol, config.minVol, 1f, config.maxVol, config.outPowerVol, config.inPowerVol, m_currentBodyFat);
				pedido.mods.volumen *= m_currentVolMod;
			}
			if (config.modificarPitch)
			{
				m_currentPitchMod = ModificadorDeRegistroDeSonido.LerpAlMedio(config.fatToMinPitch, 0f, config.fatToMaxPitch, config.minPitch, 1f, config.maxPitch, config.outPowerPitch, config.inPowerPitch, m_currentBodyFat);
				pedido.mods.pitch *= m_currentPitchMod;
			}
		}
	}
}
