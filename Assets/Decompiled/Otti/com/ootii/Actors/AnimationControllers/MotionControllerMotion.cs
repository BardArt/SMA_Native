using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;
using com.ootii.Base;
using com.ootii.Data.Serializers;
using com.ootii.Geometry;
using com.ootii.Helpers;
using com.ootii.Messages;
using com.ootii.Utilities;

namespace com.ootii.Actors.AnimationControllers
{
	public abstract class MotionControllerMotion : BaseObject, IMotionControllerMotion
	{
		public string _Key = "";

		public string _Type = "";

		public int _Category;

		public string _Pack = "Basic";

		public int _Form = -1;

		protected ActorController mActorController;

		protected MotionController mMotionController;

		protected MotionControllerLayer mMotionLayer;

		public float _Priority;

		public bool _IsEnabled = true;

		public bool _OverrideLayers;

		public bool _ShowDebug;

		public string _ActionAlias = "";

		protected bool mIsActive;

		protected bool mIsAnimatorActive;

		protected bool mIsInSubStateMachine;

		protected float mAge;

		protected bool mIsStartable = true;

		protected int mPhase;

		protected int mParameter;

		protected bool mIsInterruptible = true;

		protected bool mQueueActivation;

		public float _ReactivationDelay;

		protected float mDeactivationTime;

		protected bool mIsActivatedFrame;

		protected bool mUseTrendData;

		protected Vector3 mVelocity = Vector3.zero;

		protected Vector3 mMovement = Vector3.zero;

		protected Vector3 mAngularVelocity = Vector3.zero;

		protected Quaternion mRotation = Quaternion.identity;

		protected Quaternion mTilt = Quaternion.identity;

		public bool _IsFixedUpdateEnabled;

		public float _FixedUpdateFPS = 60f;

		protected Dictionary<string, int> mTags;

		[NonSerialized]
		public MotionDelegate OnActivatedEvent;

		[NonSerialized]
		public MotionDelegate OnDeactivatedEvent;

		protected bool mIsFirstUpdate = true;

		protected float mFixedElapsedTime;

		protected List<MotionReachData> mReachData;

		public string _EditorAnimatorSMName = "";

		public string Key => _Key;

		public string Type
		{
			get
			{
				return _Type;
			}
			set
			{
				_Type = value;
			}
		}

		public int Category
		{
			get
			{
				return _Category;
			}
			set
			{
				_Category = value;
			}
		}

		public string Pack
		{
			get
			{
				return _Pack;
			}
			set
			{
				_Pack = value;
			}
		}

		public int Form
		{
			get
			{
				return _Form;
			}
			set
			{
				_Form = value;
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
				mActorController = ((mMotionController != null) ? mMotionController.ActorController : null);
			}
		}

		public MotionControllerLayer MotionLayer
		{
			get
			{
				return mMotionLayer;
			}
			set
			{
				mMotionLayer = value;
			}
		}

		public float Priority
		{
			get
			{
				return _Priority;
			}
			set
			{
				_Priority = value;
			}
		}

		public bool IsEnabled
		{
			get
			{
				return _IsEnabled;
			}
			set
			{
				_IsEnabled = value;
			}
		}

		public bool OverrideLayers
		{
			get
			{
				return _OverrideLayers;
			}
			set
			{
				_OverrideLayers = value;
			}
		}

		public bool ShowDebug
		{
			get
			{
				if (!mMotionController.ShowDebug)
				{
					return false;
				}
				if (!mMotionController.ShowDebugForAllMotions)
				{
					return _ShowDebug;
				}
				return true;
			}
			set
			{
				_ShowDebug = value;
			}
		}

		public string ActionAlias
		{
			get
			{
				return _ActionAlias;
			}
			set
			{
				_ActionAlias = value;
			}
		}

		public bool IsActive => mIsActive;

		public bool IsAnimatorActive
		{
			get
			{
				return mIsAnimatorActive;
			}
			set
			{
				mIsAnimatorActive = value;
			}
		}

		public bool IsInSubStateMachine
		{
			get
			{
				return mIsInSubStateMachine;
			}
			set
			{
				mIsInSubStateMachine = value;
			}
		}

