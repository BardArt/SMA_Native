using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones
{
	public class SillaRecostableFueraDeRangoDeAltura : SillaRecostable
	{
		[Header("FueraDeRangoDeAltura config")]
		[SerializeField]
		private Vector3 m_forzadoOffset = Vector3.zero;

		private WeakReference<ICharacterUnico> m_lastSentador = new WeakReference<ICharacterUnico>(null);

		public override bool usaDinamicOffset => true;

		public override Vector3 dinamicOffset
		{
			get
			{
				UpdateForzamiento();
				return m_forzadoOffset;
			}
		}

		public override float IsOnGotoPositionRadiusMod => 2.5f;

		public override void UpdateGoto(ICharacter sentador)
		{
			base.UpdateGoto(sentador);
			m_lastSentador.SetTarget(sentador as ICharacterUnico);
		}

		private void UpdateForzamiento()
		{
			if (!m_lastSentador.TryGetTarget(out var target))
			{
				m_forzadoOffset = Vector3.zero;
				return;
			}
			AnimatorCharacter animatorCharacter = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<AnimatorCharacter>(target.ID_Unico, includeInactive: false);
			if (animatorCharacter == null)
			{
				m_forzadoOffset = Vector3.zero;
				return;
			}
			float t;
			if (animatorCharacter.animator.IsInTransition(0))
			{
				t = 1f;
			}
			else
			{
				AnimatorStateInfo currentAnimatorStateInfo = animatorCharacter.animator.GetCurrentAnimatorStateInfo(0);
				bool flag = currentAnimatorStateInfo.IsTag("MainExit");
				bool flag2 = currentAnimatorStateInfo.IsTag("MainEntry");
				if (flag || flag2)
				{
					t = currentAnimatorStateInfo.normalizedTime;
					if (flag)
					{
						t = 1f - t;
					}
					t = t.OutPow(3f);
				}
				else
				{
					t = 1f;
				}
			}
			Vector3 vector = Matrix4x4.TRS(base.idleRootWorldPositon, base.worldRotation, animatorCharacter.animator.transform.lossyScale).MultiplyPoint3x4(animatorCharacter.bones.hips.animationLocalPosition) - base.superficieWorldPositon;
			Vector3 b = FemaleAnimController.sentadaSuperficieVsHipBoneOffset * target.escala - vector;
			Vector3 b2 = Vector3.Lerp(Vector3.zero, b, t);
			m_forzadoOffset = Vector3.Lerp(m_forzadoOffset, b2, Time.deltaTime * 20f);
		}
	}
}
