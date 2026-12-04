using System;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques.Modificadores
{
	public class ModificadorDeTouchingSoundSegunContactos : ModificadorDeTouchingSound
	{
		[Serializable]
		public class Config
		{
			public float cantidadToMinVol = 1f;

			public float cantidadToMaxVol = 5f;

			public float minVol = 0.33f;

			public float maxVol = 1f;

			public float outPowerVol = 2f;
		}

		[SerializeField]
		private float m_cantidadContactos;

		[SerializeField]
		private float m_currentMod;

		public Config config = new Config();

		protected override void OnRegistrando(EstimuloTactil toque, SonidoProductor other, ref SonidoMods mods, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender)
		{
			m_cantidadContactos = toque.cantidadDeContanctos;
			m_currentMod = ModificadorDeTouchingSound.Lerp(config.cantidadToMinVol, config.cantidadToMaxVol, config.minVol, config.maxVol, config.outPowerVol, 1f, m_cantidadContactos);
			mods.volumen *= m_currentMod;
		}
	}
}
