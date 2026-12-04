using System;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques.Modificadores
{
	public class ModificadorDeTouchingSoundSegunForce : ModificadorDeTouchingSound
	{
		[Serializable]
		public class Config
		{
			public float noPhysicsVol = 1f;

			public float noPhysicsPitch = 1f;

			public float forceToMinVol;

			public float forceToMaxVol;

			public float minVol;

			public float maxVol;

			public float outPowerVol = 1f;

			public bool modificarPitch = true;

			public float forceToMinPitch;

			public float forceToMaxPitch;

			public float minPitch;

			public float maxPitch;

			public float outPowerPitch = 1f;
		}

		[SerializeField]
		private float m_force;

		[SerializeField]
		private float m_velocidadRelativaEmuladaMaxima;

		public bool debugDraw;

		public Config config = new Config();

		protected override void OnRegistrando(EstimuloTactil toque, SonidoProductor other, ref SonidoMods mods, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender)
		{
			if (!toque.esDePhysicsEngine)
			{
				mods.pitch *= config.noPhysicsPitch;
				mods.volumen *= config.noPhysicsVol;
				return;
			}
			_ = debugDraw;
			m_velocidadRelativaEmuladaMaxima = toque.velocidadRelativaEmuladaMaxima;
			m_force = toque.impulsoPhysics.magnitude / Time.fixedDeltaTime;
			float num = ModificadorDeTouchingSound.Lerp(config.forceToMinVol, config.forceToMaxVol, config.minVol, config.maxVol, config.outPowerVol, 1f, m_force);
			mods.volumen *= num;
			if (config.modificarPitch)
			{
				float num2 = ModificadorDeTouchingSound.Lerp(config.forceToMinPitch, config.forceToMaxPitch, config.minPitch, config.maxPitch, config.outPowerPitch, 1f, m_force);
				mods.pitch *= num2;
			}
		}
	}
}
