using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[RequireComponent(typeof(Circular8BoneChain))]
	public class HoleDeformationScaleAdmin : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		protected GlobalUpdater.UpdateType m_UpdateEvent = GlobalUpdater.UpdateType.yieldFixedUpdate1;

		public float modMin = 5.25f;

		public float modMax = 1.75f;

		public float power = 1.3333334f;

		private Transform m_target;

		private Circular8BoneChain m_hole;

		private Vector3 velocity = Vector3.zero;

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

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		public void Init(Transform targetToDef)
		{
			if (targetToDef == null)
			{
				throw new ArgumentNullException("targetToDef", "targetToDef null reference.");
			}
			m_target = targetToDef;
			Initialize();
			ManualStart();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_hole = GetComponent<Circular8BoneChain>();
		}

		public override void OnUpdateEvent1()
		{
			bool isPenetrated = m_hole.isPenetrated;
			float a = Mathf.Lerp(t: Mathf.InverseLerp(0.01f, 0.1f, isPenetrated ? m_hole.estadoDePuntos.actualLocal.maxLocalHole : m_hole.estadoDePuntos.actualLocal.maxLimpiaLocalHole).OutPow(power), a: modMax, b: modMin);
			a = Mathf.Max(a, 0f);
			Vector3 target = Vector3.one + Vector3.one * a * a;
			if (!isPenetrated)
			{
				target = new Vector3(target.x, target.y, Mathf.Min(modMax, target.z));
			}
			m_target.localScale = Vector3.SmoothDamp(m_target.localScale, target, ref velocity, 0.5f, 150f);
		}
	}
}
