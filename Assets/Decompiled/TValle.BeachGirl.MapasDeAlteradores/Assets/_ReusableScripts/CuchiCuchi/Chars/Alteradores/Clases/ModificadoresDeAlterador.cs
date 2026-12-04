using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Alteradores.Runtime.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases
{
	[Serializable]
	public class ModificadoresDeAlterador
	{
		public string alteradorName;

		public int indexCount;

		public int indexMaxCount;

		public bool sensible;

		public bool volatil;

		public int index;

		public float[] modificadores;

		[Range(0f, 1f)]
		public float symetria = 0.666f;

		[SerializeField]
		[ReadOnlyUI]
		private float[] m_initials;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_initialsLoaded;

		public bool defaultsLoaded => m_initialsLoaded;

		public IReadOnlyList<float> initials => m_initials;

		public bool TryApply(IConjuntoDeAlteraciones alteradores, MapaDeValoresDeAlteradoresBase mapa)
		{
			if (!alteradores.isStared)
			{
				throw new InvalidOperationException("muy pronto");
			}
			Alterador alterador = alteradores.Obtener(alteradorName);
			return TryApply(alterador, mapa);
		}

		public void InitDefaults(Alterador alterador)
		{
			if (m_initials == null || m_initials.Length != alterador.cantidadDeModificadores)
			{
				m_initials = new float[alterador.cantidadDeModificadores];
			}
			alterador.LoadDefaultModificar(m_initials);
			m_initialsLoaded = true;
		}

		public bool TryApply(Alterador alterador, MapaDeValoresDeAlteradoresBase mapa, bool ignorarModificacion = false)
		{
			if (alterador == null)
			{
				return false;
			}
			if (!m_initialsLoaded)
			{
				InitDefaults(alterador);
			}
			if (alterador.cantidadDeModificadores > m_initials.Length)
			{
				Array.Resize(ref m_initials, alterador.cantidadDeModificadores);
			}
			alterador.LoadDefaultModificar(m_initials);
			if (alterador.cantidadDeModificadores > modificadores.Length)
			{
				Array.Resize(ref modificadores, alterador.cantidadDeModificadores);
				alterador.LoadDefaultModificar(modificadores, modificadores.Length, alterador.cantidadDeModificadores);
			}
			if (!ignorarModificacion)
			{
				alterador.Modificar(modificadores);
			}
			return true;
		}

		public void FixSymetria(ModificadoresDeAlterador otro, float mod = 1f)
		{
			if (otro != null)
			{
				int num = Mathf.Min(modificadores.Length, otro.modificadores.Length);
				float num2 = symetria * mod;
				float num3 = 0.1f;
				if (sensible)
				{
					num2 = Mathf.Lerp(num2, 1f, 0.5f);
					num3 /= 2f;
				}
				for (int i = 0; i < num; i++)
				{
					modificadores[i] = Mathf.Lerp(modificadores[i], otro.modificadores[i], num2.Random(num3));
				}
			}
		}

		[Obsolete("", true)]
		public void LoadInitials(Alterador alterador)
		{
		}

		public void CopiarDesde(ModificadoresDeAlterador otro, float randomRangeMod)
		{
			indexCount = otro.indexCount;
			indexMaxCount = otro.indexMaxCount;
			sensible = otro.sensible;
			volatil = otro.volatil;
			alteradorName = otro.alteradorName;
			index = otro.index;
			symetria = otro.symetria;
			modificadores = new float[otro.modificadores.Length];
			for (int i = 0; i < modificadores.Length; i++)
			{
				modificadores[i] = otro.modificadores[i].Random01Lerp(randomRangeMod);
			}
			if (otro.m_initials != null)
			{
				m_initials = new float[otro.m_initials.Length];
				for (int j = 0; j < m_initials.Length; j++)
				{
					m_initials[j] = otro.m_initials[j];
				}
			}
			m_initialsLoaded = otro.m_initialsLoaded;
		}

		public ModificadoresDeAlterador Copia()
		{
			ModificadoresDeAlterador modificadoresDeAlterador = new ModificadoresDeAlterador();
			modificadoresDeAlterador.CopiarDesde(this, 0f);
			return modificadoresDeAlterador;
		}

		public bool IgualA(ModificadoresDeAlterador other)
		{
			if (alteradorName != other.alteradorName)
			{
				return false;
			}
			if (sensible != other.sensible)
			{
				return false;
			}
			if (volatil != other.volatil)
			{
				return false;
			}
			if (!Mathf.Approximately(symetria, other.symetria))
			{
				return false;
			}
			if (modificadores.Length != other.modificadores.Length)
			{
				return false;
			}
			for (int i = 0; i < modificadores.Length; i++)
			{
				if (!Mathf.Approximately(modificadores[i], other.modificadores[i]))
				{
					return false;
				}
			}
			return true;
		}

		public float SimilitudDeModificadores(ModificadoresDeAlterador otherModDeAlter)
		{
			float num = Mathf.Max(modificadores.Length, otherModDeAlter.modificadores.Length);
			if (num == 0f)
			{
				return 1f;
			}
			float num2 = Mathf.Max(modificadores.Length, otherModDeAlter.modificadores.Length);
			float num3 = 0f;
			for (int i = 0; (float)i < num2; i++)
			{
				float num4 = modificadores[i];
				float num5 = otherModDeAlter.modificadores[i];
				num3 += 1f - Mathf.Clamp01(Mathf.Abs(num4 - num5));
			}
			return num3 / num;
		}
	}
}
