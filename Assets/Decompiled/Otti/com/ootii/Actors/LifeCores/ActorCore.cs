using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using com.ootii.Actors.AnimationControllers;
using com.ootii.Actors.Attributes;
using com.ootii.Actors.Combat;
using com.ootii.Data.Serializers;
using com.ootii.Helpers;
using com.ootii.Messages;
using com.ootii.Reactors;

namespace com.ootii.Actors.LifeCores
{
	public class ActorCore : MonoBehaviour, IActorCore, ILifeCore, IActorStateSource, IDamageable
	{
		public GameObject _AttributeSourceOwner;

		[NonSerialized]
		protected IAttributeSource mAttributeSource;

		public bool _IsAlive = true;

		public string _HealthID = "Health";

		public string _DamagedMotion = "Damaged";

		public string _DeathMotion = "Death";

		public List<ActorCoreState> _States = new List<ActorCoreState>();

		public List<ReactorAction> _Reactors = new List<ReactorAction>();

		public List<string> _ReactorDefinitions = new List<string>();

		public List<ActorCoreEffect> _Effects = new List<ActorCoreEffect>();

		public List<string> _EffectDefinitions = new List<string>();

		public List<ReactorActionEvent> _StoredUnityEvents = new List<ReactorActionEvent>();

		protected Dictionary<string, int> mStateHash = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

		public GameObject AttributeSourceOwner
		{
			get
			{
				return _AttributeSourceOwner;
			}
			set
			{
				_AttributeSourceOwner = value;
			}
		}

		public IAttributeSource AttributeSource
		{
			get
			{
				return mAttributeSource;
			}
			set
			{
				mAttributeSource = value;
			}
		}

		public Transform Transform => base.gameObject.transform;

		public virtual bool IsAlive
		{
			get
			{
				return _IsAlive;
			}
			set
			{
				_IsAlive = value;
			}
		}

		public string HealthID
		{
			get
			{
				return _HealthID;
			}
			set
			{
				_HealthID = value;
			}
		}

		public string DamagedMotion
		{
			get
			{
				return _DamagedMotion;
			}
			set
			{
				_DamagedMotion = value;
			}
		}

		public string DeathMotion
		{
			get
			{
				return _DeathMotion;
			}
			set
			{
				_DeathMotion = value;
			}
		}

		public List<ActorCoreState> States
		{
			get
			{
				return _States;
			}
			set
			{
				_States = value;
			}
		}

		public List<ReactorAction> Reactors
		{
			get
			{
				return _Reactors;
			}
			set
			{
				_Reactors = value;
			}
		}

		public List<ActorCoreEffect> Effects
		{
			get
			{
				return _Effects;
			}
			set
			{
				_Effects = value;
			}
		}

		protected virtual void Awake()
		{
			if (_AttributeSourceOwner != null)
			{
				AttributeSource = InterfaceHelper.GetComponent<IAttributeSource>(_AttributeSourceOwner);
			}
			if (AttributeSource == null)
			{
				AttributeSource = InterfaceHelper.GetComponent<IAttributeSource>(base.gameObject);
				if (AttributeSource != null)
				{
					_AttributeSourceOwner = base.gameObject;
				}
			}
			InstantiateStates();
			InstantiateReactors();
			InstantiateEffects();
		}

		public void InstantiateStates()
		{
			mStateHash.Clear();
			for (int i = 0; i < _States.Count; i++)
			{
				mStateHash.Add(_States[i]._Name, i);
			}
		}

		public bool StateExists(string rName)
		{
			return mStateHash.ContainsKey(rName);
		}

		public void RemoveState(string rName)
		{
			bool flag = false;
			for (int num = _States.Count - 1; num >= 0; num--)
			{
				if (string.Compare(_States[num]._Name, rName) == 0)
				{
					flag = true;
					_States.RemoveAt(num);
				}
			}
			if (flag)
			{
				InstantiateStates();
			}
		}

		public int GetStateValue(string rName)
		{
			if (mStateHash.ContainsKey(rName))
			{
				return _States[mStateHash[rName]].Value;
			}
			return 0;
		}

		public void SetStateValue(string rName, int rValue)
		{
			if (!mStateHash.ContainsKey(rName))
			{
				ActorCoreState actorCoreState = new ActorCoreState();
				actorCoreState.Name = rName;
				actorCoreState.Value = rValue;
				_States.Add(actorCoreState);
				InstantiateStates();
			}
			int value = _States[mStateHash[rName]].Value;
			_States[mStateHash[rName]].Value = rValue;
			for (int i = 0; i < _Reactors.Count && (!_Reactors[i].IsEnabled || !_Reactors[i].TestActivate(value, rValue) || Reactors[i].Activate()); i++)
			{
			}
		}

