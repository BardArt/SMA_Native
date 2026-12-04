using System;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques.Modificadores.BlendingWeights
{
	public class ModificadorDeTouchingSoundBlendingWeightSegunScalaDeBoneFemenino : ModificadorDeTouchingBlendingSound
	{
		[Serializable]
		public class Config
		{
			public float scaleToMinWeight;

			public float scaleToMaxWeight;

			public float minWeight;

			public float maxWeight;

			public float outPowerVol = 1f;

			public float inPowerVol = 1f;
		}

		[SerializeField]
		private float m_Scale;

		[SerializeField]
		private float m_currentMod;

		private FemaleCharacterBones m_FemaleCharacterBones;

		private bool m_existenBones;

		public Config config = new Config();

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_FemaleCharacterBones = this.GetComponentEnRoot<FemaleCharacterBones>();
			m_existenBones = m_FemaleCharacterBones != null;
		}

		protected override void OnRegistrandoExtraData(EstimuloTactil toque, SonidoProductor other, SonidoBlendingExtraData extraData, object sender)
		{
			Transform transform = ((!m_existenBones) ? base.transform : m_FemaleCharacterBones.ObtenerScaleBone(toque.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), toque.side));
			m_Scale = transform.lossyScale.Escala();
			m_currentMod = ModificadorDeTouchingSound.Lerp(config.scaleToMinWeight, config.scaleToMaxWeight, config.minWeight, config.maxWeight, config.outPowerVol, config.inPowerVol, m_Scale);
			if (extraData.wasSet)
			{
				extraData.SetValue(m_currentMod * extraData.blendWeight.Value);
			}
			else
			{
				extraData.SetValue(m_currentMod);
			}
		}
	}
}
