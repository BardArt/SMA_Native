using System;
using System.Collections.Generic;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk
{
	[RequireComponent(typeof(FullBodyBipedIK))]
	public class TValleEffectorForcer : CustomMonobehaviour
	{
		public delegate void UpdateHandler(FullBodyBipedIK fullBodyBipedIK, IKEventData IKEventData, IKPassEventData PassEventData, TValleEffectorForcer sender);

		[Serializable]
		public class WeigthDePasada
		{
			public FullBodyBipedEffector fullBodyBipedEffector;

			public int pass;

			public float weigth;
		}

		public bool debugDraw;

		private IIKUpdater m_Updater;

		public Vector3 bodyOffset;

		public Vector3 leftShoulderOffset;

		public Vector3 rightShoulderOffset;

		public Vector3 leftThighOffset;

		public Vector3 rightThighOffset;

		public Vector3 leftHandOffset;

		public Vector3 rightHandOffset;

		public Vector3 leftFootOffset;

		public Vector3 rightFootOffset;

		public float bodyOffsetWeight;

		public float leftShoulderOffsetWeight;

		public float rightShoulderOffsetWeight;

		public float leftThighOffsetWeight;

		public float rightThighOffsetWeight;

		public float leftHandOffsetWeight;

		public float rightHandOffsetWeight;

		public float leftFootOffsetWeight;

		public float rightFootOffsetWeight;

		private FullBodyBipedIK m_FullBodyBipedIK;

		private Queue<(IKEffector, Vector3)> effectorsPositionChanges = new Queue<(IKEffector, Vector3)>();

		private Queue<(IKEffector, float)> effectorsPositionWeightBackUp = new Queue<(IKEffector, float)>();

		public FullBodyBipedIK fullBodyBipedIK => m_FullBodyBipedIK;

		public event UpdateHandler updating;

		public event UpdateHandler updated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_Updater == null)
			{
				throw new ArgumentNullException("m_Updater", "m_Updater null reference.");
			}
			m_FullBodyBipedIK = GetComponent<FullBodyBipedIK>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Subscribe();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			Unsubscribe();
		}

		protected void Subscribe()
		{
			if (m_Updater != null)
			{
				m_Updater.onSingleIKUpdatingPass2 += OnSingleIKUpdatingPass2;
				m_Updater.onSingleIKUpdatedPass2 += OnSingleIKUpdatedPass2;
			}
		}

		protected void Unsubscribe()
		{
			if (m_Updater != null)
			{
				m_Updater.onSingleIKUpdatingPass2 -= OnSingleIKUpdatingPass2;
				m_Updater.onSingleIKUpdatedPass2 -= OnSingleIKUpdatedPass2;
			}
		}

		private void OnSingleIKUpdatingPass2(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (base.isActiveAndEnabled && !(m_FullBodyBipedIK != IK))
			{
				this.updating?.Invoke(m_FullBodyBipedIK, IKEventData, PassEventData, this);
				ModifyOffset();
				this.updated?.Invoke(m_FullBodyBipedIK, IKEventData, PassEventData, this);
			}
		}

		private void OnSingleIKUpdatedPass2(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (!(m_FullBodyBipedIK != IK))
			{
				IKUpdated();
			}
		}

		private void ModifyOffset()
		{
			FixOffset(m_FullBodyBipedIK.solver.bodyEffector, FullBodyBipedEffector.Body, bodyOffset, bodyOffsetWeight);
			FixOffset(m_FullBodyBipedIK.solver.leftShoulderEffector, FullBodyBipedEffector.LeftShoulder, leftShoulderOffset, leftShoulderOffsetWeight);
			FixOffset(m_FullBodyBipedIK.solver.rightShoulderEffector, FullBodyBipedEffector.RightShoulder, rightShoulderOffset, rightShoulderOffsetWeight);
			FixOffset(m_FullBodyBipedIK.solver.leftThighEffector, FullBodyBipedEffector.LeftThigh, leftThighOffset, leftThighOffsetWeight);
			FixOffset(m_FullBodyBipedIK.solver.rightThighEffector, FullBodyBipedEffector.RightThigh, rightThighOffset, rightThighOffsetWeight);
			FixOffset(m_FullBodyBipedIK.solver.leftHandEffector, FullBodyBipedEffector.LeftHand, leftHandOffset, leftHandOffsetWeight);
			FixOffset(m_FullBodyBipedIK.solver.rightHandEffector, FullBodyBipedEffector.RightHand, rightHandOffset, rightHandOffsetWeight);
			FixOffset(m_FullBodyBipedIK.solver.leftFootEffector, FullBodyBipedEffector.LeftFoot, leftFootOffset, leftFootOffsetWeight);
			FixOffset(m_FullBodyBipedIK.solver.rightFootEffector, FullBodyBipedEffector.RightFoot, rightFootOffset, rightFootOffsetWeight);
		}

		private void FixOffset(IKEffector effector, FullBodyBipedEffector fullBodyBipedEffector, Vector3 positionOffset, float weigth)
		{
			if (!(positionOffset == Vector3.zero) || !(weigth <= 0f))
			{
				weigth = Mathf.Clamp01(weigth);
				_ = effector.position;
				positionOffset *= weigth;
				(IKEffector, Vector3) item = (effector, positionOffset);
				effectorsPositionChanges.Enqueue(item);
				effector.position += positionOffset;
				(IKEffector, float) item2 = (effector, effector.positionWeight);
				effectorsPositionWeightBackUp.Enqueue(item2);
				effector.positionWeight = Mathf.Lerp(effector.positionWeight, 1f, weigth);
				_ = debugDraw;
			}
		}

		private void IKUpdated()
		{
			while (effectorsPositionChanges.Count > 0)
			{
				(IKEffector, Vector3) tuple = effectorsPositionChanges.Dequeue();
				tuple.Item1.position -= tuple.Item2;
			}
			while (effectorsPositionWeightBackUp.Count > 0)
			{
				(IKEffector, float) tuple2 = effectorsPositionWeightBackUp.Dequeue();
				tuple2.Item1.positionWeight = tuple2.Item2;
			}
			bodyOffset = Vector3.zero;
			leftShoulderOffset = Vector3.zero;
			rightShoulderOffset = Vector3.zero;
			leftThighOffset = Vector3.zero;
			rightThighOffset = Vector3.zero;
			leftHandOffset = Vector3.zero;
			rightHandOffset = Vector3.zero;
			leftFootOffset = Vector3.zero;
			rightFootOffset = Vector3.zero;
			bodyOffsetWeight = 0f;
			leftShoulderOffsetWeight = 0f;
			rightShoulderOffsetWeight = 0f;
			leftThighOffsetWeight = 0f;
			rightThighOffsetWeight = 0f;
			leftHandOffsetWeight = 0f;
			rightHandOffsetWeight = 0f;
			leftFootOffsetWeight = 0f;
			rightFootOffsetWeight = 0f;
		}
	}
}
