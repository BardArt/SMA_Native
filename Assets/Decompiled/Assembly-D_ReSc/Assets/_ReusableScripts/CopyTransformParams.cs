using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public class CopyTransformParams : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		protected GlobalUpdater.UpdateType m_UpdateEvent = GlobalUpdater.UpdateType.lateUpdate1;

		public Transform target;

		public GlobalUpdater.UpdateType updateEvent
		{
			get
			{
				return m_UpdateEvent;
			}
			set
			{
				m_UpdateEvent = value;
			}
		}

		public sealed override int updateEvent1Index => (int)m_UpdateEvent;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (target == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
		}

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			target.position = base.transform.position;
			target.rotation = base.transform.rotation;
		}
	}
}
