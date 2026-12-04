using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Miscellaneous
{
	public sealed class ResetAnimationShapes : AplicableBehaviour
	{
		public bool onDisable = true;

		public bool onAnimatorDisable = true;

		public bool onUpdateModeChange = true;

		[SerializeField]
		private Animator m_Animator;

		[SerializeField]
		private bool m_animatorEnableState;

		[SerializeField]
		private AnimatorUpdateMode m_AnimatorUpdateMode;

		private List<SkinnedMeshRenderer> m_temp = new List<SkinnedMeshRenderer>();

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_Animator = this.GetComponentEnRoot<Character>()?.bodyAnimator;
			if (m_Animator == null)
			{
				throw new ArgumentNullException("m_Animator", "m_Animator null reference.");
			}
			m_animatorEnableState = m_Animator.enabled;
			m_AnimatorUpdateMode = m_Animator.updateMode;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (onDisable)
			{
				ResetShapes();
			}
		}

		public override void OnUpdateEvent1()
		{
			if (m_Animator.enabled != m_animatorEnableState)
			{
				m_animatorEnableState = m_Animator.enabled;
				if (!m_animatorEnableState && onAnimatorDisable)
				{
					ResetShapes();
				}
			}
			if (m_Animator.updateMode != m_AnimatorUpdateMode)
			{
				m_AnimatorUpdateMode = m_Animator.updateMode;
				ResetShapes();
			}
		}

		public void ResetShapes()
		{
			GetComponentsInChildren(includeInactive: true, m_temp);
			for (int i = 0; i < m_temp.Count; i++)
			{
				ResetShapes(m_temp[i]);
			}
		}

		private void ResetShapes(SkinnedMeshRenderer render)
		{
			if (!MapaSingleton<MapaDeCCAnimationBlendShapes>.Existe)
			{
				return;
			}
			MapaDeCCAnimationBlendShapes instance = MapaSingleton<MapaDeCCAnimationBlendShapes>.instance;
			Mesh sharedMesh = render.sharedMesh;
			for (int i = 0; i < instance.valores.Count; i++)
			{
				int blendShapeIndex = sharedMesh.GetBlendShapeIndex(instance.valores[i]);
				if (blendShapeIndex >= 0)
				{
					render.SetBlendShapeWeight(blendShapeIndex, 0f);
				}
			}
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			ResetShapes();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Reset"
			};
		}
	}
}
