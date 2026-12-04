using System;
using Assets.SystemasConstraints.FollowRotationConstraints.Implementation.Constraints;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Controladores
{
	public sealed class ControlladorDeRotacionDeNalgas : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			[Range(0f, 1f)]
			public float minRotationW = 0.0333f;

			[Range(0f, 1f)]
			public float maxRotationW = 0.266f;

			[Range(0f, 0.99f)]
			public float scaleToMinRotationW = 0.5f;

			[Range(1.01f, 3f)]
			public float scaleToMaxRotationW = 2f;
		}

		[Range(0f, 1f)]
		public float weight = 1f;

		[SerializeField]
		public bool flagToUpdate;

		[SerializeField]
		private bool m_constantUpdate;

		public ModificableDeFloat modificableDeWeightR = new ModificableDeFloat(1f);

		public ModificableDeFloat modificableDeWeightL = new ModificableDeFloat(1f);

		private FemaleChar m_char;

		[ReadOnlyUI]
		[SerializeField]
		private FollowRotationMianUserForSkeleton m_R;

		[ReadOnlyUI]
		[SerializeField]
		private FollowRotationMianUserForSkeleton m_L;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_ScalerR;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_ScalerL;

		[ReadOnlyUI]
		[SerializeField]
		private float m_initialRotationW;

		public Vector3 scalaDeNalgaInfluencia = new Vector3(0.001f, 0.01f, 1f);

		public Config config = new Config();

		private Vector3 m_lastNalgaScaleL;

		private Vector3 m_lastNalgaScaleR;

		public override int updateEvent1Index => 51;

		protected override void AwakeUnityEvent()
		{
			if (!Application.isEditor)
			{
				m_constantUpdate = false;
			}
			base.AwakeUnityEvent();
			m_char = this.GetComponentEnRoot<FemaleChar>();
			if (m_char == null)
			{
				throw new ArgumentNullException("m_char", "m_char null reference.");
			}
			if (m_char.isStared)
			{
				throw new InvalidOperationException();
			}
			m_char.stared += M_char_stared;
		}

		private void M_char_stared(object obj)
		{
			m_ScalerR = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso("SCALERGlute_R", m_char.bodyAnimator);
			m_ScalerL = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso("SCALERGlute_L", m_char.bodyAnimator);
			if (m_ScalerR == null)
			{
				throw new ArgumentNullException("m_ScalerR", "m_ScalerR null reference.");
			}
			if (m_ScalerL == null)
			{
				throw new ArgumentNullException("m_ScalerL", "m_ScalerL null reference.");
			}
			m_initialRotationW = (config.minRotationW + config.maxRotationW) / 2f;
			m_R = m_char.glutenConstraints.glutenControlR;
			m_L = m_char.glutenConstraints.glutenControlL;
			if (m_R != null && m_L != null)
			{
				if (!Mathf.Approximately(m_L.weight, m_R.weight))
				{
					throw new NotSupportedException("Los weight deben ser similares");
				}
				m_initialRotationW = m_R.weight;
			}
		}

		public override void OnUpdateEvent1()
		{
			Vector3 localScale = m_ScalerL.localScale;
			Vector3 localScale2 = m_ScalerR.localScale;
			bool flag = !ExtendedMonoBehaviour.AlmostEqual(localScale, m_lastNalgaScaleL);
			bool flag2 = !ExtendedMonoBehaviour.AlmostEqual(localScale2, m_lastNalgaScaleR);
			if (!flagToUpdate && !m_constantUpdate && !flag && !flag2)
			{
				return;
			}
			Vector3 normalized = scalaDeNalgaInfluencia.normalized;
			if (flagToUpdate || m_constantUpdate || flag)
			{
				m_lastNalgaScaleL = localScale;
				float magnitude = Vector3.Scale(localScale, normalized).magnitude;
				float t = MathfExtension.InverseLerpConMedio(config.scaleToMinRotationW, 1f, config.scaleToMaxRotationW, magnitude);
				float num = MathfExtension.LerpConMedio(config.minRotationW, m_initialRotationW, config.maxRotationW, t);
				float num2 = modificableDeWeightL.ModificarValor(weight);
				if (m_L != null)
				{
					m_L.weight = num * num2;
					m_L.flagUpdateConfig = true;
				}
			}
			if (flagToUpdate || m_constantUpdate || flag2)
			{
				m_lastNalgaScaleR = localScale2;
				float magnitude2 = Vector3.Scale(localScale2, normalized).magnitude;
				float t2 = MathfExtension.InverseLerpConMedio(config.scaleToMinRotationW, 1f, config.scaleToMaxRotationW, magnitude2);
				float num3 = MathfExtension.LerpConMedio(config.minRotationW, m_initialRotationW, config.maxRotationW, t2);
				float num4 = modificableDeWeightR.ModificarValor(weight);
				if (m_R != null)
				{
					m_R.weight = num3 * num4;
					m_R.flagUpdateConfig = true;
				}
			}
			flagToUpdate = false;
		}
	}
}
