using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas
{
	public abstract class ValorPorGrupoDicc<TGrupo, TValue> : AplicableScriptable, IEnumerable<KeyValuePair<int, TGrupo>>, IEnumerable where TGrupo : GrupoValorPar<TValue>, GrupoSetter, new()
	{
		private static int cantidadDeGrupos;

		private DiccionaryEnum<GrupoQueCompartenValores, TGrupo> m_dicc;

		[NonSerialized]
		private List<TGrupo> m_list;

		[SerializeField]
		private TGrupo m_f;

		[SerializeField]
		private TGrupo m_e;

		[SerializeField]
		private TGrupo m_d;

		[SerializeField]
		private TGrupo m_c;

		[SerializeField]
		private TGrupo m_b;

		[SerializeField]
		private TGrupo m_a;

		[SerializeField]
		private TGrupo m_aPlus;

		public TGrupo this[GrupoQueCompartenValores g]
		{
			get
			{
				InitDicc();
				if (g == GrupoQueCompartenValores.None)
				{
					Debug.LogError("Tratando de obtener grupo de GrupoQueCompartenValores, cuando este es None");
					return null;
				}
				try
				{
					return m_dicc[g];
				}
				catch (Exception ex)
				{
					Debug.LogError("Diccionario no se cargo correctamente, no contiene grupo " + g, this);
					throw ex;
				}
			}
		}

		public TGrupo this[int index]
		{
			get
			{
				InitDicc();
				return m_list[index];
			}
		}

		public TGrupo f => m_f;

		public TGrupo e => m_e;

		public TGrupo d => m_d;

		public TGrupo c => m_c;

		public TGrupo b => m_b;

		public TGrupo a => m_a;

		public TGrupo aPlus => m_aPlus;

		static ValorPorGrupoDicc()
		{
			cantidadDeGrupos = typeof(GrupoQueCompartenValores).GetEnumCount() - 1;
		}

		public int GetCount()
		{
			InitDicc();
			return m_dicc.Count;
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				text = "Actualizar Items"
			};
		}

		protected sealed override void OnAplicar1()
		{
			ActualizarDatos();
		}

		public void ActualizarDatos()
		{
			m_list = null;
			m_dicc = null;
			m_f.Set(GrupoQueCompartenValores.f);
			m_e.Set(GrupoQueCompartenValores.e);
			m_d.Set(GrupoQueCompartenValores.d);
			m_c.Set(GrupoQueCompartenValores.c);
			m_b.Set(GrupoQueCompartenValores.b);
			m_a.Set(GrupoQueCompartenValores.a);
			m_aPlus.Set(GrupoQueCompartenValores.aPlus);
		}

		private void InitDicc()
		{
			if (m_dicc == null || m_dicc.Count != cantidadDeGrupos)
			{
				OnAplicar1();
				m_dicc = new DiccionaryEnum<GrupoQueCompartenValores, TGrupo>((GrupoQueCompartenValores g) => (int)g);
				m_dicc.Add(GrupoQueCompartenValores.f, f);
				m_dicc.Add(GrupoQueCompartenValores.e, e);
				m_dicc.Add(GrupoQueCompartenValores.d, d);
				m_dicc.Add(GrupoQueCompartenValores.c, c);
				m_dicc.Add(GrupoQueCompartenValores.b, b);
				m_dicc.Add(GrupoQueCompartenValores.a, a);
				m_dicc.Add(GrupoQueCompartenValores.aPlus, aPlus);
				m_list = new List<TGrupo>(m_dicc.Values);
				OnDiccIniciado();
			}
		}

		protected virtual void OnDiccIniciado()
		{
		}

		public ICollection<TGrupo> ObtenerGrupos()
		{
			InitDicc();
			return m_dicc.Values;
		}

		public IEnumerator<KeyValuePair<int, TGrupo>> GetEnumerator()
		{
			InitDicc();
			return ((IEnumerable<KeyValuePair<int, TGrupo>>)m_dicc).GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			InitDicc();
			return ((IEnumerable<KeyValuePair<int, TGrupo>>)m_dicc).GetEnumerator();
		}
	}
}
