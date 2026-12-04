using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDeScalaDeBone : AlteradorPorcentajeSingle
	{
		[SerializeField]
		protected Vector3 m_minima;

		[SerializeField]
		protected Vector3 m_maxima;

		private ScaladorLocalDeBone<AlteradorDeScalaDeBone> m_scalador;

		public sealed override bool applyAtStart => false;

		public virtual bool ignorarScalaDeParent
		{
			get
			{
				return m_scalador.ignorarScalaDeParent;
			}
			set
			{
				m_scalador.ignorarScalaDeParent = value;
			}
		}

		public AlteradorDeScalaDeBone(string name, HolderDeAlteradores holder, Transform bone, Vector3 minima, Vector3 maxima)
			: base(name, holder)
		{
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			m_minima = minima;
			m_maxima = maxima;
			m_scalador = new ScaladorLocalDeBone<AlteradorDeScalaDeBone>(this, bone);
		}

		protected override void ResetToStart()
		{
			ResetValores();
		}

		protected sealed override void OnStart()
		{
		}

		protected sealed override bool Updating()
		{
			return true;
		}

		protected sealed override void Updated()
		{
		}

		protected override void ApplyDefault()
		{
			m_scalador.ScalarADefault();
		}

		protected override void Apply(float modPolarizado)
		{
			m_scalador.Scalar(m_minima, m_maxima, modPolarizado);
		}

		protected sealed override void ApplyHaciaAbajo(float mod)
		{
		}

		protected sealed override void ApplyHaciaArriba(float mod)
		{
		}

		protected override void Applyed()
		{
		}
	}
}
