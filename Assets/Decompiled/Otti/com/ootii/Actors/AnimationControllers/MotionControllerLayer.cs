using System;
using System.Collections.Generic;
using UnityEngine;
using com.ootii.Base;
using com.ootii.Messages;
using com.ootii.Utilities;

namespace com.ootii.Actors.AnimationControllers
{
	[Serializable]
	public class MotionControllerLayer : BaseObject
	{
		private int mIndex;

		private MotionController mMotionController;

		public bool _IgnoreMotionOverride;

		public int _AnimatorLayerIndex;

		[NonSerialized]
		public int _AnimatorStateID;

		[NonSerialized]
		public int _AnimatorTransitionID;

		[NonSerialized]
		public float _AnimatorStateNormalizedTime;

		[NonSerialized]
		public float _AnimatorTransitionNormalizedTime;

		public List<MotionControllerMotion> Motions = new List<MotionControllerMotion>();

		public List<string> MotionDefinitions = new List<string>();

		private string mAnimatorLayerName = "";

		private MotionControllerMotion mActiveMotion;

		private MotionControllerMotion mPrevActiveMotion;

		private float mActiveMotionDuration;

		private Vector3 mVelocity = Vector3.zero;

		private Vector3 mMovement = Vector3.zero;

		private Vector3 mAngularVelocity = Vector3.zero;

		private Quaternion mRotation = Quaternion.identity;

		private Quaternion mTilt = Quaternion.identity;

		protected bool mRunDeactivatedUpdate;

		public int Index
		{
			get
			{
				return mIndex;
			}
			set
			{
				mIndex = value;
			}
		}

		public MotionController MotionController
		{
			get
			{
				return mMotionController;
			}
			set
			{
				mMotionController = value;
				for (int i = 0; i < Motions.Count; i++)
				{
					Motions[i].MotionController = mMotionController;
				}
			}
		}

		public bool IgnoreMotionOverride
		{
			get
			{
				return _IgnoreMotionOverride;
			}
			set
			{
				_IgnoreMotionOverride = value;
			}
		}

		public int AnimatorLayerIndex
		{
			get
			{
				return _AnimatorLayerIndex;
			}
			set
			{
				_AnimatorLayerIndex = value;
				if (mMotionController != null && mMotionController.Animator != null)
				{
					mAnimatorLayerName = mMotionController.Animator.GetLayerName(_AnimatorLayerIndex);
				}
			}
		}

		public int AnimatorStateID => _AnimatorStateID;

		public int AnimatorTransitionID => _AnimatorTransitionID;

		public float AnimatorStateNormalizedTime => _AnimatorStateNormalizedTime;

		public float AnimatorTransitionNormalizedTime => _AnimatorTransitionNormalizedTime;

		public string AnimatorLayerName => mAnimatorLayerName;

		public MotionControllerMotion ActiveMotion => mActiveMotion;

		public MotionControllerMotion PrevActiveMotion => mPrevActiveMotion;

		public float ActiveMotionDuration => mActiveMotionDuration;

		public int ActiveMotionPhase
		{
			get
			{
				if (mActiveMotion != null)
				{
					return mActiveMotion.Phase;
				}
				return 0;
			}
		}

		public Vector3 Velocity => mVelocity;

		public Vector3 Movement => mMovement;

		public Vector3 AngularVelocity => mAngularVelocity;

		public Quaternion Rotation => mRotation;

		public Quaternion Tilt => mTilt;

		public bool UseTrendData
		{
			get
			{
				bool result = true;
				if (mActiveMotion != null)
				{
					result = mActiveMotion.UseTrendData;
				}
				return result;
			}
		}

		public MotionControllerLayer()
		{
		}

		public MotionControllerLayer(MotionController rController)
		{
			mMotionController = rController;
		}

		public MotionControllerLayer(string rName, MotionController rController)
		{
			_Name = rName;
			mMotionController = rController;
		}

		public void Awake()
		{
			if (mMotionController != null && mMotionController.Animator != null)
			{
				mAnimatorLayerName = mMotionController.Animator.GetLayerName(_AnimatorLayerIndex);
			}
			for (int i = 0; i < Motions.Count; i++)
			{
				Motions[i].MotionLayer = this;
				Motions[i].Awake();
			}
		}

		public void AddMotion(MotionControllerMotion rMotion)
		{
			if (!Motions.Contains(rMotion))
			{
				rMotion.MotionController = mMotionController;
				rMotion.MotionLayer = this;
				Motions.Add(rMotion);
			}
		}

		public void RemoveMotion(MotionControllerMotion rMotion)
		{
			Motions.Remove(rMotion);
			rMotion.MotionController = null;
			rMotion.MotionLayer = null;
		}

