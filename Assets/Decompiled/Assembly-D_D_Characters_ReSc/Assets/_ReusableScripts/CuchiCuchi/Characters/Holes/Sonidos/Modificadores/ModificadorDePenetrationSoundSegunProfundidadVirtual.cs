using System;
using Assets._ReusableScripts.Sonidos;
using Assets._ReusableScripts.Sonidos.Modificadores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos.Modificadores
{
	public class ModificadorDePenetrationSoundSegunProfundidadVirtual : ModificadorDePenetrationSound
	{
		public enum TipoDeInput
		{
			[Tooltip("en lugar de usar las unidad, se una el weight, 1 para max 0 para min")]
			weight,
			[Tooltip("se usan las unidad locales de hole")]
			local
		}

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

		public TipoDeInput tipoDeInput;

		public Config config = new Config();

		protected override void OnRegistrandoPedido(ref ReproductorDeSonidos.PedidoDeReporduccion pedido, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender)
		{
			float currentValue = tipoDeInput switch
			{
				TipoDeInput.weight => base.hole.profundidadPhysicsUnClampWeigth, 
				TipoDeInput.local => base.hole.profundidadInternalsLocalActual, 
				_ => throw new ArgumentOutOfRangeException(tipoDeInput.ToString()), 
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