		public float Age => mAge;

		public float StateNormalizedTime => mMotionLayer._AnimatorStateNormalizedTime;

		public bool IsStartable => mIsStartable;

		public int Phase
		{
			get
			{
				return mPhase;
			}
			set
			{
				mPhase = value;
			}
		}

		public int Parameter
		{
			get
			{
				return mParameter;
			}
			set
			{
				mParameter = value;
			}
		}

		public bool IsInterruptible
		{
			get
			{
				return mIsInterruptible;
			}
			set
			{
				mIsInterruptible = value;
			}
		}

		public bool QueueActivation
		{
			get
			{
				return mQueueActivation;
			}
			set
			{
				mQueueActivation = value;
			}
		}

		public float ReactivationDelay
		{
			get
			{
				return _ReactivationDelay;
			}
			set
			{
				_ReactivationDelay = value;
			}
		}

		public float DeactivationTime => mDeactivationTime;

		public bool IsActivatedFrame
		{
			get
			{
				return mIsActivatedFrame;
			}
			set
			{
				mIsActivatedFrame = value;
			}
		}

		public bool UseTrendData
		{
			get
			{
				return mUseTrendData;
			}
			set
			{
				mUseTrendData = value;
			}
		}

		public Vector3 Velocity => mVelocity;

		public Vector3 Movement => mMovement;

		public Vector3 AngularVelocity => mAngularVelocity;

		public Quaternion Rotation => mRotation;

		public Quaternion Tilt => mTilt;

		public virtual bool IsFixedUpdateEnabled
		{
			get
			{
				return _IsFixedUpdateEnabled;
			}
			set
			{
				_IsFixedUpdateEnabled = value;
			}
		}

		public virtual float FixedUpdateFPS
		{
			get
			{
				return _FixedUpdateFPS;
			}
			set
			{
				_FixedUpdateFPS = value;
			}
		}

		public string[] Tags
		{
			get
			{
				if (mTags == null)
				{
					return null;
				}
				return mTags.Keys.ToArray();
			}
		}

		public virtual bool HasAutoGeneratedCode => false;

		public virtual bool VerifyTransition => true;

		public virtual bool IsInMotionState => false;

		public MotionControllerMotion()
		{
		}

		public MotionControllerMotion(string rGUID)
		{
			_GUID = rGUID;
		}

		public MotionControllerMotion(MotionController rController)
		{
			MotionController = rController;
		}

		public virtual void Awake()
		{
			if (!(mMotionController != null))
			{
				return;
			}
			Animator animator = mMotionController.Animator;
			if (!(animator != null))
			{
				return;
			}
			MotionControllerBehaviour[] behaviours = animator.GetBehaviours<MotionControllerBehaviour>();
			for (int i = 0; i < behaviours.Length; i++)
			{
				if (behaviours[i].MotionKey == ((_Key.Length > 0) ? _Key : GetType().FullName))
				{
					behaviours[i].AddMotion(this);
				}
			}
		}

		public virtual void Initialize()
		{
		}

		public virtual void LoadAnimatorData()
		{
		}

		public virtual bool TestActivate()
		{
			return false;
		}

		public virtual bool ExternalTestActivate()
		{
			return true;
		}

		public virtual bool TestUpdate()
		{
			return true;
		}

		public virtual bool TestInterruption(MotionControllerMotion rMotion)
		{
			return true;
		}

		public virtual bool Activate(MotionControllerMotion rPrevMotion)
		{
			mIsActive = true;
			mIsAnimatorActive = false;
			mIsInSubStateMachine = false;
			mAge = 0f;
			if (OnActivatedEvent != null)
			{
				OnActivatedEvent(mMotionLayer._AnimatorLayerIndex, this);
			}
			if (mMotionController.MotionActivated != null)
			{
				mMotionController.MotionActivated(mMotionLayer._AnimatorLayerIndex, this, rPrevMotion);
			}
			MotionMessage motionMessage = MotionMessage.Allocate();
			motionMessage.ID = EnumMessageID.MSG_MOTION_ACTIVATE;
			motionMessage.Motion = this;
			motionMessage.Data = rPrevMotion;
			if (mMotionController.MotionActivatedEvent != null)
			{
				mMotionController.MotionActivatedEvent.Invoke(motionMessage);
			}
			if (mMotionController._ActorCore != null)
			{
				mMotionController._ActorCore.SendMessage(motionMessage);
			}
			MotionMessage.Release(motionMessage);
			return true;
		}

