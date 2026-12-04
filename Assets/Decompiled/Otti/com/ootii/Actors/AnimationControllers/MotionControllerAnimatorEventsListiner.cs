using System;
using UnityEngine;

namespace com.ootii.Actors.AnimationControllers
{
	[RequireComponent(typeof(Animator))]
	public sealed class MotionControllerAnimatorEventsListiner : MonoBehaviour
	{
		private Animator m_Animator;

		private MotionController m_MotionController;

		private void Awake()
		{
			m_Animator = GetComponent<Animator>();
			m_MotionController = GetComponentInParent<MotionController>();
			if (m_MotionController == null)
			{
				throw new ArgumentNullException("m_MotionController", "m_MotionController null reference.");
			}
		}

		private void OnAnimatorIK(int layerIndex)
		{
			m_MotionController.OnAnimatorIK(layerIndex);
		}

		private void OnAnimatorMove()
		{
			m_MotionController.OnAnimatorMove();
		}
	}
}
