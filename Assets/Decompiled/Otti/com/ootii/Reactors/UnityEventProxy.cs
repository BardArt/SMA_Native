using System;
using UnityEngine;
using com.ootii.Actors.LifeCores;
using com.ootii.Base;

namespace com.ootii.Reactors
{
	[Serializable]
	[BaseName("Unity Event Proxy")]
	[BaseDescription("Reactor that calls the Unity Event when it is activated. ")]
	public class UnityEventProxy : ReactorAction
	{
		public int _StoredUnityEventIndex = -1;

		[NonSerialized]
		protected ActorCore mActorCore;

		public UnityEventProxy()
		{
		}

		public UnityEventProxy(GameObject rOwner)
			: base(rOwner)
		{
			mActorCore = rOwner.GetComponent<ActorCore>();
		}

		public override void Awake()
		{
			if (mOwner != null)
			{
				mActorCore = mOwner.GetComponent<ActorCore>();
			}
			if (_StoredUnityEventIndex < 0)
			{
				_StoredUnityEventIndex = mActorCore.StoreUnityEvent(-1, new ReactorActionEvent());
			}
		}

		public override bool Activate()
		{
			base.Activate();
			if (_StoredUnityEventIndex >= 0 && _StoredUnityEventIndex < mActorCore._StoredUnityEvents.Count)
			{
				mActorCore._StoredUnityEvents[_StoredUnityEventIndex]?.Invoke(this);
			}
			Deactivate();
			return true;
		}

		public override void Deactivate()
		{
			base.Deactivate();
		}
	}
}