		public virtual bool Interrupt(object rParameter)
		{
			return true;
		}

		public virtual void Deactivate()
		{
			mIsActive = false;
			mIsStartable = true;
			mMovement = Vector3.zero;
			mVelocity = Vector3.zero;
			mRotation = Quaternion.identity;
			mAngularVelocity = Vector3.zero;
			mDeactivationTime = Time.time;
			mIsAnimatorActive = false;
			mIsInSubStateMachine = false;
			if (OnDeactivatedEvent != null)
			{
				OnDeactivatedEvent(mMotionLayer._AnimatorLayerIndex, this);
			}
			if (mMotionController.MotionDeactivated != null)
			{
				mMotionController.MotionDeactivated(mMotionLayer._AnimatorLayerIndex, this);
			}
			MotionMessage motionMessage = MotionMessage.Allocate();
			motionMessage.ID = EnumMessageID.MSG_MOTION_DEACTIVATE;
			motionMessage.Motion = this;
			if (mMotionController.MotionDeactivatedEvent != null)
			{
				mMotionController.MotionDeactivatedEvent.Invoke(motionMessage);
			}
			if (mMotionController._ActorCore != null)
			{
				mMotionController._ActorCore.SendMessage(motionMessage);
			}
			MotionMessage.Release(motionMessage);
		}

		public void UpdateMotion(float rDeltaTime, int rUpdateIndex)
		{
			if (!_IsEnabled)
			{
				return;
			}
			if (mIsAnimatorActive && mMotionLayer._AnimatorTransitionID == 0)
			{
				mIsInSubStateMachine = true;
			}
			if (mActorController._IsFixedUpdateEnabled)
			{
				Update(rDeltaTime, rUpdateIndex);
				if (mMotionController.MotionUpdated != null)
				{
					mMotionController.MotionUpdated(rDeltaTime, rUpdateIndex, mMotionLayer._AnimatorLayerIndex, this);
				}
				return;
			}
			int num = 0;
			float num2 = rDeltaTime;
			if (!_IsFixedUpdateEnabled || _FixedUpdateFPS <= 0f)
			{
				num = 1;
			}
			else
			{
				num2 = 1f / _FixedUpdateFPS;
				if (Mathf.Abs(num2 - rDeltaTime) < num2 * 0.1f)
				{
					num = 1;
				}
				else
				{
					mFixedElapsedTime += rDeltaTime;
					while (mFixedElapsedTime >= num2)
					{
						num++;
						mFixedElapsedTime -= num2;
						if (num >= 5)
						{
							mFixedElapsedTime = 0f;
							break;
						}
					}
				}
			}
			mAge += rDeltaTime;
			if (num > 0)
			{
				for (int i = 1; i <= num; i++)
				{
					Update(num2, i);
					if (mMotionController.MotionUpdated != null)
					{
						mMotionController.MotionUpdated(num2, i, mMotionLayer._AnimatorLayerIndex, this);
					}
					mIsFirstUpdate = false;
				}
			}
			else
			{
				Update(num2, num);
				if (mMotionController.MotionUpdated != null)
				{
					mMotionController.MotionUpdated(num2, num, mMotionLayer._AnimatorLayerIndex, this);
				}
			}
		}

		public virtual void FixedUpdate(float rDeltaTime)
		{
		}

		public virtual void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rMovement, ref Quaternion rRotation)
		{
		}

		public virtual void Update(float rDeltaTime, int rUpdateIndex)
		{
		}

		public virtual bool DeactivatedUpdate(float rDeltaTime, int rUpdateIndex)
		{
			return false;
		}

		protected virtual void ClearReachData()
		{
			if (mReachData == null)
			{
				mReachData = new List<MotionReachData>();
			}
			for (int i = 0; i < mReachData.Count; i++)
			{
				MotionReachData.Release(mReachData[i]);
			}
			mReachData.Clear();
		}