		public void InstantiateReactors()
		{
			int count = _ReactorDefinitions.Count;
			for (int num = _Reactors.Count - 1; num >= count; num--)
			{
				_Reactors.RemoveAt(num);
			}
			for (int i = 0; i < count; i++)
			{
				string text = _ReactorDefinitions[i];
				Type type = JSONSerializer.GetType(text);
				if (type == null)
				{
					continue;
				}
				ReactorAction reactorAction = null;
				if (_Reactors.Count <= i || !type.Equals(_Reactors[i].GetType()))
				{
					reactorAction = Activator.CreateInstance(type) as ReactorAction;
					reactorAction.Owner = base.gameObject;
					if (_Reactors.Count <= i)
					{
						_Reactors.Add(reactorAction);
					}
					else
					{
						_Reactors[i] = reactorAction;
					}
				}
				else
				{
					reactorAction = _Reactors[i];
				}
				reactorAction?.Deserialize(text);
			}
			for (int j = 0; j < _Reactors.Count; j++)
			{
				_Reactors[j].Owner = base.gameObject;
				_Reactors[j].Awake();
			}
		}

		public virtual void AddReactor(ReactorAction rReactor)
		{
			_Reactors.Add(rReactor);
			_ReactorDefinitions.Add(rReactor.Serialize());
			rReactor.Owner = base.gameObject;
			rReactor.Awake();
		}

		public virtual void RemoveReactor(ReactorAction rReactor)
		{
			for (int i = 0; i < _Reactors.Count; i++)
			{
				if (_Reactors[i] == rReactor)
				{
					_Reactors.RemoveAt(i);
					_ReactorDefinitions.RemoveAt(i);
					break;
				}
			}
		}

		public virtual ReactorAction GetReactor(string rNameID)
		{
			for (int i = 0; i < _Reactors.Count; i++)
			{
				if (string.Compare(_Reactors[i].Name, rNameID) == 0)
				{
					return _Reactors[i];
				}
			}
			return null;
		}

		public virtual T GetReactor<T>(string rName = null) where T : ReactorAction
		{
			Type typeFromHandle = typeof(T);
			for (int i = 0; i < _Reactors.Count; i++)
			{
				if ((rName == null || string.Compare(_Reactors[i].Name, rName) == 0) && _Reactors[i].GetType() == typeFromHandle)
				{
					return (T)_Reactors[i];
				}
			}
			return null;
		}

		public void InstantiateEffects()
		{
			int count = _EffectDefinitions.Count;
			for (int num = _Effects.Count - 1; num >= count; num--)
			{
				_Effects.RemoveAt(num);
			}
			for (int i = 0; i < count; i++)
			{
				string text = _EffectDefinitions[i];
				Type type = JSONSerializer.GetType(text);
				if (type == null)
				{
					continue;
				}
				ActorCoreEffect actorCoreEffect = null;
				if (_Effects.Count <= i || !type.Equals(_Effects[i].GetType()))
				{
					actorCoreEffect = Activator.CreateInstance(type) as ActorCoreEffect;
					actorCoreEffect.ActorCore = this;
					if (_Effects.Count <= i)
					{
						_Effects.Add(actorCoreEffect);
					}
					else
					{
						_Effects[i] = actorCoreEffect;
					}
				}
				else
				{
					actorCoreEffect = _Effects[i];
				}
				actorCoreEffect?.Deserialize(text);
			}
			for (int j = 0; j < _Effects.Count; j++)
			{
				_Effects[j].Awake();
			}
		}

		public virtual ActorCoreEffect GetActiveEffectFromName(string rName)
		{
			for (int i = 0; i < _Effects.Count; i++)
			{
				if (string.Compare(_Effects[i].Name, rName) == 0)
				{
					return _Effects[i];
				}
			}
			return null;
		}

		public virtual T GetActiveEffectFromName<T>(string rName = null) where T : ActorCoreEffect
		{
			for (int i = 0; i < _Effects.Count; i++)
			{
				if ((rName == null || string.Compare(_Effects[i].Name, rName) == 0) && _Effects[i].GetType() == typeof(T))
				{
					return (T)_Effects[i];
				}
			}
			return null;
		}

		public virtual T GetActiveEffectFromSourceID<T>(string rSourceID) where T : ActorCoreEffect
		{
			for (int i = 0; i < _Effects.Count; i++)
			{
				if (string.Compare(_Effects[i].SourceID, rSourceID) == 0 && _Effects[i].GetType() == typeof(T))
				{
					return (T)_Effects[i];
				}
			}
			return null;
		}

		public ReactorActionEvent GetStoredUnityEvent(int rIndex)
		{
			if (rIndex < 0 || rIndex >= _StoredUnityEvents.Count)
			{
				return null;
			}
			return _StoredUnityEvents[rIndex];
		}

