using System;
using Assets.Base.BeachGirl.Controladores.Materiales.Runtime;
using Assets._ReusableScripts.Sonidos;
using Assets._ReusableScripts.Sonidos.Modificadores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos.Modificadores
{
	public class ModificadorDePenetrationSoundSegunHumedad : ModificadorDePenetrationSound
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

		public bool overrideValores;

		public ControlladorDeFemalePielBrillo.Weights overrideMods;

		public Config config = new Config();

		private ControlladorDeFemalePielBrillo m_controllador;

		private bool m_controlladorExiste;

		[SerializeField]
		private float m_currentVolMod;

		[SerializeField]
		private float m_currentPitchMod;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_controllador = this.GetComponentEnRoot<ControlladorDeFemalePielBrillo>();
			m_controlladorExiste = m_controllador != null;
		}

		protected override void OnRegistrandoPedido(ref ReproductorDeSonidos.PedidoDeReporduccion pedido, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender)
		{
			ControlladorDeFemalePielBrillo.Weights weights = ((!overrideValores && m_controlladorExiste) ? m_controllador.weights : overrideMods);
			float currentValue = base.parte switch
			{
				ParteDelCuerpoHumano.ano => weights.anus, 
				ParteDelCuerpoHumano.vag => weights.vag, 
				_ => throw new ArgumentOutOfRangeException(base.parte.ToString()), 
			};
			m_currentVolMod = ModificadorDeRegistroDeSonido.Lerp(config.toMinVol, config.toMaxVol, config.minVol, config.maxVol, config.outPowerVol, currentValue);
			pedido.mods.volumen *= m_currentVolMod;
			if (config.modificarPitch)
			{
				m_currentPitchMod = ModificadorDeRegistroDeSonido.Lerp(config.toMinPitch, config.toMaxPitch, config.minPitch, config.maxPitch, config.outPowerPitch, currentValue);
				pedido.mods.pitch *= m_currentPitchMod;
			}
		}
	}
}
