using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDeScalaDeBoneDual : AlteradorDeScalaDeBone
	{
		private ScaladorLocalDeBone<AlteradorDeScalaDeBoneDual> m_scalador2;

		protected Vector3 m_modificadoresParaSegundario;

		public AlteradorDeScalaDeBoneDual(string name, HolderDeAlteradores holder, Transform bone, Transform bone2, Vector3 minima, Vector3 maxima, Vector3 modificadoresParaSegundario)
			: base(name, holder, bone, minima, maxima)
		{
			if (bone2 != null)
			{
				m_scalador2 = new ScaladorLocalDeBone<AlteradorDeScalaDeBoneDual>(this, bone2);
			}
			m_modificadoresParaSegundario = modificadoresParaSegundario;
		}

		protected sealed override void ApplyDefault()
		{
			base.ApplyDefault();
			m_scalador2?.ScalarADefault();
		}

		protected sealed override void Apply(float modPolarizado)
		{
			base.Apply(modPolarizado);
			m_scalador2?.Scalar(m_minima, m_maxima, modPolarizado, m_modificadoresParaSegundario);
		}
	}
}
