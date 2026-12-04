using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDePosicionLocalDeBone : AlteradorPorcentajeTriple
	{
		private DesplazadorLocalDeTransform<AlteradorDePosicionLocalDeBone> m_desplazador;

		protected Vector3 m_positiveDisplacemwent;

		protected Vector3 m_negativeDisplacemwent;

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

		public virtual bool invertirX
		{
			get
			{
				return m_desplazador.invertirDesplazamintoPolarizadoX;
			}
			set
			{
				m_desplazador.invertirDesplazamintoPolarizadoX = value;
			}
		}

		public AlteradorDePosicionLocalDeBone(string name, HolderDeAlteradores holder, Transform bone, Vector3 positiveDisplacemwent, Vector3 negativeDisplacemwent)
			: base(name, holder)
		{
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			m_desplazador = new DesplazadorLocalDeTransform<AlteradorDePosicionLocalDeBone>(this, bone);
			m_positiveDisplacemwent = positiveDisplacemwent;
			m_negativeDisplacemwent = negativeDisplacemwent;
		}

		public override string GetLabelDeValorIndex(int index)
		{
			return index switch
			{
				0 => "x", 
				1 => "y", 
				2 => "z", 
				_ => index.ToString(), 
			};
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

		protected override void ApplyDefault()
		{
			m_desplazador.DesplazarADefault();
		}

		protected override void Apply(float aModPolarizado, float bModPolarizado, float cModPolarizado)
		{
			m_desplazador.Desplazar(m_negativeDisplacemwent, m_positiveDisplacemwent, aModPolarizado, bModPolarizado, cModPolarizado);
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void Updated()
		{
		}
	}
}