		protected virtual Vector3 GetReachMovement(Vector3 rTarget, Vector3 rPosition, float rStart, float rEnd = 1f, bool rStay = true, bool rTest = true, bool rX = true, bool rY = true, bool rZ = true)
		{
			Vector3 vector = Vector3.zero;
			if (rTest && mMotionLayer._AnimatorStateNormalizedTime > rStart && (mMotionLayer._AnimatorStateNormalizedTime < rEnd || rStay))
			{
				float num = (mMotionLayer._AnimatorStateNormalizedTime - rStart) / (rEnd - rStart);
				if (num < 0f)
				{
					num = 0f;
				}
				else if (num > 1f)
				{
					num = 1f;
				}
				vector = ((num <= 0f) ? Vector3.zero : ((!(num >= 1f)) ? ((rTarget - rPosition) * num) : (rTarget - rPosition)));
				if (!rX)
				{
					vector -= Vector3.Project(vector, mMotionController._Transform.right);
				}
				if (!rY)
				{
					vector -= Vector3.Project(vector, mMotionController._Transform.up);
				}
				if (!rZ)
				{
					vector -= Vector3.Project(vector, mMotionController._Transform.forward);
				}
			}
			return vector;
		}

		protected virtual Vector3 GetReachMovement(Vector3 rTarget, Vector3 rPosition, float rPercent = 1f, bool rTest = true, bool rX = true, bool rY = true, bool rZ = true)
		{
			Vector3 vector = Vector3.zero;
			if (rTest)
			{
				vector = ((rPercent <= 0f) ? Vector3.zero : ((!(rPercent >= 1f)) ? ((rTarget - rPosition) * rPercent) : (rTarget - rPosition)));
				if (!rX)
				{
					vector -= Vector3.Project(vector, mMotionController._Transform.right);
				}
				if (!rY)
				{
					vector -= Vector3.Project(vector, mMotionController._Transform.up);
				}
				if (!rZ)
				{
					vector -= Vector3.Project(vector, mMotionController._Transform.forward);
				}
			}
			return vector;
		}

