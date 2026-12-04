using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDePosicionLocalEnAxisDeBoneV2 : AlteradorPorcentajeSingle
	{
		[SerializeField]
		private DesplazadorLocalDeBone<AlteradorDePosicionLocalEnAxisDeBoneV2> m_desplazador;

		[SerializeField]
		protected Axis m_axis;

		[SerializeField]
		protected float m_positiveDisplacemwent;

		[SerializeField]
		protected float m_negativeDisplacemwent;

		public new object applyOnEveryUpdate { get; set; }

		public bool inverAxisX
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

		public bool inverAxisY
		{
			get
			{
				return m_desplazador.invertirDesplazamintoPolarizadoY;
			}
			set
			{
				m_desplazador.invertirDesplazamintoPolarizadoY = value;
			}
		}

		public bool inverAxisZ
		{
			get
			{
				return m_desplazador.invertirDesplazamintoPolarizadoZ;
			}
			set
			{
				m_desplazador.invertirDesplazamintoPolarizadoZ = value;
			}
		}

		public AlteradorDePosicionLocalEnAxisDeBoneV2(string name, HolderDeAlteradores holder, Transform bone, Axis axis, float positiveDisplacemwent, float negativeDisplacemwent)
			: base(name, holder)
		{
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			m_desplazador = new DesplazadorLocalDeBone<AlteradorDePosicionLocalEnAxisDeBoneV2>(this, bone);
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
