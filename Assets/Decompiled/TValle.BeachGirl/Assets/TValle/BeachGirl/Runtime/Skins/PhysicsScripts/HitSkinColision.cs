using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Skins.PhysicsScripts
{
	[Serializable]
	public class HitSkinColision : ColisionPhysicaV2
	{
		private Skin m_skin;

		private List<ParteDelCuerpoHumano> m_partesHumanasImpactadas;

		public Skin skin => m_skin;

		public IReadOnlyList<ParteDelCuerpoHumano> partesHumanasImpactadas => m_partesHumanasImpactadas;

		public void Poblar(Skin skin, IStepVelocitySaverEmulated nosotrosSaver, Transform boneTarget, Collision collision, RaycastHit hit, IReadOnlyList<ParteDelCuerpoHumano> partesImpactadasCopia)
		{
			Poblar(skin, nosotrosSaver, boneTarget, collision, hit.normal, hit.point, partesImpactadasCopia);
		}

		public void Poblar(Skin skin, IStepVelocitySaverEmulated nosotrosSaver, Transform boneTarget, Collision collision, Vector3 normal, Vector3 point, IReadOnlyList<ParteDelCuerpoHumano> partesImpactadasCopia)
		{
			m_skin = skin;
			if (m_partesHumanasImpactadas == null)
			{
				m_partesHumanasImpactadas = new List<ParteDelCuerpoHumano>();
			}
			if (m_partesHumanasImpactadas.Count > 0)
			{
				m_partesHumanasImpactadas.Clear();
			}
			for (int i = 0; i < partesImpactadasCopia.Count; i++)
			{
				m_partesHumanasImpactadas.Add(partesImpactadasCopia[i]);
			}
			PoblarDesdeCollision(collision, normal, point, nosotrosSaver, boneTarget);
		}

		protected override void OnClearPhysica()
		{
			m_skin = null;
			if (m_partesHumanasImpactadas != null)
			{
				m_partesHumanasImpactadas.Clear();
			}
		}
	}
}
