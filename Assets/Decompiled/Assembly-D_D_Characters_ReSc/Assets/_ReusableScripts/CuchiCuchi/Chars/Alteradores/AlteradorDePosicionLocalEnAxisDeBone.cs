using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDePosicionLocalEnAxisDeBone : AlteradorPorcentajeSingle
	{
		private DesplazadorLocalDeTransform<AlteradorDePosicionLocalEnAxisDeBone> m_desplazador;

		protected Axis m_axis;

		protected float m_positiveDisplacemwent;

		protected float m_negativeDisplacemwent;

		public override bool applyOnEveryUpdate
		{
			get
			{
				return base.applyOnEveryUpdate;
			}
			set
			{
				base.applyOnEveryUpdate = value;
				m_desplazador.actualizarPosicionInicialSiLoRequiere = !value;
				m_desplazador.actualizarRotacionInicialSiLoRequiere = !value;
			}
		}

		public AlteradorDePosicionLocalEnAxisDeBone(string name, HolderDeAlteradores holder, Transform bone, Axis axis, float positiveDisplacemwent, float negativeDisplacemwent)
			: base(name, holder)
		{
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			m_desplazador = new DesplazadorLocalDeTransform<AlteradorDePosicionLocalEnAxisDeBone>(this, bone);
			if (axis == Axis.None)
			{
				throw new InvalidOperationException();
			}
			m_axis = axis;
			m_positiveDisplacemwent = Mathf.Abs(positiveDisplacemwent);
			m_negativeDisplacemwent = Mathf.Abs(negativeDisplacemwent);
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
			m_desplazador.DesplazarADefault();
		}

		protected override void Apply(float modPolarizado)
		{
			m_desplazador.Desplazar(m_negativeDisplacemwent, m_positiveDisplacemwent, modPolarizado, m_axis.Parse());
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
