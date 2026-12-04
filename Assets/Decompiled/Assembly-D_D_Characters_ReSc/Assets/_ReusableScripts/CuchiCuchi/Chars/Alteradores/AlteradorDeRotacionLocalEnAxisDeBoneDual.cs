using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDeRotacionLocalEnAxisDeBoneDual : AlteradorDeRotacionLocalEnAxisDeBone
	{
		private Transform m_boneSegundario;

		protected Vector3 m_axisSegundario;

		private Quaternion m_defLocalRotationSegundario;

		public AlteradorDeRotacionLocalEnAxisDeBoneDual(string name, HolderDeAlteradores holder, Transform bonePrimario, AxisPolarizado axisPrimario, Transform boneSegundario, AxisPolarizado axisSegundario, float positiveAngle, float negativeAngle, Func<float> minValueGetter = null, Func<float> maxValueGetter = null)
			: base(name, holder, bonePrimario, axisPrimario, positiveAngle, negativeAngle, minValueGetter, maxValueGetter)
		{
			if (boneSegundario == null)
			{
				throw new ArgumentNullException("boneSegundario", "boneSegundario null reference.");
			}
			m_boneSegundario = boneSegundario;
			switch (axisSegundario)
			{
			case AxisPolarizado.None:
				throw new InvalidOperationException();
			case AxisPolarizado.xPositive:
				m_axisSegundario = Vector3.right;
				break;
			case AxisPolarizado.yPositive:
				m_axisSegundario = Vector3.up;
				break;
			case AxisPolarizado.zPositive:
				m_axisSegundario = Vector3.forward;
				break;
			case AxisPolarizado.xNegative:
				m_axisSegundario = -Vector3.right;
				break;
			case AxisPolarizado.yNegative:
				m_axisSegundario = -Vector3.up;
				break;
			case AxisPolarizado.zNegative:
				m_axisSegundario = -Vector3.forward;
				break;
			default:
				throw new ArgumentOutOfRangeException(axisSegundario.ToString());
			}
		}

		public override void InvertAxis()
		{
			base.InvertAxis();
			m_axisSegundario = -m_axisSegundario;
		}

		protected override void OnStart()
		{
			base.OnStart();
			m_defLocalRotationSegundario = m_boneSegundario.localRotation;
		}

		protected override bool Updating()
		{
			if (base.Updating())
			{
				return m_boneSegundario != null;
			}
			return false;
		}

		protected override void ApplyDefault()
		{
			base.ApplyDefault();
			m_boneSegundario.localRotation = m_defLocalRotationSegundario;
		}

		protected override void ApplyHaciaAbajo(float mod)
		{
			base.ApplyHaciaAbajo(mod);
			float angle = Mathf.Lerp(0f, 0f - m_negativeAngle, mod);
			m_boneSegundario.localRotation = m_defLocalRotationSegundario * Quaternion.AngleAxis(angle, m_axisSegundario);
		}

		protected override void ApplyHaciaArriba(float mod)
		{
			base.ApplyHaciaArriba(mod);
			float angle = Mathf.Lerp(0f, m_positiveAngle, mod);
			m_boneSegundario.localRotation = m_defLocalRotationSegundario * Quaternion.AngleAxis(angle, m_axisSegundario);
		}
	}
}
