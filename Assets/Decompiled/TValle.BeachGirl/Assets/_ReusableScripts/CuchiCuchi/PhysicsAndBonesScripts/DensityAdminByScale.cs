using System;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public class DensityAdminByScale : CustomUpdatedMonobehaviourBase
	{
		public delegate void VolumenChangedHandler(DensityAdminByScale sender, float initialVolumne, float lastVolumen, float newVolumen);

		private const float margen = 0.001f;

		public Transform scaler;

		public Rigidbody rigid;

		public Transform nonStrechedParent;

		public MaterialDensityMap.Material material;

		[Tooltip("se multiplica por la escala del bone para saber el volumen actual")]
		public float userCalculedInitialVolumen = -1f;

		[ReadOnlyUI]
		public float combinedCurrentVolumen;

		[SerializeField]
		[ReadOnlyUI]
		private float m_initialScale;

		[SerializeField]
		[ReadOnlyUI]
		private float m_initialMass;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentNonStrechedMass;

		private float m_initialVolumen;

		private float m_lastLocalScale;

		private float m_lastNonStrechedScale;

		private float m_initialNonStrechedScale;

		[SerializeField]
		protected GlobalUpdater.UpdateType m_UpdateEvent = GlobalUpdater.UpdateType.fixedUpdate1;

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

		public float initialMass => m_initialMass;

		public float currentNonStrechedMass => m_currentNonStrechedMass;

		public event VolumenChangedHandler LocalVolumenChanged;

		public event VolumenChangedHandler NonStrechedVolumenChanged;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_initialScale = GetCurrentScale(out var nonStrechedScale, out var localScale);
			if (Mathf.Abs(nonStrechedScale - 1f) > 0.001f)
			{
				throw new InvalidOperationException();
			}
			m_initialNonStrechedScale = (m_lastNonStrechedScale = nonStrechedScale);
			m_lastLocalScale = localScale;
			if (userCalculedInitialVolumen <= 0f)
			{
				throw new InvalidOperationException();
			}
			if (!scaler.IsChildOf(nonStrechedParent))
			{
				throw new InvalidOperationException();
			}
			combinedCurrentVolumen = (m_initialVolumen = userCalculedInitialVolumen);
			float num = (rigid.mass = MaterialDensityMap.MassOf(material, combinedCurrentVolumen));
			m_currentNonStrechedMass = (m_initialMass = num);
		}

		public float CalculeCurrentVolumen()
		{
			return GetCurrentVolumen();
		}

		private float GetCurrentVolumen()
		{
			float nonStrechedScale;
			float localScale;
			return GetCurrentScale(out nonStrechedScale, out localScale) * m_initialVolumen / m_initialScale;
		}

		private float GetCurrentScale()
		{
			float nonStrechedScale;
			float localScale;
			return GetCurrentScale(out nonStrechedScale, out localScale);
		}

		private float GetCurrentScale(out float nonStrechedScale, out float localScale)
		{
			Vector3 localScale2 = scaler.localScale;
			Vector3 lossyScale = nonStrechedParent.lossyScale;
			localScale = localScale2.x * localScale2.y * localScale2.z;
			nonStrechedScale = lossyScale.x * lossyScale.y * lossyScale.z;
			return nonStrechedScale * localScale;
		}

		private static float GetScale(bool islocal, Transform target)
		{
			Vector3 vector = ((!islocal) ? target.lossyScale : target.localScale);
			return vector.x * vector.y * vector.z;
		}

		public override void OnUpdateEvent1()
		{
			_ = scaler.lossyScale;
			GetCurrentScale(out var nonStrechedScale, out var localScale);
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			if (Mathf.Abs(localScale - m_lastLocalScale) > 0.001f)
			{
				m_lastLocalScale = localScale;
				flag = true;
				flag2 = true;
			}
			if (Mathf.Abs(nonStrechedScale - m_lastNonStrechedScale) > 0.001f)
			{
				m_lastNonStrechedScale = nonStrechedScale;
				flag = true;
				flag3 = true;
				float num = nonStrechedScale / m_initialNonStrechedScale;
				m_currentNonStrechedMass = m_initialMass * num;
			}
			if (flag)
			{
				combinedCurrentVolumen = GetCurrentVolumen();
				rigid.mass = MaterialDensityMap.MassOf(material, combinedCurrentVolumen);
			}
		}

		protected void OnLocalVolumenChanged(float initialVolumne, float lastVolumen, float newVolumen)
		{
			this.LocalVolumenChanged?.Invoke(this, initialVolumne, lastVolumen, newVolumen);
		}

		protected void OnNonStrechedVolumenChanged(float initialVolumne, float lastVolumen, float newVolumen)
		{
			this.NonStrechedVolumenChanged?.Invoke(this, initialVolumne, lastVolumen, newVolumen);
		}
	}
}
