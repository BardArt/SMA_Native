using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets
{
	public class ScaleChangedBroadcaster : CustomUpdatedMonobehaviourBase
	{
		public delegate void ScaleChangedHandler(Target target);

		[Serializable]
		public class Target
		{
			[SerializeField]
			private Transform m_trans;

			[SerializeField]
			private bool m_checkLocalScale;

			[ReadOnlyUI]
			public Vector3 lastScale;

			public Transform trans => m_trans;

			public bool checkLocalScale => m_checkLocalScale;

			public Target(Transform trans, bool checkLocalScale)
			{
				if (trans == null)
				{
					throw new ArgumentNullException("trans", "trans null reference.");
				}
				m_trans = trans;
				m_checkLocalScale = checkLocalScale;
			}
		}

		[SerializeField]
		protected GlobalUpdater.UpdateType m_UpdateEvent;

		[Obsolete("", true)]
		public bool checkLocalScale;

		[Obsolete("", true)]
		public Transform target;

		[Obsolete("", true)]
		private Vector3 m_lastScale;

		[SerializeField]
		private List<Target> targets = new List<Target>();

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

		public event ScaleChangedHandler ScaleChanged;

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (targets.Count == 0)
			{
				Debug.Log("ScaleChangedBroadcaster no tiene Targets", base.gameObject);
			}
			for (int i = 0; i < targets.Count; i++)
			{
				Target target = targets[i];
				if (target.checkLocalScale)
				{
					target.lastScale = target.trans.localScale;
				}
				else
				{
					target.lastScale = target.trans.lossyScale;
				}
			}
		}

		public void AddTarget(Target target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
			if (target.trans == null)
			{
				throw new ArgumentNullException("target.trans", "target.trans null reference.");
			}
			if (base.isStared)
			{
				throw new NotSupportedException("no se puede añadir targets despues del start. TODO");
			}
			targets.Add(target);
		}

		public Target AddTarget(Transform trans, bool checkLocalScale = false)
		{
			if (base.isStared)
			{
				throw new NotSupportedException("no se puede añadir targets despues del start. TODO");
			}
			Target target = new Target(trans, checkLocalScale);
			targets.Add(target);
			return target;
		}

		public Target AddSelf(bool checkLocalScale = false)
		{
			return AddTarget(base.transform, checkLocalScale);
		}

		public sealed override void OnUpdateEvent1()
		{
			if (targets.Count == 0)
			{
				return;
			}
			for (int i = 0; i < targets.Count; i++)
			{
				Target target = targets[i];
				Vector3 v = ((!target.checkLocalScale) ? target.trans.lossyScale : target.trans.localScale);
				if (!MathfExtension.AlmostEqual(ref target.lastScale, ref v, 0.001f))
				{
					target.lastScale = v;
					OnScaleChanged(target);
				}
			}
		}

		protected void OnScaleChanged(Target target)
		{
			this.ScaleChanged?.Invoke(target);
		}
	}
}