		public bool QueueMotion(MotionControllerMotion rMotion, int rParameter = 0)
		{
			if (!Motions.Contains(rMotion))
			{
				return false;
			}
			if (mActiveMotion == rMotion && mActiveMotion.IsActive)
			{
				return false;
			}
			rMotion.Parameter = rParameter;
			rMotion.QueueActivation = true;
			return true;
		}

		public void LoadAnimatorData()
		{
			InstanciateMotions();
			int count = Motions.Count;
			for (int i = 0; i < count; i++)
			{
				Motions[i].LoadAnimatorData();
			}
		}

		public void FixedUpdateMotions(float rDeltaTime)
		{
			if (mActiveMotion != null)
			{
				mActiveMotion.FixedUpdate(rDeltaTime);
			}
		}

		public void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rMovement, ref Quaternion rRotation)
		{
			if (mActiveMotion != null)
			{
				mActiveMotion.UpdateRootMotion(rDeltaTime, rUpdateIndex, ref rMovement, ref rRotation);
			}
		}

		public void UpdateMotions(float rDeltaTime, int rUpdateIndex)
		{
			int num = -1;
			float num2 = float.MinValue;
			MotionControllerMotion motionControllerMotion = mActiveMotion;
			_AnimatorStateID = mMotionController.State.AnimatorStates[_AnimatorLayerIndex].StateInfo.fullPathHash;
			_AnimatorStateNormalizedTime = mMotionController.State.AnimatorStates[_AnimatorLayerIndex].StateInfo.normalizedTime;
			_AnimatorTransitionID = mMotionController.State.AnimatorStates[_AnimatorLayerIndex].TransitionInfo.fullPathHash;
			_AnimatorTransitionNormalizedTime = mMotionController.State.AnimatorStates[_AnimatorLayerIndex].TransitionInfo.normalizedTime;
			mActiveMotionDuration += Time.deltaTime;
			if (mActiveMotion != null)
			{
				mActiveMotion.IsActivatedFrame = false;
				if (!mActiveMotion.TestUpdate())
				{
					mRunDeactivatedUpdate = true;
					mPrevActiveMotion = mActiveMotion;
					mActiveMotion.Deactivate();
					mActiveMotion = null;
				}
			}
			if (rUpdateIndex == 1 && (mActiveMotion == null || mActiveMotion.IsInterruptible))
			{
				bool flag = false;
				for (int i = 0; i < Motions.Count; i++)
				{
					MotionControllerMotion motionControllerMotion2 = Motions[i];
					motionControllerMotion2.IsActivatedFrame = false;
					if (!motionControllerMotion2.IsEnabled || Time.time - motionControllerMotion2.DeactivationTime < 0.001f || (motionControllerMotion2.ReactivationDelay > 0f && motionControllerMotion2.DeactivationTime + motionControllerMotion2.ReactivationDelay > Time.time))
					{
						continue;
					}
					if (motionControllerMotion2.QueueActivation && (mActiveMotion == null || mActiveMotion.TestInterruption(Motions[i])))
					{
						if (_AnimatorTransitionID == 0)
						{
							flag = true;
							num = i;
							num2 = motionControllerMotion2.Priority;
							motionControllerMotion2.QueueActivation = false;
						}
						break;
					}
					if (motionControllerMotion2 == mActiveMotion)
					{
						if (mActiveMotion.Priority >= num2)
						{
							num = i;
							num2 = mActiveMotion.Priority;
						}
					}
					else if (motionControllerMotion2.IsStartable)
					{
						bool flag2 = motionControllerMotion2.TestActivate();
						if (flag2 && mMotionController.MotionActivatedEvent != null)
						{
							MotionMessage motionMessage = MotionMessage.Allocate();
							motionMessage.ID = EnumMessageID.MSG_MOTION_TEST;
							motionMessage.Motion = motionControllerMotion2;
							motionMessage.Continue = true;
							motionMessage.Data = motionControllerMotion;
							mMotionController.MotionTestActivateEvent.Invoke(motionMessage);
							flag2 = motionMessage.Continue;
							MotionMessage.Release(motionMessage);
						}
						if (flag2 && mMotionController._ActorCore != null)
						{
							MotionMessage motionMessage2 = MotionMessage.Allocate();
							motionMessage2.ID = EnumMessageID.MSG_MOTION_TEST;
							motionMessage2.Motion = motionControllerMotion2;
							motionMessage2.Continue = true;
							motionMessage2.Data = motionControllerMotion;
							mMotionController._ActorCore.SendMessage(motionMessage2);
							flag2 = motionMessage2.Continue;
							MotionMessage.Release(motionMessage2);
						}
						if (flag2 && motionControllerMotion2.Priority >= num2)
						{
							num = i;
							num2 = motionControllerMotion2.Priority;
						}
					}
				}
				if (num >= 0 && num < Motions.Count)
				{
					if (!flag && mActiveMotion != null)
					{
						if (mActiveMotion == Motions[num])
						{
							num = -1;
						}
						else if (mActiveMotion.Priority > num2)
						{
							num = -1;
						}
						else if (mActiveMotion.IsActive && !mActiveMotion.TestInterruption(Motions[num]))
						{
							num = -1;
						}
					}
					if (num >= 0)
					{
						if (mActiveMotion != null && mActiveMotion.IsActive && mActiveMotion != Motions[num])
						{
							mRunDeactivatedUpdate = true;
							mPrevActiveMotion = mActiveMotion;
							mActiveMotion.Deactivate();
						}
						if (mActiveMotion != Motions[num])
						{
							Motions[num].Activate(motionControllerMotion);
						}
						mActiveMotion = Motions[num];
						mActiveMotionDuration = 0f;
					}
				}
			}
			if (mRunDeactivatedUpdate && mPrevActiveMotion != null)
			{
				mRunDeactivatedUpdate = mPrevActiveMotion.DeactivatedUpdate(rDeltaTime, rUpdateIndex);
			}
			for (int j = 0; j < Motions.Count; j++)
			{
				if (Motions[j].IsActive)
				{
					Motions[j].UpdateMotion(rDeltaTime, rUpdateIndex);
					if (mActiveMotion == null && Motions[j].IsActive)
					{
						mActiveMotion = Motions[j];
						mActiveMotionDuration = 0f;
					}
				}
			}
			if (mActiveMotion != null && !mActiveMotion.IsActive)
			{
				mActiveMotion = null;
				mActiveMotionDuration = 0f;
			}
			mAngularVelocity = Vector3.zero;
			mRotation = Quaternion.identity;
			mTilt = Quaternion.identity;
			mVelocity = Vector3.zero;
			mMovement = Vector3.zero;
			for (int k = 0; k < Motions.Count; k++)
			{
				if (Motions[k].IsActive)
				{
					mAngularVelocity += Motions[k].AngularVelocity;
					mRotation *= Motions[k].Rotation;
					mTilt *= Motions[k].Tilt;
					mVelocity += Motions[k].Velocity;
					mMovement += Motions[k].Movement;
				}
			}
		}

