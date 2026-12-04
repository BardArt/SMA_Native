using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDeRotacionLocalEnAxisDeBoneDualV2 : AlteradorDeRotacionLocalEnAxisDeBoneV2
	{
		[SerializeField]
		private RotadorLocalDeBone<AlteradorDeRotacionLocalEnAxisDeBoneDualV2> m_rotadorSeg;

		[SerializeField]
		private AxisPolarizado m_axisSeg;

		public override bool inverAxisX
		{
			get
			{
				return base.inverAxisX;
			}
			set
			{
				RotadorLocalDeBone<AlteradorDeRotacionLocalEnAxisDeBoneDualV2> rotadorSeg = m_rotadorSeg;
				bool invertirRotacionPolarizadaX = (base.inverAxisX = value);
				rotadorSeg.invertirRotacionPolarizadaX = invertirRotacionPolarizadaX;
			}
		}

		public override bool inverAxisY
		{
			get
			{
				return base.inverAxisY;
			}
			set
			{
				RotadorLocalDeBone<AlteradorDeRotacionLocalEnAxisDeBoneDualV2> rotadorSeg = m_rotadorSeg;
				bool invertirRotacionPolarizadaY = (base.inverAxisY = value);
				rotadorSeg.invertirRotacionPolarizadaY = invertirRotacionPolarizadaY;
			}
		}

		public override bool inverAxisZ
		{
			get
			{
				return base.inverAxisZ;
			}
			set
			{
				RotadorLocalDeBone<AlteradorDeRotacionLocalEnAxisDeBoneDualV2> rotadorSeg = m_rotadorSeg;
				bool invertirRotacionPolarizadaZ = (base.inverAxisZ = value);
				rotadorSeg.invertirRotacionPolarizadaZ = invertirRotacionPolarizadaZ;
			}
		}

		public AlteradorDeRotacionLocalEnAxisDeBoneDualV2(string name, HolderDeAlteradores holder, Transform bonePrimario, AxisPolarizado axisPrimario, Transform boneSegundario, AxisPolarizado axisSegundario, float positiveAngle, float negativeAngle, Func<float> minValueGetter = null, Func<float> maxValueGetter = null)
			: base(name, holder, bonePrimario, axisPrimario, positiveAngle, negativeAngle, minValueGetter, maxValueGetter)
		{
			if (boneSegundario == null)
			{
				throw new ArgumentNullException("boneSegundario", "boneSegundario null reference.");
			}
			m_rotadorSeg = new RotadorLocalDeBone<AlteradorDeRotacionLocalEnAxisDeBoneDualV2>(this, boneSegundario);
			if (axisSegundario == AxisPolarizado.None)
			{
				throw new InvalidOperationException();
			}
			m_axisSeg = axisSegundario;
		}

		protected override void ApplyDefault()
		{
			base.ApplyDefault();
			m_rotadorSeg.RotarADefault();
		}

		protected override void Apply(float modPolarizado)
		{
			base.Apply(modPolarizado);
			m_rotadorSeg.Rotar(m_negativeAngle, m_positiveAngle, modPolarizado, m_axisSeg);
		}
	}
}