		protected virtual Vector3 GetReachMovement()
		{
			Vector3 zero = Vector3.zero;
			if (mReachData != null)
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				float animatorStateNormalizedTime = mMotionLayer._AnimatorStateNormalizedTime;
				int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
				float animatorTransitionNormalizedTime = mMotionLayer._AnimatorTransitionNormalizedTime;
				for (int i = 0; i < mReachData.Count; i++)
				{
					if (mReachData[i].IsComplete)
					{
						continue;
					}
					if (mReachData[i].StateID == animatorStateID && animatorStateNormalizedTime >= mReachData[i].StartTime)
					{
						float rBase = (animatorStateNormalizedTime - mReachData[i].StartTime) / (mReachData[i].EndTime - mReachData[i].StartTime);
						if (animatorStateNormalizedTime >= mReachData[i].EndTime)
						{
							rBase = 1f;
							mReachData[i].IsComplete = true;
						}
						Vector3 position = mActorController._Transform.position;
						Vector3 vector = mReachData[i].ReachTarget - position;
						zero += vector * NumberHelper.Pow(rBase, mReachData[i].Power);
					}
					else if (mReachData[i].TransitionID == animatorTransitionID && animatorTransitionNormalizedTime >= mReachData[i].StartTime)
					{
						float rBase2 = (animatorTransitionNormalizedTime - mReachData[i].StartTime) / (mReachData[i].EndTime - mReachData[i].StartTime);
						if (animatorTransitionNormalizedTime >= mReachData[i].EndTime)
						{
							rBase2 = 1f;
							mReachData[i].IsComplete = true;
						}
						Vector3 position2 = mActorController._Transform.position;
						Vector3 vector2 = mReachData[i].ReachTarget - position2;
						zero += vector2 * NumberHelper.Pow(rBase2, mReachData[i].Power);
					}
				}
			}
			return zero;
		}

		protected virtual Quaternion GetReachRotation(float rStartTime, float rEndTime, float rTotalAngle, ref float rUsedAngle)
		{
			Quaternion result = Quaternion.identity;
			if (rUsedAngle != rTotalAngle)
			{
				float animatorStateNormalizedTime = mMotionLayer._AnimatorStateNormalizedTime;
				if (animatorStateNormalizedTime > rStartTime && animatorStateNormalizedTime <= rEndTime)
				{
					float num = (animatorStateNormalizedTime - rStartTime) / (rEndTime - rStartTime);
					result = Quaternion.AngleAxis(rTotalAngle * num - rUsedAngle, Vector3.up);
					rUsedAngle = rTotalAngle * num;
				}
				else if (animatorStateNormalizedTime > rEndTime)
				{
					result = Quaternion.AngleAxis(rTotalAngle - rUsedAngle, Vector3.up);
					rUsedAngle = rTotalAngle;
				}
			}
			return result;
		}

		public virtual void OnAnimatorIK(Animator rAnimator, int rLayer)
		{
		}

		public virtual void OnAnimatorStateChange(int rLastStateID, int rNewStateID)
		{
		}

		public virtual void OnAnimationEvent(AnimationEvent rEvent)
		{
		}

		public virtual void OnMessageReceived(IMessage rMessage)
		{
		}

		public virtual int GetStateID(string rState)
		{
			return Animator.StringToHash($"{mMotionLayer.AnimatorLayerName}.{_EditorAnimatorSMName}.{rState}");
		}

		public virtual int GetAnyStateTransitionID(string rEndState)
		{
			return Animator.StringToHash($"AnyState -> {mMotionLayer.AnimatorLayerName}.{_EditorAnimatorSMName}.{rEndState}");
		}

		public virtual int GetEntryTransitionID(string rEndState)
		{
			return Animator.StringToHash($"Entry -> {mMotionLayer.AnimatorLayerName}.{_EditorAnimatorSMName}.{rEndState}");
		}

		public virtual int GetTransitionID(string rStartState, string rEndState)
		{
			return Animator.StringToHash(string.Format("{0}.{1}.{2} -> {0}.{1}.{3}", mMotionLayer.AnimatorLayerName, _EditorAnimatorSMName, rStartState, rEndState));
		}

		public virtual bool IsMotionState(int rState)
		{
			return false;
		}

		public virtual bool IsMotionState(int rStateID, int rTransitionID)
		{
			return false;
		}

		public virtual bool TagExists(string rTag)
		{
			if (mTags == null)
			{
				return false;
			}
			if (rTag == null || rTag.Length == 0)
			{
				return false;
			}
			return mTags.ContainsKey(rTag);
		}

		public virtual void AddTag(string rTag)
		{
			if (rTag != null && rTag.Length != 0)
			{
				if (mTags == null)
				{
					mTags = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
				}
				if (!mTags.ContainsKey(rTag))
				{
					mTags.Add(rTag, 0);
				}
			}
		}

		public virtual void RemoveTag(string rTag)
		{
			if (mTags != null && rTag != null && rTag.Length != 0)
			{
				mTags.Remove(rTag);
			}
		}

		public virtual string SerializeMotion()
		{
			if (_Type.Length == 0)
			{
				_Type = GetType().AssemblyQualifiedName;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			stringBuilder.Append(", \"Type\" : \"" + _Type + "\"");
			stringBuilder.Append(", \"Name\" : \"" + _Name + "\"");
			stringBuilder.Append(", \"Form\" : \"" + _Form + "\"");
			stringBuilder.Append(", \"Priority\" : \"" + _Priority + "\"");
			stringBuilder.Append(", \"OverrideLayers\" : \"" + _OverrideLayers + "\"");
			stringBuilder.Append(", \"ActionAlias\" : \"" + _ActionAlias.ToString() + "\"");
			stringBuilder.Append(", \"IsEnabled\" : \"" + _IsEnabled + "\"");
			stringBuilder.Append(", \"ReactivationDelay\" : \"" + _ReactivationDelay + "\"");
			stringBuilder.Append(", \"ShowDebug\" : \"" + _ShowDebug + "\"");
			stringBuilder.Append(", \"Category\" : \"" + _Category + "\"");
			stringBuilder.Append(", \"Pack\" : \"" + _Pack + "\"");
			string text = "";
			if (mTags != null)
			{
				text = string.Join("|", mTags.Keys.ToArray());
			}
			stringBuilder.Append(", \"Tags\" : \"" + text + "\"");
			PropertyInfo[] properties = typeof(MotionControllerMotion).GetProperties();
			PropertyInfo[] properties2 = GetType().GetProperties();
			foreach (PropertyInfo propertyInfo in properties2)
			{
				if (!propertyInfo.CanWrite || ReflectionHelper.IsDefined(propertyInfo, typeof(SerializationIgnoreAttribute)))
				{
					continue;
				}
				bool flag = true;
				for (int j = 0; j < properties.Length; j++)
				{
					if (propertyInfo.Name == properties[j].Name)
					{
						flag = false;
						break;
					}
				}
				if (!flag || propertyInfo.GetValue(this, null) == null)
				{
					continue;
				}
				object value = propertyInfo.GetValue(this, null);
				if (propertyInfo.PropertyType == typeof(Vector2))
				{
					stringBuilder.Append(", \"" + propertyInfo.Name + "\" : \"" + ((Vector2)value).ToString("G8") + "\"");
				}
				else if (propertyInfo.PropertyType == typeof(Vector3))
				{
					stringBuilder.Append(", \"" + propertyInfo.Name + "\" : \"" + ((Vector3)value).ToString("G8") + "\"");
				}
				else if (propertyInfo.PropertyType == typeof(Vector4))
				{
					stringBuilder.Append(", \"" + propertyInfo.Name + "\" : \"" + ((Vector4)value).ToString("G8") + "\"");
				}
				else if (propertyInfo.PropertyType == typeof(Transform))
				{
					Transform transform = value as Transform;
					if (transform != null)
					{
						string text2 = ((mMotionController.transform != null) ? JSONSerializer.GetFullPath(mMotionController.transform) : "");
						string text3 = JSONSerializer.GetFullPath(transform);
						if ((float)text2.Length > 0f)
						{
							text3 = JSONSerializer.ReplaceFirst(text3, text2, "[OOTII_ROOT]");
						}
						stringBuilder.Append(", \"" + propertyInfo.Name + "\" : \"" + text3 + "\"");
					}
				}
				else if (propertyInfo.PropertyType == typeof(GameObject))
				{
					GameObject gameObject = value as GameObject;
					if (gameObject != null)
					{
						string text4 = ((mMotionController != null) ? JSONSerializer.GetFullPath(mMotionController.transform) : "");
						string text5 = JSONSerializer.GetFullPath(gameObject.transform);
						if ((float)text4.Length > 0f)
						{
							text5 = JSONSerializer.ReplaceFirst(text5, text4, "[OOTII_ROOT]");
						}
						stringBuilder.Append(", \"" + propertyInfo.Name + "\" : \"" + text5 + "\"");
					}
				}
				else
				{
					stringBuilder.Append(", \"" + propertyInfo.Name + "\" : \"" + value.ToString() + "\"");
				}
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		public virtual void DeserializeMotion(string rDefinition)
		{
			JSONNode jSONNode = JSONNode.Parse(rDefinition);
			if (jSONNode == null)
			{
				return;
			}
			JSONNode jSONNode2 = jSONNode["Tags"];
			if (jSONNode2 != null)
			{
				if (jSONNode2.Value == null || jSONNode2.Value.Length == 0)
				{
					mTags.Clear();
					mTags = null;
				}
				else
				{
					if (mTags == null)
					{
						mTags = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
					}
					mTags.Clear();
					string[] array = jSONNode2.Value.Split('|');
					for (int i = 0; i < array.Length; i++)
					{
						mTags.Add(array[i], 0);
					}
				}
			}
			PropertyInfo[] properties = GetType().GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (!propertyInfo.CanWrite)
				{
					continue;
				}
				JSONNode jSONNode3 = jSONNode[propertyInfo.Name];
				if (jSONNode3 == null)
				{
					if (propertyInfo.PropertyType == typeof(string))
					{
						propertyInfo.SetValue(this, "", null);
					}
				}
				else if (propertyInfo.PropertyType == typeof(string))
				{
					propertyInfo.SetValue(this, jSONNode3.Value, null);
				}
				else if (propertyInfo.PropertyType == typeof(int))
				{
					propertyInfo.SetValue(this, jSONNode3.AsInt, null);
				}
				else if (propertyInfo.PropertyType == typeof(float))
				{
					propertyInfo.SetValue(this, jSONNode3.AsFloat, null);
				}
				else if (propertyInfo.PropertyType == typeof(bool))
				{
					propertyInfo.SetValue(this, jSONNode3.AsBool, null);
				}
				else if (propertyInfo.PropertyType == typeof(Vector2))
				{
					Vector2 zero = Vector2.zero;
					zero = zero.FromString(jSONNode3.Value);
					propertyInfo.SetValue(this, zero, null);
				}
				else if (propertyInfo.PropertyType == typeof(Vector3))
				{
					Vector3 zero2 = Vector3.zero;
					zero2 = zero2.FromString(jSONNode3.Value);
					propertyInfo.SetValue(this, zero2, null);
				}
				else if (propertyInfo.PropertyType == typeof(Vector4))
				{
					Vector4 zero3 = Vector4.zero;
					zero3 = zero3.FromString(jSONNode3.Value);
					propertyInfo.SetValue(this, zero3, null);
				}
				else if (propertyInfo.PropertyType == typeof(Transform))
				{
					string value = jSONNode3.Value;
					Transform transform = null;
					if (value.Contains("[OOTII_ROOT]") && mMotionController != null)
					{
						value = jSONNode3.Value.Replace("[OOTII_ROOT]", "");
						if (value.Length > 0 && value.Substring(0, 1) == "/")
						{
							value = value.Substring(1);
						}
						transform = ((value.Length == 0) ? mMotionController.transform : JSONSerializer.RootObject.transform.Find(value));
					}
					else
					{
						GameObject gameObject = GameObject.Find(value);
						if (gameObject != null)
						{
							transform = gameObject.transform;
						}
					}
					if (transform != null)
					{
						propertyInfo.SetValue(this, transform, null);
					}
				}
				else
				{
					if (!(propertyInfo.PropertyType == typeof(GameObject)))
					{
						continue;
					}
					string value2 = jSONNode3.Value;
					GameObject gameObject2 = null;
					if (value2.Contains("[OOTII_ROOT]") && mMotionController != null)
					{
						value2 = jSONNode3.Value.Replace("[OOTII_ROOT]", "");
						if (value2.Length > 0 && value2.Substring(0, 1) == "/")
						{
							value2 = value2.Substring(1);
						}
						Transform transform2 = ((value2.Length == 0) ? mMotionController.transform : mMotionController.gameObject.transform.Find(value2));
						if (transform2 != null)
						{
							gameObject2 = transform2.gameObject;
						}
					}
					else
					{
						gameObject2 = GameObject.Find(value2);
					}
					if (gameObject2 != null)
					{
						propertyInfo.SetValue(this, gameObject2, null);
					}
				}
			}
		}

		public virtual void OnStateMachineEnter(Animator rAnimator, int rStateMachinePathHash)
		{
		}

		public virtual void OnStateMachineExit(Animator rAnimator, int rStateMachinePathHash)
		{
		}

		public virtual void OnStateEnter(Animator rAnimator, AnimatorStateInfo rAnimatorStateInfo, int rLayerIndex)
		{
		}

		public virtual void OnStateExit(Animator rAnimator, AnimatorStateInfo rAnimatorStateInfo, int rLayerIndex)
		{
		}

		public virtual void OnStateUpdate(Animator rAnimator, AnimatorStateInfo rAnimatorStateInfo, int rLayerIndex)
		{
		}

		public virtual void OnStateMove(Animator rAnimator, AnimatorStateInfo rAnimatorStateInfo, int rLayerIndex)
		{
		}

		public virtual void OnStateIK(Animator rAnimator, AnimatorStateInfo rAnimatorStateInfo, int rLayerIndex)
		{
		}
	}
}
