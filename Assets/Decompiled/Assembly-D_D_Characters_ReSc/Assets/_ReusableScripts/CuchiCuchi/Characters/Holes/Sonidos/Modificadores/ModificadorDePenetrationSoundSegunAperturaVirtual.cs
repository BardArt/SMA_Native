using System;
using Assets._ReusableScripts.Sonidos;
using Assets._ReusableScripts.Sonidos.Modificadores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos.Modificadores
{
	public class ModificadorDePenetrationSoundSegunAperturaVirtual : ModificadorDePenetrationSound
	{
		[Serializable]
		public class Config
		{
			public float toMinVol;

			public float toMaxVol;

			public float minVol;

			public float maxVol;

			public float outPowerVol = 1f;

			public bool modificarPitch = true;

			public float toMinPitch;

			public float toMaxPitch;

			public float minPitch;

			public float maxPitch;

			public float outPowerPitch = 1f;
		}

		[SerializeField]
		private float m_currentVolMod;

		[SerializeField]
		private float m_currentPitchMod;

		public Config config = new Config();

		protected override void OnRegistrandoPedido(ref ReproductorDeSonidos.PedidoDeReporduccion pedido, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender)
		{
			float anchuraVirtualUnClampWeigth = base.hole.anchuraVirtualUnClampWeigth;
			m_currentVolMod = ModificadorDeRegistroDeSonido.Lerp(config.toMinVol, config.toMaxVol, config.minVol, config.maxVol, config.outPowerVol, anchuraVirtualUnClampWeigth);
			pedido.mods.volumen *= m_currentVolMod;
			if (config.modificarPitch)
			{
				m_currentPitchMod = ModificadorDeRegistroDeSonido.Lerp(config.toMinPitch, config.toMaxPitch, config.minPitch, config.maxPitch, config.outPowerPitch, anchuraVirtualUnClampWeigth);
				pedido.mods.pitch *= m_currentPitchMod;
			}
		}
	}
}
