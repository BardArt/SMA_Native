using System;
using Assets.TValle.BeachGirl.Runtime.Guias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita
{
	public class LabiosBonesFollowingLabiosChain : CustomUpdatedMonobehaviourBase
	{
		private LabiosChain m_LabiosChain;

		private CollecionDeGuiasSlaveChildOf m_guias;

		public bool updateLabioBonesPoses = true;

		public bool updateLabioBonesPosition = true;

		public bool updateLabioBonesRotation = true;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.afterFixedUpdates2;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_LabiosChain = GetComponent<LabiosChain>();
			if (!m_LabiosChain.isStared)
			{
				SetManualStart();
				m_LabiosChain.stared += M_LabiosChain_stared;
			}
		}

		private void M_LabiosChain_stared(object sender)
		{
			ManualStart();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Animator bodyAnimator = this.GetRoot().bodyAnimator;
			Renderer renderer = MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerRenderer(bodyAnimator, MapaSingleton<MapaSingletonDeMainSkins>.instance.body);
			m_guias = renderer.GetComponentInChildren<CollecionDeGuiasSlaveChildOf>();
			if (m_guias == null)
			{
				throw new ArgumentNullException("m_guias", "m_guias null reference.");
			}
		}

		public void UpdateBonesPoses()
		{
			if (updateLabioBonesPoses)
			{
				UpdateBonePose(MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioOutUp, MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInUp);
				UpdateBonePose(MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioOutUp_L, MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInUp_L);
				UpdateBonePose(MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioOutSide_L, MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInSide_L);
				UpdateBonePose(MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioOutDown_L, MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInDown_L);
				UpdateBonePose(MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioOutDown, MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInDown);
				UpdateBonePose(MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioOutDown_R, MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInDown_R);
				UpdateBonePose(MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioOutSide_R, MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInSide_R);
				UpdateBonePose(MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioOutUp_R, MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInUp_R);
			}
		}

		private void UpdateBonePose(string puntoName, string guiaName)
		{
			if (!m_guias.guiasPorNombreDeSlave.TryGetValue(guiaName, out var value))
			{
				throw new InvalidOperationException();
			}
			Transform transform = (Transform)value;
			if (!m_LabiosChain.indexDePuntoNombre.TryGetValue(puntoName, out var value2))
			{
				throw new InvalidOperationException();
			}
			LabioPoint labioPoint = m_LabiosChain.puntos[value2];
			if (updateLabioBonesPosition)
			{
				Vector3 vector = labioPoint.targetBodyTransform.position - transform.position;
				labioPoint.scalerBone.position += vector;
			}
			if (updateLabioBonesRotation)
			{
				Quaternion quaternion = labioPoint.targetBodyTransform.rotation * Quaternion.Inverse(transform.rotation);
				labioPoint.scalerBone.rotation *= quaternion;
			}
		}

		public override void OnUpdateEvent1()
		{
			UpdateBonesPoses();
		}
	}
}
