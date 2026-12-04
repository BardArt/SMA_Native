using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Genetica.Mapas.Abstracts;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.Genetica.Mapas
{
	[CreateAssetMenu(fileName = "PiscinaDeGenesDeSujetosIdentificables", menuName = "Objetos/Genetica/Piscina De Genes De Sujeto sIdentificables")]
	public class PiscinaDeGenesDeSujetosIdentificables : PiscinaDeGenesDeSujetos<ISujetoIdentificable>
	{
		[Serializable]
		public class GruposV2Addicionable : GruposV2
		{
			public void Add(ISujetoIdentificable cabezaDeGrupo, Grupo grupo)
			{
				((IResultadoDeGruposAdder<ISujetoIdentificable>)this).Add(cabezaDeGrupo, grupo);
			}
		}

		[Serializable]
		public class GruposV2 : ResultadoDeGrupos<ISujetoIdentificable>
		{
			[Serializable]
			public class GrupoSerializable
			{
				public UnityEngine.Object main;

				public List<UnityEngine.Object> gemelos;

				public void Load(Grupo other)
				{
					main = other.main as UnityEngine.Object;
					gemelos = other.gemelos.Cast<UnityEngine.Object>().ToList();
				}
			}

			[SerializeField]
			private List<GrupoSerializable> m_debugGrupos = new List<GrupoSerializable>();

			public void LoadGruposDebug()
			{
			}
		}

		[Obsolete("", true)]
		public class Grupos : IGruposEditables
		{
			[SerializeField]
			[ReadOnlyUI]
			private List<Grupo> m_grupos = new List<Grupo>();

			public IReadOnlyList<Grupo> grupos => m_grupos;

			List<Grupo> IGruposEditables.m_grupos
			{
				get
				{
					return m_grupos;
				}
				set
				{
					m_grupos = value;
				}
			}
		}

		[Obsolete("", true)]
		private interface IGruposEditables
		{
			List<Grupo> m_grupos { get; set; }
		}

		[Obsolete("", true)]
		public class Grupo
		{
			[ConstraintType(typeof(ISujetoIdentificable))]
			[SerializeField]
			private UnityEngine.Object m_principal;

			[SerializeField]
			[ConstraintType(typeof(ISujetoIdentificable))]
			private List<UnityEngine.Object> gemelos = new List<UnityEngine.Object>();

			public ISujetoIdentificable principal
			{
				get
				{
					return m_principal as ISujetoIdentificable;
				}
				private set
				{
					m_principal = value as UnityEngine.Object;
				}
			}

			public Grupo(ISujetoIdentificable prin, IList<ISujetoIdentificable> gems)
			{
				principal = prin;
				for (int i = 0; i < gems.Count; i++)
				{
					gemelos.Add((UnityEngine.Object)gems[i]);
				}
			}

			public bool Contiene(ISujetoIdentificable sujeto)
			{
				UnityEngine.Object obj = sujeto as UnityEngine.Object;
				if (m_principal == obj)
				{
					return true;
				}
				return gemelos.Contains(obj);
			}

			public void LoadGemelosA(ICollection<ISujetoIdentificable> resultado)
			{
				for (int i = 0; i < gemelos.Count; i++)
				{
					resultado.Add((ISujetoIdentificable)gemelos[i]);
				}
			}

			public void AddRange(ICollection<ISujetoIdentificable> toAdd)
			{
				foreach (UnityEngine.Object item in toAdd)
				{
					if (!gemelos.Contains(item))
					{
						gemelos.Add(item);
					}
				}
			}
		}

		[SerializeField]
		[ConstraintType(typeof(ISujetoIdentificable), true)]
		private List<UnityEngine.Object> m_sujetos = new List<UnityEngine.Object>();

		[SerializeField]
		private GruposV2 m_GruposV2 = new GruposV2();

		[Obsolete("", true)]
		private Grupos m_Grupos = new Grupos();

		public IReadOnlyList<UnityEngine.Object> sujetos => m_sujetos;

		public override int Count => m_sujetos.Count;

		public GruposV2 gruposV2 => m_GruposV2;

		[Obsolete("", true)]
		private IGruposEditables m_grupos => m_Grupos;

		[Obsolete("", true)]
		public Grupos grupos => m_Grupos;

		public override int CountGrupos => m_GruposV2.Count;

		public override void LoadSujetosALista(IList<ISujeto> result)
		{
			for (int i = 0; i < m_sujetos.Count; i++)
			{
				if (m_sujetos[i] is ISujetoIdentificable item)
				{
					result.Add(item);
				}
			}
		}

		public override void AddSujetos(IList<ISujeto> sus)
		{
			for (int i = 0; i < sus.Count; i++)
			{
				AddSujeto(sus[i] as ISujetoIdentificable);
			}
		}

		public override void LoadSujetosAListaT(IList<ISujetoIdentificable> result)
		{
			for (int i = 0; i < m_sujetos.Count; i++)
			{
				if (m_sujetos[i] is ISujetoIdentificable item)
				{
					result.Add(item);
				}
			}
		}

		public override void LoadSujetosAListaT_Instantiated(IList<ISujetoIdentificable> result)
		{
			LoadSujetosAListaT(result);
			for (int i = 0; i < result.Count; i++)
			{
				result[i] = UnityEngine.Object.Instantiate(result[i] as UnityEngine.Object) as ISujetoIdentificable;
			}
		}

		protected override void DestruirSujetos()
		{
			foreach (UnityEngine.Object sujeto in m_sujetos)
			{
				(sujeto as ISujetoIdentificable).Destruir();
			}
			ClearSujetos();
		}

		public override void ClearSujetos()
		{
			m_sujetos.Clear();
		}

		public override void RemoverSujeto(ISujetoIdentificable sub)
		{
			UnityEngine.Object obj = sub as UnityEngine.Object;
			if (obj == null)
			{
				throw new ArgumentNullException("ob", "ob null reference.");
			}
			m_sujetos.Remove(obj);
		}

		public override void AddSujeto(ISujetoIdentificable sub)
		{
			UnityEngine.Object obj = sub as UnityEngine.Object;
			if (obj == null)
			{
				throw new ArgumentNullException("ob", "ob null reference.");
			}
			m_sujetos.Add(obj);
		}

		public void Clear()
		{
			m_sujetos.Clear();
		}

		public int IndexOf(ISujetoIdentificable item)
		{
			UnityEngine.Object obj = item as UnityEngine.Object;
			if (obj == null)
			{
				throw new ArgumentNullException("ob", "ob null reference.");
			}
			return m_sujetos.IndexOf(obj);
		}

		public override void AddSujetosT(IList<ISujetoIdentificable> sus)
		{
			for (int i = 0; i < sus.Count; i++)
			{
				AddSujeto(sus[i]);
			}
		}

		public override void AddGrupos(IGruposDeSujetos grupos)
		{
			foreach (UnityEngine.Object sujeto in m_sujetos)
			{
				if (!grupos.Contains(sujeto as ISujetoIdentificable))
				{
					Debug.LogError("GrupoDeSujetos no esta bien fabricado, no existe mapa " + (sujeto as ISujetoIdentificable).sujetoID.ToString(), sujeto);
				}
			}
			m_GruposV2.Load(grupos);
		}

		public override IGruposDeSujetos ObtenerGruposDeSujetos()
		{
			return m_GruposV2;
		}

		public override void ClearGrupos()
		{
			m_GruposV2.Clear();
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Mostrar Grupos",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			m_GruposV2.LoadGruposDebug();
		}
	}
}
