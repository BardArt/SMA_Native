using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Serializable]
	public class AlteradorDePosicionLocalEnAxisDeBoneMiltipleMasterV2 : AlteradorPorcentajeSingle
	{
		private Axis m_axis;

		private DesplazadorLocalDeBone<AlteradorDePosicionLocalEnAxisDeBoneMiltipleMasterV2> m_master;

		[SerializeField]
		protected float m_positiveDisplacemwent;

		[SerializeField]
		protected float m_negativeDisplacemwent;

		private DesplazadorLocalDeBone<AlteradorDePosicionLocalEnAxisDeBoneMiltipleMasterV2>[] m_slaves;

		public bool inverAxisX
		{
			get
			{
				return m_master.invertirDesplazamintoPolarizadoX;
			}
			set
			{
				m_master.invertirDesplazamintoPolarizadoX = value;
			}
		}

		public bool inverAxisY
		{
			get
			{
				return m_master.invertirDesplazamintoPolarizadoY;
			}
			set
			{
				m_master.invertirDesplazamintoPolarizadoY = value;
			}
		}

		public bool inverAxisZ
		{
			get
			{
				return m_master.invertirDesplazamintoPolarizadoZ;
			}
			set
			{
				m_master.invertirDesplazamintoPolarizadoZ = value;
			}
		}

		public AlteradorDePosicionLocalEnAxisDeBoneMiltipleMasterV2(Transform master, string name, HolderDeAlteradores holder, Axis axis, float positiveDisplacemwent, float negativeDisplacemwent, Func<float> minValueGetter, Func<float> maxValueGetter, params Transform[] slaves)
			: base(name, holder, minValueGetter, maxValueGetter)
		{
			if (axis == Axis.None)
			{
				throw new InvalidOperationException();
			}
			m_axis = axis;
			if (master == null)
			{
				throw new ArgumentNullException("master", "master null reference.");
			}
			if (slaves.Length == 0)
			{
				throw new ArgumentNullException("slaves", "slaves null reference.");
			}
			m_master = new DesplazadorLocalDeBone<AlteradorDePosicionLocalEnAxisDeBoneMiltipleMasterV2>(this, master);
			m_slaves = new DesplazadorLocalDeBone<AlteradorDePosicionLocalEnAxisDeBoneMiltipleMasterV2>[slaves.Length];
			for (int i = 0; i < slaves.Length; i++)
			{
				Transform transform = slaves[i];
				if (!(transform == null))
				{
					m_slaves[i] = new DesplazadorLocalDeBone<AlteradorDePosicionLocalEnAxisDeBoneMiltipleMasterV2>(this, transform);
				}
			}
			m_positiveDisplacemwent = positiveDisplacemwent;
			m_negativeDisplacemwent = negativeDisplacemwent;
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

		protected sealed override void ApplyDefault()
		{
			m_master.DesplazarADefault();
			for (int i = 0; i < m_slaves.Length; i++)
			{
				m_slaves[i].DesplazarADefault();
			}
		}

		protected sealed override void Apply(float modPolarizado)
		{
			Vector3 posicionGlobalInicial = m_master.posicionGlobalInicial;
			m_master.Desplazar(m_negativeDisplacemwent, m_positiveDisplacemwent, modPolarizado, m_axis.Parse());
			Vector3 worldDisplacement = m_master.currentWorldPosition - posicionGlobalInicial;
			MoveSlaves(worldDisplacement);
		}

		private void MoveSlaves(Vector3 worldDisplacement)
		{
			for (int i = 0; i < m_slaves.Length; i++)
			{
				m_slaves[i].DesplazaGlobalmente(worldDisplacement);
			}
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void Updated()
		{
		}

		protected sealed override void ApplyHaciaAbajo(float mod)
		{
		}

		protected sealed override void ApplyHaciaArriba(float mod)
		{
		}
	}
}
