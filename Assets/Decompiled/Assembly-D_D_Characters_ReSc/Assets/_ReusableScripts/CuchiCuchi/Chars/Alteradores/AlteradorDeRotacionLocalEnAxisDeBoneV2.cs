using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDeRotacionLocalEnAxisDeBoneV2 : AlteradorPorcentajeSingle
	{
		[SerializeField]
		private RotadorLocalDeBone<AlteradorDeRotacionLocalEnAxisDeBoneV2> m_rotador;

		[SerializeField]
		private AxisPolarizado m_axis;

		[SerializeField]
		protected float m_positiveAngle;

		[SerializeField]
		protected float m_negativeAngle;

		public virtual bool inverAxisX
		{
			get
			{
				return m_rotador.invertirRotacionPolarizadaX;
			}
			set
			{
				m_rotador.invertirRotacionPolarizadaX = value;
			}
		}

		public virtual bool inverAxisY
		{
			get
			{
				return m_rotador.invertirRotacionPolarizadaY;
			}
			set
			{
				m_rotador.invertirRotacionPolarizadaY = value;
			}
		}

		public virtual bool inverAxisZ
		{
			get
			{
				return m_rotador.invertirRotacionPolarizadaZ;
			}
			set
			{
				m_rotador.invertirRotacionPolarizadaZ = value;
			}
		}

		public AlteradorDeRotacionLocalEnAxisDeBoneV2(string name, HolderDeAlteradores holder, Transform bone, AxisPolarizado axis, float positiveAngle, float negativeAngle, Func<float> minValueGetter = null, Func<float> maxValueGetter = null)
			: base(name, holder, minValueGetter, maxValueGetter)
		{
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			m_rotador = new RotadorLocalDeBone<AlteradorDeRotacionLocalEnAxisDeBoneV2>(this, bone);
			if (axis == AxisPolarizado.None)
			{
				throw new InvalidOperationException();
			}
			m_axis = axis;
			m_positiveAngle = positiveAngle;
			m_negativeAngle = negativeAngle;
		}

		public virtual void InverAngles()
		{
			float positiveAngle = m_positiveAngle;
			float negativeAngle = m_negativeAngle;
			m_positiveAngle = negativeAngle;
			m_negativeAngle = positiveAngle;
		}

		protected sealed override void OnStart()
		{
		}

		protected override void ResetToStart()
		{
			ResetValores();
		}

		protected sealed override bool Updating()
		{
			return true;
		}

		protected override void ApplyDefault()
		{
			m_rotador.RotarADefault();
		}

		protected override void Apply(float modPolarizado)
		{
			m_rotador.Rotar(m_negativeAngle, m_positiveAngle, modPolarizado, m_axis);
		}

		protected sealed override void ApplyHaciaAbajo(float mod)
		{
		}

		protected sealed override void ApplyHaciaArriba(float mod)
		{
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void Updated()
		{
		}
	}
}
