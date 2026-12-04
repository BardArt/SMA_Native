using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDePosicionLocalEnDosAxisDeBone : AlteradorPorcentajeDoble
	{
		private DesplazadorLocalDeTransform<AlteradorDePosicionLocalEnDosAxisDeBone> m_desplazador;

		protected Axis m_axisA;

		protected Axis m_axisB;

		private Vector3 m_defLocalPosition;

		protected float m_positiveDisplaA;

		protected float m_negativeDisplaA;

		protected float m_positiveDisplaB;

		protected float m_negativeDisplaB;

		public AlteradorDePosicionLocalEnDosAxisDeBone(string name, HolderDeAlteradores holder, Transform bone, Axis axisA, Axis axisB, float positiveDisplaA, float negativeDisplaA, float positiveDisplaB, float negativeDisplaB)
			: base(name, holder)
		{
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			if (axisA == Axis.None)
			{
				throw new InvalidOperationException();
			}
			if (axisB == Axis.None)
			{
				throw new InvalidOperationException();
			}
			if (axisA == axisB)
			{
				throw new InvalidOperationException();
			}
			m_desplazador = new DesplazadorLocalDeTransform<AlteradorDePosicionLocalEnDosAxisDeBone>(this, bone);
			m_axisA = axisA;
			m_axisB = axisB;
			m_positiveDisplaA = Mathf.Abs(positiveDisplaA);
			m_negativeDisplaA = Mathf.Abs(negativeDisplaA);
			m_positiveDisplaB = Mathf.Abs(positiveDisplaB);
			m_negativeDisplaB = Mathf.Abs(negativeDisplaB);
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

		protected sealed override void ApplyDefault()
		{
			m_desplazador.DesplazarADefault();
		}

		protected sealed override void Apply(float aModPolarizado, float bModPolarizado)
		{
			m_desplazador.Desplazar(m_negativeDisplaA, m_positiveDisplaA, aModPolarizado, m_axisA.Parse(), m_negativeDisplaB, m_positiveDisplaB, bModPolarizado, m_axisB.Parse());
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void Updated()
		{
		}
	}
}
