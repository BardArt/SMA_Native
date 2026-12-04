using System;
using UnityEngine;

namespace Assets._ReusableScripts.Sonidos.Modificadores
{
	public class ModificadorDeSonidoSegunEnergiaOther : ModificadorDeRegistroDeSonido
	{
		[Serializable]
		public class Config
		{
			public float energiaToMinVol;

			public float energiaToMaxVol;

			public float minVol;

			public float maxVol;

			public float outPowerVol = 1f;

			public bool modificarPitch = true;

			public float energiaToMinPitch;

			public float energiaToMaxPitch;

			public float minPitch;

			public float maxPitch;

			public float outPowerPitch = 1f;
		}

		[SerializeField]
		private float m_energia;

		[SerializeField]
		private float m_velocidadRelativaEmuladaMaxima;

		public Config config = new Config();

		protected override void OnRegistrandoPedido(ref ReproductorDeSonidos.PedidoDeReporduccion pedido, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender)
		{
			float? num = pedido.other?.rigid?.mass;
			float num2 = ((!num.HasValue) ? 1000f : num.Value);
			m_velocidadRelativaEmuladaMaxima = pedido.input;
			m_energia = num2 * 0.5f * (m_velocidadRelativaEmuladaMaxima * m_velocidadRelativaEmuladaMaxima);
			float num3 = ModificadorDeRegistroDeSonido.Lerp(config.energiaToMinVol, config.energiaToMaxVol, config.minVol, config.maxVol, config.outPowerVol, m_energia);
			pedido.mods.volumen *= num3;
			if (config.modificarPitch)
			{
				float num4 = ModificadorDeRegistroDeSonido.Lerp(config.energiaToMinPitch, config.energiaToMaxPitch, config.minPitch, config.maxPitch, config.outPowerPitch, m_energia);
				pedido.mods.pitch *= num4;
			}
		}
	}
}
