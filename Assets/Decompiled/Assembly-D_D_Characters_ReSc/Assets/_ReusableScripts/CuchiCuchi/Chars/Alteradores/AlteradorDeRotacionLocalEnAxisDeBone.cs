using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDeRotacionLocalEnAxisDeBone : AlteradorPorcentajeSingle
	{
		private Transform m_bone;

		private Vector3 m_axis;

		private Quaternion m_defLocalRotation;

		[SerializeField]
		protected float m_positiveAngle;

		[SerializeField]
		protected float m_negativeAngle;

		public AlteradorDeRotacionLocalEnAxisDeBone(string name, HolderDeAlteradores holder, Transform bone, AxisPolarizado axis, float positiveAngle, float negativeAngle, Func<float> minValueGetter = null, Func<float> maxValueGetter = null)
			: base(name, holder, minValueGetter, maxValueGetter)
		{
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			m_bone = bone;
			switch (axis)
			{
			case AxisPolarizado.None:
				throw new InvalidOperationException();
			case AxisPolarizado.xPositive:
				m_axis = Vector3.right;
				break;
			case AxisPolarizado.yPositive:
				m_axis = Vector3.up;
				break;
			case AxisPolarizado.zPositive:
				m_axis = Vector3.forward;
				break;
			case AxisPolarizado.xNegative:
				m_axis = -Vector3.right;
				break;
			case AxisPolarizado.yNegative:
				m_axis = -Vector3.up;
				break;
			case AxisPolarizado.zNegative:
				m_axis = -Vector3.forward;
				break;
			default:
				throw new ArgumentOutOfRangeException(axis.ToString());
			}
			m_positiveAngle = Mathf.Abs(positiveAngle);
			m_negativeAngle = Mathf.Abs(negativeAngle);
		}

		public virtual void InvertAxis()
		{
			m_axis = -m_axis;
			float positiveAngle = m_positiveAngle;
			float negativeAngle = m_negativeAngle;
			m_positiveAngle = negativeAngle;
			m_negativeAngle = positiveAngle;
		}

		protected override void ResetToStart()
		{
			ResetValores();
		}

		protected override void OnStart()
		{
			m_defLocalRotation = m_bone.localRotation;
		}

		protected override bool Updating()
		{
			return m_bone != null;
		}

		protected override void ApplyDefault()
		{
			m_bone.localRotation = m_defLocalRotation;
		}

		protected override void ApplyHaciaAbajo(float mod)
		{
			float angle = Mathf.Lerp(0f, 0f - m_negativeAngle, mod);
			m_bone.localRotation = m_defLocalRotation * Quaternion.AngleAxis(angle, m_axis);
		}

		protected override void ApplyHaciaArriba(float mod)
		{
			float angle = Mathf.Lerp(0f, m_positiveAngle, mod);
			m_bone.localRotation = m_defLocalRotation * Quaternion.AngleAxis(angle, m_axis);
		}

		protected override void Applyed()
		{
		}

		protected override void Updated()
		{
		}

		protected sealed override void Apply(float modPolarizado)
		{
		}
	}
}
