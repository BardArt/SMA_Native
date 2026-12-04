using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Alteradores
{
	[Serializable]
	public class AlteradorDeScalaDeBoneDualDeParte : AlteradorDeScalaDeBoneDeParte
	{
		protected Vector3 m_modificadoresParaSegundario;

		private ScaladorLocalDeBone<AlteradorDeScalaDeBoneDualDeParte> m_scalador2;

		public AlteradorDeScalaDeBoneDualDeParte(string name, HolderDeAlteradores holder, Transform bone, Muscle musculo, float musculoMod, Vector3 minima, Vector3 maxima, Transform boneSeg, Vector3 modificadoresParaSegundario)
			: base(name, holder, bone, musculo, musculoMod, minima, maxima)
		{
			if (boneSeg == null)
			{
				throw new ArgumentNullException("boneSeg", "boneSeg null reference.");
			}
			m_modificadoresParaSegundario = modificadoresParaSegundario;
			m_scalador2 = new ScaladorLocalDeBone<AlteradorDeScalaDeBoneDualDeParte>(this, boneSeg);
		}

		protected sealed override void ApplyDefault()
		{
			base.ApplyDefault();
			m_scalador2.ScalarADefault();
		}

		protected sealed override void Apply(float modPolarizado)
		{
			base.Apply(modPolarizado);
			m_scalador2.Scalar(m_minima, m_maxima, modPolarizado, m_modificadoresParaSegundario);
		}
	}
}
