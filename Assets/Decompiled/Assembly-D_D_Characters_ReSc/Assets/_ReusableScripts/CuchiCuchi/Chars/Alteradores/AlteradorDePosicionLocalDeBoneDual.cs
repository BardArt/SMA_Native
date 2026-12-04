using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDePosicionLocalDeBoneDual : AlteradorDePosicionLocalDeBone
	{
		private DesplazadorLocalDeTransform<AlteradorDePosicionLocalDeBoneDual> m_desplazadorSeg;

		public override bool applyOnEveryUpdate
		{
			get
			{
				return base.applyOnEveryUpdate;
			}
			set
			{
				base.applyOnEveryUpdate = value;
				m_desplazadorSeg.actualizarPosicionInicialSiLoRequiere = !value;
				m_desplazadorSeg.actualizarRotacionInicialSiLoRequiere = !value;
			}
		}

		public sealed override bool invertirX
		{
			get
			{
				if (base.invertirX)
				{
					return m_desplazadorSeg.invertirDesplazamintoPolarizadoX;
				}
				return false;
			}
			set
			{
				base.invertirX = value;
				m_desplazadorSeg.invertirDesplazamintoPolarizadoX = value;
			}
		}

		public AlteradorDePosicionLocalDeBoneDual(string name, HolderDeAlteradores holder, Transform bone, Transform boneSeg, Vector3 positiveDisplacemwent, Vector3 negativeDisplacemwent)
			: base(name, holder, bone, positiveDisplacemwent, negativeDisplacemwent)
		{
			if (boneSeg == null)
			{
				throw new ArgumentNullException("boneSeg", "boneSeg null reference.");
			}
			m_desplazadorSeg = new DesplazadorLocalDeTransform<AlteradorDePosicionLocalDeBoneDual>(this, boneSeg);
		}

		protected sealed override void ApplyDefault()
		{
			base.ApplyDefault();
			m_desplazadorSeg.DesplazarADefault();
		}

		protected sealed override void Apply(float aModPolarizado, float bModPolarizado, float cModPolarizado)
		{
			base.Apply(aModPolarizado, bModPolarizado, cModPolarizado);
			m_desplazadorSeg.Desplazar(m_negativeDisplacemwent, m_positiveDisplacemwent, aModPolarizado, bModPolarizado, cModPolarizado);
		}
	}
}
