using System;
using Assets.TValle.BeachGirl.Sexual;
using UnityEngine;

namespace Assets._ReusableScripts.Succion.Sonidos
{
	public class SonidosDeLiberacionDeExplosionDeGarganta : SonidosDeLiberacionDePresionDual<GargantaSexSuccionEngine, IBocaHole>
	{
		[Serializable]
		public class ModificacionDePresionLiberadaConfig
		{
			public float minMod = 0.1f;

			public float maxMod = 1f;

			public float outPower = 2f;
		}

		public ModificacionDePresionLiberadaConfig modificacionDePresionLiberadaConfig = new ModificacionDePresionLiberadaConfig();

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentModDePresionLiberada;

		protected override void OnPresionLiberada(ref float presionLiberada)
		{
			if (!m_Hole.hardPoints.TryGetValue("GARGANTA", out var value))
			{
				m_currentModDePresionLiberada = 1f;
				return;
			}
			m_currentModDePresionLiberada = Mathf.Lerp(modificacionDePresionLiberadaConfig.minMod, modificacionDePresionLiberadaConfig.maxMod, value.resistenciaMod.OutPow(modificacionDePresionLiberadaConfig.outPower));
			presionLiberada *= m_currentModDePresionLiberada;
		}
	}
}
