using System;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques.Modificadores
{
	public class ModificadorDeTouchingSoundSegunScalaDeBoneFemenino : ModificadorDeTouchingSound
	{
		[Serializable]
		public class Config
		{
			public float scaleToMinVol;

			public float scaleToMaxVol;

			public float minVol;

			public float maxVol;

			public float outPowerVol = 1f;

			public float inPowerVol = 1f;

			public bool modificarPitch = true;

			public float scaleToMinPitch;

			public float scaleToMaxPitch;

			public float minPitch;

			public float maxPitch;

			public float outPowerPitch = 1f;

			public float inPowerPitch = 1f;
		}

		[SerializeField]
		private float m_Scale;

		[SerializeField]
		private float m_currentVolMod;

		[SerializeField]
		private float m_currentPitchMod;

		private FemaleCharacterBones m_FemaleCharacterBones;

		private bool m_existenBones;

		public Config config = new Config();

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_FemaleCharacterBones = this.GetComponentEnRoot<FemaleCharacterBones>();
			m_existenBones = m_FemaleCharacterBones != null;
		}

		protected override void OnRegistrando(EstimuloTactil toque, SonidoProductor other, ref SonidoMods mods, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender)
		{
			Transform transform = ((!m_existenBones) ? base.transform : m_FemaleCharacterBones.ObtenerScaleBone(toque.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), toque.side));
			m_Scale = transform.lossyScale.Escala();
			m_currentVolMod = ModificadorDeTouchingSound.LerpAlMedio(config.scaleToMinVol, 1f, config.scaleToMaxVol, config.minVol, 1f, config.maxVol, config.outPowerVol, config.inPowerVol, m_Scale);
			mods.volumen *= m_currentVolMod;
			if (config.modificarPitch)
			{
				m_currentPitchMod = ModificadorDeTouchingSound.LerpAlMedio(config.scaleToMinPitch, 1f, config.scaleToMaxPitch, config.minPitch, 1f, config.maxPitch, config.outPowerPitch, config.inPowerPitch, m_Scale);
				mods.pitch *= m_currentPitchMod;
			}
		}
	}
}
