using System;
using UnityEngine;
using com.ootii.Data.Serializers;

namespace com.ootii.Actors.LifeCores
{
	[Serializable]
	public abstract class ActorCoreEffect
	{
		public string _SourceID = "";

		public bool _IsEnabled = true;

		public string _Name = "";

		public float _MaxAge = 2f;

		public float _TriggerDelay = 0.5f;

		protected IActorCore mActorCore;

		protected float mAge;

		protected float mTriggerTime;

		public string SourceID
		{
			get
			{
				return _SourceID;
			}
			set
			{
				_SourceID = value;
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

		public virtual string Name
		{
			get
			{
				return _Name;
			}
			set
			{
				_Name = value;
			}
		}

		public virtual float MaxAge
		{
			get
			{
				return _MaxAge;
			}
			set
			{
				_MaxAge = value;
			}
		}

		public float TriggerDelay
		{
			get
			{
				return _TriggerDelay;
			}
			set
			{
				_TriggerDelay = value;
			}
		}

		public IActorCore ActorCore
		{
			get
			{
				return mActorCore;
			}
			set
			{
				mActorCore = value;
			}
		}

		public virtual float Age
		{
			get
			{
				return mAge;
			}
			set
			{
				mAge = value;
			}
		}

		public float TriggerTime
		{
			get
			{
				return mTriggerTime;
			}
			set
			{
				mTriggerTime = value;
			}
		}

		public ActorCoreEffect()
		{
		}

		public ActorCoreEffect(ActorCore rActorCore)
		{
			mActorCore = rActorCore;
		}

		public virtual void Awake()
		{
		}

		public virtual void Clear()
		{
			mAge = 0f;
			mTriggerTime = 0f;
			mActorCore = null;
		}

		public virtual void Activate(float rTriggerDelay, float rMaxAge)
		{
			mAge = 0f;
			mTriggerTime = 0f;
			MaxAge = rMaxAge;
			TriggerDelay = rTriggerDelay;
			TriggerEffect();
		}

		public virtual void Deactivate()
		{
		}

		public virtual bool Update()
		{
			mAge += Time.deltaTime;
			if (_MaxAge > 0f && mAge > _MaxAge)
			{
				Deactivate();
				return false;
			}
			if (_TriggerDelay > 0f && mTriggerTime + _TriggerDelay < Time.time)
			{
				TriggerEffect();
			}
			return true;
		}

		public virtual void TriggerEffect()
		{
			mTriggerTime = Time.time;
		}

		public virtual void Release()
		{
		}

		public virtual string Serialize()
		{
			return JSONSerializer.Serialize(this, rIncludeProperties: false);
		}

		public virtual void Deserialize(string rDefinition)
		{
			object rObject = this;
			JSONSerializer.DeserializeInto(rDefinition, ref rObject);
		}
	}
}
