using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDePosicionLocalEnAxisDeBoneDual : AlteradorDePosicionLocalEnAxisDeBone
	{
		private DesplazadorLocalDeTransform<AlteradorDePosicionLocalEnAxisDeBoneDual> m_desplazadorSeg;

		public AlteradorDePosicionLocalEnAxisDeBoneDual(string name, HolderDeAlteradores holder, Transform bone, Transform boneSegundario, Axis axis, float positiveDisplacemwent, float negativeDisplacemwent)
			: base(name, holder, bone, axis, positiveDisplacemwent, negativeDisplacemwent)
		{
			if (boneSegundario == null)
			{
				throw new ArgumentNullException("boneSegundario", "boneSegundario null reference.");
			}
			m_desplazadorSeg = new DesplazadorLocalDeTransform<AlteradorDePosicionLocalEnAxisDeBoneDual>(this, boneSegundario);
		}

		protected sealed override void ApplyDefault()
		{
			base.ApplyDefault();
			m_desplazadorSeg.DesplazarADefault();
		}

		protected sealed override void Apply(float modPolarizado)
		{
			base.Apply(modPolarizado);
			m_desplazadorSeg.Desplazar(m_negativeDisplacemwent, m_positiveDisplacemwent, modPolarizado, m_axis.Parse());
		}
	}
}