		public ReactorActionEvent GetStoredGameObject(ref int rIndex)
		{
			if (rIndex < 0 || rIndex >= _StoredUnityEvents.Count)
			{
				rIndex = -1;
				return null;
			}
			if (_StoredUnityEvents[rIndex] == null)
			{
				rIndex = -1;
				return null;
			}
			return _StoredUnityEvents[rIndex];
		}

		public int StoreUnityEvent(int rIndex, ReactorActionEvent rObject)
		{
			int num = rIndex;
			if (rObject == null)
			{
				if (num >= 0 && num < _StoredUnityEvents.Count)
				{
					_StoredUnityEvents[num] = null;
				}
				num = -1;
			}
			else
			{
				if (num == -1)
				{
					num = _StoredUnityEvents.Count;
					_StoredUnityEvents.Add(null);
				}
				_StoredUnityEvents[num] = rObject;
			}
			return num;
		}

		public void SendMessage(IMessage rMessage)
		{
			for (int i = 0; i < _Reactors.Count && (!_Reactors[i].IsEnabled || !_Reactors[i].TestActivate(rMessage) || _Reactors[i].Activate()); i++)
			{
			}
		}

		protected virtual void Update()
		{
			for (int i = 0; i < _Reactors.Count; i++)
			{
				ReactorAction reactorAction = _Reactors[i];
				if (reactorAction._IsEnabled && reactorAction._IsActive)
				{
					reactorAction.Update();
				}
			}
			for (int j = 0; j < _Effects.Count; j++)
			{
				ActorCoreEffect actorCoreEffect = _Effects[j];
				if (!actorCoreEffect.Update())
				{
					_Effects.RemoveAt(j);
					j--;
					actorCoreEffect.Release();
				}
			}
		}

		public virtual bool TestAffected(IMessage rMessage)
		{
			return true;
		}

		public virtual bool OnDamaged(DamageMessage rMessage)
		{
			if (!IsAlive)
			{
				return true;
			}
			float num = 0f;
			if (AttributeSource != null && rMessage != null)
			{
				num = AttributeSource.GetAttributeValue(HealthID, 0f) - rMessage.Damage;
				AttributeSource.SetAttributeValue(HealthID, num);
			}
			if (num <= 0f)
			{
				OnKilled(rMessage);
			}
			else if (rMessage != null)
			{
				bool flag = true;
				if (rMessage != null)
				{
					flag = rMessage.AnimationEnabled;
				}
				if (flag)
				{
					MotionController component = base.gameObject.GetComponent<MotionController>();
					if (component != null)
					{
						rMessage.ID = CombatMessage.MSG_DEFENDER_DAMAGED;
						component.SendMessage(rMessage);
					}
					if (!rMessage.IsHandled && DamagedMotion.Length > 0)
					{
						MotionControllerMotion motionControllerMotion = null;
						if (component != null)
						{
							motionControllerMotion = component.GetMotion(DamagedMotion);
						}
						if (motionControllerMotion != null)
						{
							component.ActivateMotion(motionControllerMotion);
						}
						else if (Animator.StringToHash(DeathMotion) != 0)
						{
							Animator component2 = base.gameObject.GetComponent<Animator>();
							if (component2 != null)
							{
								component2.CrossFade(DamagedMotion, 0.25f, 0);
							}
						}
					}
				}
			}
			return true;
		}

		public virtual void OnKilled(DamageMessage rMessage)
		{
			IsAlive = false;
			if (AttributeSource != null && HealthID.Length > 0)
			{
				AttributeSource.SetAttributeValue(HealthID, 0f);
			}
			StartCoroutine(InternalDeath(rMessage));
		}

		protected virtual IEnumerator InternalDeath(IMessage rMessage)
		{
			ActorController lActorController = base.gameObject.GetComponent<ActorController>();
			MotionController lMotionController = base.gameObject.GetComponent<MotionController>();
			if (rMessage != null && lMotionController != null)
			{
				rMessage.ID = CombatMessage.MSG_DEFENDER_KILLED;
				lMotionController.SendMessage(rMessage);
				if (!rMessage.IsHandled && DeathMotion.Length > 0)
				{
					MotionControllerMotion motion = lMotionController.GetMotion(DeathMotion);
					if (motion != null)
					{
						lMotionController.ActivateMotion(motion);
					}
					else if (Animator.StringToHash(DeathMotion) != 0)
					{
						Animator component = base.gameObject.GetComponent<Animator>();
						if (component != null)
						{
							try
							{
								component.CrossFade(DeathMotion, 0.25f, 0);
							}
							catch
							{
							}
						}
					}
				}
				yield return new WaitForSeconds(3f);
				lMotionController.enabled = false;
				lMotionController.ActorController.enabled = false;
			}
			Collider[] components = base.gameObject.GetComponents<Collider>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].enabled = false;
			}
			if (lActorController != null)
			{
				lActorController.RemoveBodyShapes();
			}
		}

		GameObject ILifeCore.gameObject => base.gameObject;
	}
}
