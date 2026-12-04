using System.Collections;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.CustomPoses.DebugScripts
{
	public class DebugFemale : CustomMonobehaviour
	{
		public bool disableAI;

		public bool setMaxVagDesgaste;

		public bool setMaxAnusDesgaste;

		public bool setMaxVagHardPointsDesgaste;

		public bool setMaxAnusHardPointsDesgaste;

		private FemaleChar m_char;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_char = this.GetComponentEnRoot<FemaleChar>();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			yield return new WaitForSeconds(3f);
			if (!Application.isEditor)
			{
				yield break;
			}
			if (setMaxVagDesgaste)
			{
				VagController componentInChildren = m_char.GetComponentInChildren<VagController>();
				((IHoleDesgastableDebug)componentInChildren).SumarMotion(1f);
				((IHoleDesgastableDebug)componentInChildren).SumarAnchura(1f);
				((IHoleDesgastableDebug)componentInChildren).SumarProfundidad(1f);
				yield return null;
			}
			if (setMaxAnusDesgaste)
			{
				AnusController componentInChildren2 = m_char.GetComponentInChildren<AnusController>();
				((IHoleDesgastableDebug)componentInChildren2).SumarMotion(1f);
				((IHoleDesgastableDebug)componentInChildren2).SumarAnchura(1f);
				((IHoleDesgastableDebug)componentInChildren2).SumarProfundidad(1f);
				yield return null;
			}
			if (setMaxVagHardPointsDesgaste)
			{
				m_char.GetComponentInChildren<VagHole>().hardPointsList.ForEach(delegate(HoleVirtualHardPoint x)
				{
					x.desgaste = 1f;
				});
				yield return null;
			}
			if (setMaxAnusHardPointsDesgaste)
			{
				m_char.GetComponentInChildren<AnusHole>().hardPointsList.ForEach(delegate(HoleVirtualHardPoint x)
				{
					x.desgaste = 1f;
				});
				yield return null;
			}
			if (disableAI)
			{
				m_char.GetComponentInChildren<FemaleSimpleAi>().gameObject.SetActive(value: false);
				yield return null;
			}
		}
	}
}
