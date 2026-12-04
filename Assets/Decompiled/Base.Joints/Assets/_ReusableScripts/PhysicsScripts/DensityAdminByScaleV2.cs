using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public class DensityAdminByScaleV2 : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class References
		{
			public Transform scaler;

			public Rigidbody rigid;

			public Transform nonStrechedParent;
		}

		[Serializable]
		public class Config
		{
			public MaterialDensityMap.Material material;

			[Tooltip("se multiplica por la escala del bone para saber el volumen actual")]
			public float userCalculedInitialVolumen = -1f;
		}

		private const float margen = 0.001f;

		public References references = new References();

		public Config config = new Config();

		[ReadOnlyUI]
		public float combinedCurrentVolumen;

		private float m_initialVolumen;

		private float m_initialScale;

		private float m_initialNonStrechedScale;

		[SerializeField]
		[ReadOnlyUI]
		private float m_initialMass;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentNonStrechedMass;

		public float currentNonStrechedMass => m_currentNonStrechedMass;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_initialScale = GetCurrentScale(out var nonStrechedScale, out var _);
			if (Mathf.Abs(nonStrechedScale - 1f) > 0.001f)
			{
				throw new InvalidOperationException();
			}
			m_initialNonStrechedScale = nonStrechedScale;
			if (config.userCalculedInitialVolumen <= 0f)
			{
				throw new InvalidOperationException();
			}
			if (!references.scaler.IsChildOf(references.nonStrechedParent))
			{
				throw new InvalidOperationException();
			}
			combinedCurrentVolumen = (m_initialVolumen = config.userCalculedInitialVolumen);
			float initialMass = (references.rigid.mass = MaterialDensityMap.MassOf(config.material, combinedCurrentVolumen));
			m_currentNonStrechedMass = (m_initialMass = initialMass);
		}

		public void UpdateMass()
		{
			combinedCurrentVolumen = GetCurrentVolumen(out var nonStrechedScale, out var _);
			float mass = MaterialDensityMap.MassOf(config.material, combinedCurrentVolumen);
			references.rigid.mass = mass;
			float num = nonStrechedScale / m_initialNonStrechedScale;
			m_currentNonStrechedMass = m_initialMass * num;
		}

		private float GetCurrentVolumen(out float nonStrechedScale, out float localScale)
		{
			return GetCurrentScale(out nonStrechedScale, out localScale) * m_initialVolumen / m_initialScale;
		}

		private float GetCurrentScale(out float nonStrechedScale, out float localScale)
		{
			Vector3 localScale2 = references.scaler.localScale;
			Vector3 lossyScale = references.nonStrechedParent.lossyScale;
			localScale = localScale2.x * localScale2.y * localScale2.z;
			nonStrechedScale = lossyScale.x * lossyScale.y * lossyScale.z;
			return nonStrechedScale * localScale;
		}
	}
}
