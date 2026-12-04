using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.HighHeelScripts
{
	public class FemaleCharacterHighHeelable : CustomMonobehaviour, ICharacterHighHeelable
	{
		private IFemaleFullBodyBipedIKs m_IFemaleFullBodyBipedIKs;

		private IKGrounderManager m_IKGrounderManager;

		private FemaleHighHeelSystem m_FemaleHighHeelSystem => m_IFemaleFullBodyBipedIKs.ObtenerCurrentFullBodyBipedIKDeLayer(0).GetComponent<FemaleHighHeelSystem>();

		public float currentHeelLocalHeight => m_FemaleHighHeelSystem.currentHeelLocalHeight;

		public float currentToeLocalHeight => m_FemaleHighHeelSystem.currentToeLocalHeight;

		public float currentHeelWorldHeight => m_FemaleHighHeelSystem.currentHeelWorldHeight;

		public float currentToeWorldHeight => m_FemaleHighHeelSystem.currentToeWorldHeight;

		public float currentRealHeelLocalHeight => m_FemaleHighHeelSystem.currentRealHeelLocalHeight;

		public float currentRealToeLocalHeight => m_FemaleHighHeelSystem.currentRealToeLocalHeight;

		public float currentHeelWorldTotalHeight => m_FemaleHighHeelSystem.currentHeelWorldTotalHeight;

		public float currentToeWorldTotalHeight => m_FemaleHighHeelSystem.currentToeWorldTotalHeight;

		public float currentRealHeelWorldHeight => m_FemaleHighHeelSystem.currentRealHeelWorldHeight;

		public float currentRealToeWorldHeight => m_FemaleHighHeelSystem.currentRealToeWorldHeight;

		public float currentRealHeelWorldTotalHeight => m_FemaleHighHeelSystem.currentRealHeelWorldTotalHeight;

		public float currentRealToeWorldTotalHeight => m_FemaleHighHeelSystem.currentRealToeWorldTotalHeight;

		public ModificableDeFloat grounderIkWeigthModificable => m_IKGrounderManager.weigthModificable;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IFemaleFullBodyBipedIKs = this.GetComponentEnRoot<IFemaleFullBodyBipedIKs>();
			m_IKGrounderManager = this.GetComponentEnRoot<IKGrounderManager>();
		}

		public Vector3 GetDownDirectionFromHeelsL()
		{
			return m_FemaleHighHeelSystem.GetDownDirectionFromHeelsL();
		}

		public Vector3 GetDownDirectionFromHeelsR()
		{
			return m_FemaleHighHeelSystem.GetDownDirectionFromHeelsR();
		}

		public Vector3 GetDownDirectionFromToesL()
		{
			return m_FemaleHighHeelSystem.GetDownDirectionFromToesL();
		}

		public Vector3 GetDownDirectionFromToesR()
		{
			return m_FemaleHighHeelSystem.GetDownDirectionFromToesR();
		}

		public Vector3 GetVirtualDownDirectionFromHeelL()
		{
			return m_FemaleHighHeelSystem.GetVirtualDownDirectionFromHeelL();
		}

		public Vector3 GetVirtualDownDirectionFromHeelR()
		{
			return m_FemaleHighHeelSystem.GetVirtualDownDirectionFromHeelR();
		}

		public Vector3 GetVirtualDownDirectionFromToeL()
		{
			return m_FemaleHighHeelSystem.GetVirtualDownDirectionFromToeL();
		}

		public Vector3 GetVirtualDownDirectionFromToeR()
		{
			return m_FemaleHighHeelSystem.GetVirtualDownDirectionFromToeR();
		}

		public void ResetHeight()
		{
			for (int i = 0; i < m_IFemaleFullBodyBipedIKs.primarios.Count; i++)
			{
				m_IFemaleFullBodyBipedIKs.primarios[i].GetComponent<FemaleHighHeelSystem>().ResetHeight();
			}
		}

		public void SetHeight(float toeLocalHeight, float heelLocalHeight, float toePoseWeight, float heelPoseWeight)
		{
			for (int i = 0; i < m_IFemaleFullBodyBipedIKs.primarios.Count; i++)
			{
				m_IFemaleFullBodyBipedIKs.primarios[i].GetComponent<FemaleHighHeelSystem>().SetHeight(toeLocalHeight, heelLocalHeight, toePoseWeight, heelPoseWeight);
			}
		}
	}
}