		public void OnAnimatorStateChange(int rAnimatorLayer, int rLastStateID, int rNewStateID)
		{
			for (int i = 0; i < Motions.Count; i++)
			{
				if (Motions[i].IsActive)
				{
					Motions[i].OnAnimatorStateChange(rLastStateID, rNewStateID);
				}
			}
		}

		public void OnAnimationEvent(AnimationEvent rEvent)
		{
			for (int i = 0; i < Motions.Count; i++)
			{
				if (Motions[i].IsActive)
				{
					Motions[i].OnAnimationEvent(rEvent);
				}
			}
		}

		public void OnMessageReceived(IMessage rMessage)
		{
			for (int i = 0; i < Motions.Count; i++)
			{
				if (Motions[i].IsEnabled)
				{
					Motions[i].OnMessageReceived(rMessage);
					if (rMessage.IsHandled)
					{
						break;
					}
				}
			}
		}

		public void OnDrawGizmos()
		{
		}

		public void InstanciateMotions()
		{
			int count = Motions.Count;
			int count2 = MotionDefinitions.Count;
			for (int num = count - 1; num >= count2; num--)
			{
				Motions.RemoveAt(num);
			}
			for (int i = 0; i < count2; i++)
			{
				string text = MotionDefinitions[i];
				JSONNode jSONNode = JSONNode.Parse(text);
				if (jSONNode == null)
				{
					continue;
				}
				MotionControllerMotion motionControllerMotion = null;
				string value = jSONNode["Type"].Value;
				Type type = Type.GetType(value);
				if (type == null)
				{
					continue;
				}
				float num2 = 0f;
				if (Motions.Count <= i || value != Motions[i].GetType().AssemblyQualifiedName)
				{
					motionControllerMotion = Activator.CreateInstance(type) as MotionControllerMotion;
					motionControllerMotion.MotionController = mMotionController;
					motionControllerMotion.MotionLayer = this;
					if (Motions.Count <= i)
					{
						Motions.Add(motionControllerMotion);
					}
					else
					{
						Motions[i] = motionControllerMotion;
					}
				}
				else
				{
					motionControllerMotion = Motions[i];
					num2 = motionControllerMotion.Priority;
				}
				if (motionControllerMotion != null)
				{
					motionControllerMotion.DeserializeMotion(text);
					if (num2 > 0f)
					{
						motionControllerMotion.Priority = num2;
					}
					MotionDefinitions[i] = motionControllerMotion.SerializeMotion();
				}
			}
			for (int j = 0; j < Motions.Count; j++)
			{
				Motions[j].Awake();
				Motions[j].Initialize();
			}
		}
	}
}
