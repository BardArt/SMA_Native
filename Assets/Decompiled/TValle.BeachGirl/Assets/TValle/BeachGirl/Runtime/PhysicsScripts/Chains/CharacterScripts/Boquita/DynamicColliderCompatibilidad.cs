using System.Collections.Generic;
using Assets.Base.Bones.Runtime.PoseLoaderSaver;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita
{
	public class DynamicColliderCompatibilidad : CustomMonobehaviour
	{
		private LoadPosesFormLastFrameAndRestore m_LoadPosesFormLastFrameAndRestore;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_LoadPosesFormLastFrameAndRestore = this.GetComponentNotNull<LoadPosesFormLastFrameAndRestore>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			Transform some = base.transform.FindDeepChild(instance.LabiosRoot);
			List<Transform> targets = new List<Transform>
			{
				some.FindDeepChild(instance.LabioOutUp),
				some.FindDeepChild(instance.LabioOutDown),
				some.FindDeepChild(instance.LabioOutUp_R),
				some.FindDeepChild(instance.LabioOutUp_L),
				some.FindDeepChild(instance.LabioOutDown_R),
				some.FindDeepChild(instance.LabioOutDown_L),
				some.FindDeepChild(instance.LabioOutSide_R),
				some.FindDeepChild(instance.LabioOutSide_L),
				some.FindDeepChild(instance.LabioInUp),
				some.FindDeepChild(instance.LabioInDown),
				some.FindDeepChild(instance.LabioInUp_R),
				some.FindDeepChild(instance.LabioInUp_L),
				some.FindDeepChild(instance.LabioInDown_R),
				some.FindDeepChild(instance.LabioInDown_L),
				some.FindDeepChild(instance.LabioInSide_R),
				some.FindDeepChild(instance.LabioInSide_L),
				some.FindDeepChild(instance.LabioOutSTREUp),
				some.FindDeepChild(instance.LabioOutSTREDown),
				some.FindDeepChild(instance.LabioOutSTREUp_R),
				some.FindDeepChild(instance.LabioOutSTREUp_L),
				some.FindDeepChild(instance.LabioOutSTREDown_R),
				some.FindDeepChild(instance.LabioOutSTREDown_L),
				some.FindDeepChild(instance.LabioOutSTRESide_R),
				some.FindDeepChild(instance.LabioOutSTRESide_L),
				some.FindDeepChild(instance.DEFLabioInUp_R),
				some.FindDeepChild(instance.DEFLabioInUp_L),
				some.FindDeepChild(instance.DEFLabioInDown_R),
				some.FindDeepChild(instance.DEFLabioInDown_L),
				some.FindDeepChild(instance.DEFLabioInUp_R_001),
				some.FindDeepChild(instance.DEFLabioInUp_L_001),
				some.FindDeepChild(instance.DEFLabioInDown_R_001),
				some.FindDeepChild(instance.DEFLabioInDown_L_001)
			};
			m_LoadPosesFormLastFrameAndRestore.Init(targets, GlobalUpdater.UpdateType.afterPhyscisConstraints, GlobalUpdater.UpdateType.beforeDynamicColliders, GlobalUpdater.UpdateType.afterDynamicColliders);
		}
	}
}
