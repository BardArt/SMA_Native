using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Genetica.Runtime.NPCs.Abstracts.Interfaces;
using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.Genetica.Mapas;
using Assets._ReusableScripts.Genetica.Mapas.Abstracts;
using Assets._ReusableScripts.Genetica.NPCs.Mapas;
using Assets._ReusableScripts.NPCs;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.Genetica.NPCs
{
	public class PiscinaDeNpcsManager : AplicableCustomMonobehaviour, IPiscinaDeSujetosNPCs<ISujetoIdentificableNpc, ISujetoIdentificable>, IPiscinaManager, IPiscinaManagerBase, IPiscinaManagerNivelable, IPiscinaManagerDeSujetosBase<ISujetoIdentificableNpc>
	{
		[Serializable]
		public class Grupos : IClearable
		{
			[Serializable]
			public class Grupo
			{
				public UnityEngine.Object main;

				public List<UnityEngine.Object> gemelosEnApariencia = new List<UnityEngine.Object>();
			}

			private Dictionary<ISujetoIdentificableNpc, Grupo> m_gruposDic = new Dictionary<ISujetoIdentificableNpc, Grupo>();

			[ReadOnlyUI]
			[SerializeField]
			private List<Grupo> m_grupos = new List<Grupo>();

			private List<ISujetoIdentificableNpc> m_sujetosTemp = new List<ISujetoIdentificableNpc>();

			public Grupo this[ISujetoIdentificableNpc sujeto] => m_gruposDic[sujeto];

			public IReadOnlyList<Grupo> grupos => m_grupos;

			public void Load(PiscinaDeNpcsManager mana, IGruposDeSujetos gemelosDeApariencia)
			{
				try
				{
					mana.ObtenerTodosLosSujetos(m_sujetosTemp);
					foreach (IGrupoDeSujetos gemelosEnAparienciaPar in gemelosDeApariencia.grupos)
					{
						UnityEngine.Object obj = m_sujetosTemp.FirstOrDefault((ISujetoIdentificableNpc s) => s.aparienciaFisica == gemelosEnAparienciaPar.main) as UnityEngine.Object;
						if (obj == null)
						{
							Debug.Log("No se pudo generarGrupos. no se encontro main mapa", gemelosEnAparienciaPar.main as UnityEngine.Object);
							continue;
						}
						Grupo grupo = new Grupo();
						grupo.main = obj;
						grupo.gemelosEnApariencia = new List<UnityEngine.Object>();
						foreach (ISujeto gemeloApariencia in gemelosEnAparienciaPar.gemelos)
						{
							UnityEngine.Object obj2 = m_sujetosTemp.FirstOrDefault((ISujetoIdentificableNpc s) => s.aparienciaFisica == gemeloApariencia) as UnityEngine.Object;
							if (obj2 == null)
							{
								Debug.Log("No se pudo generarGrupos. no se encontro mapa gemelo", gemeloApariencia as UnityEngine.Object);
							}
							else
							{
								grupo.gemelosEnApariencia.Add(obj2);
							}
						}
						m_gruposDic.Add(obj as ISujetoIdentificableNpc, grupo);
						m_grupos.Add(grupo);
					}
				}
				finally
				{
					m_sujetosTemp.Clear();
				}
			}

			public void Clear()
			{
				m_grupos.Clear();
				m_gruposDic.Clear();
			}
		}

		public bool flagDestruirNPCsOnDestroy;

		[ReadOnlyUI]
		[SerializeField]
		private string m_id;

		[ReadOnlyUI]
		[SerializeField]
		private int m_cantidadDeSujetos;

		[SerializeField]
		private PiscinaDeGenesManager m_apariencia;

		[SerializeField]
		private PiscinaDeGenesManager m_personalidad;

		[Obsolete("", true)]
		private PiscinaDeGenesDeSujetosIdentificables.GruposV2 m_gruposDeApacienciaFisica;

		[SerializeField]
		[ReadOnlyUI]
		private Grupos m_Grupos = new Grupos();

		[SerializeField]
		private PiscinaDeNpcsIdentificables m_piscina;

		[SerializeField]
		[ReadOnlyUI]
		private float m_mayorNivel;

		[SerializeField]
		[ReadOnlyUI]
		private float m_nivel;

		[SerializeField]
		[ConstraintType(typeof(ISujetoNpcProductor<ISujetoIdentificableNpc>), true)]
		private UnityEngine.Object m_productor;

		[SerializeField]
		[ConstraintType(typeof(ISujetosNpcMemoria<ISujetoIdentificableNpc>), true)]
		private UnityEngine.Object m_memoriaDeSujetos;

		[SerializeField]
		[ConstraintType(typeof(ISujetosNpcMemoriaDePiscina<ISujetoIdentificableNpc>), true)]
		private UnityEngine.Object m_memoriaDePiscina;

		private static List<ISujetoIdentificableNpc> m_tempSuejotsNpc = new List<ISujetoIdentificableNpc>();

		private static readonly Func<UnityEngine.Object, UnityEngine.Object, bool> isCollisionDelegate = delegate(UnityEngine.Object a, UnityEngine.Object b)
		{
			if (a == b)
			{
				return true;
			}
			return a is INpcIdentificable && b is INpcIdentificable && ((INpcIdentificable)a).NpcID == ((INpcIdentificable)b).NpcID;
		};

		private static readonly ListColisionesEXT.OnListCollisionHandler<UnityEngine.Object, bool> onCollisionDelegate = delegate(UnityEngine.Object a, UnityEngine.Object b, ref bool r)
		{
			r = true;
		};

		private List<ISujetoIdentificableNpc> m_sujetosTemp = new List<ISujetoIdentificableNpc>();

		public Grupos grupos => m_Grupos;

		public string ID => m_id;

		public PiscinaDeNpcsIdentificables piscina
		{
			get
			{
				return m_piscina;
			}
			set
			{
				if (base.isInitiated)
				{
					throw new NotSupportedException("no se puede camibar la piscina despues de iniciado el manager");
				}
				m_piscina = value;
			}
		}

		public ISujetoNpcProductor<ISujetoIdentificableNpc> productor => (ISujetoNpcProductor<ISujetoIdentificableNpc>)m_productor;

		public ISujetosNpcMemoria<ISujetoIdentificableNpc> memoriaDeSujetos => (ISujetosNpcMemoria<ISujetoIdentificableNpc>)m_memoriaDeSujetos;

		public ISujetosNpcMemoriaDePiscina<ISujetoIdentificableNpc> memoriaDePiscina => (ISujetosNpcMemoriaDePiscina<ISujetoIdentificableNpc>)m_memoriaDePiscina;

		public int initialCount => m_cantidadDeSujetos;

		public int count => NPCs.Count;

		public int gruposCount => m_Grupos.grupos.Count;

		public IPiscinaManagerDeSujetos<ISujetoIdentificable> aparienciaFisica => m_apariencia;

		public IPiscinaManagerDeSujetos<ISujetoIdentificable> personalidad => m_personalidad;

		public float nivel => m_nivel;

		public IReadOnlyList<UnityEngine.Object> NPCs => piscina?.sujetos;

		public void SetSubPiscinasManagers(IPiscinaManagerDeSujetos<ISujetoIdentificable> Apariencia, IPiscinaManagerDeSujetos<ISujetoIdentificable> Personalidad)
		{
			if (base.isAwaken && base.isInitiated)
			{
				throw new NotSupportedException("no se pueden cambiar las sub piscinas ya iniciado el manager");
			}
			if (Apariencia == Personalidad)
			{
				throw new InvalidOperationException();
			}
			m_apariencia = Apariencia as PiscinaDeGenesManager;
			m_personalidad = Personalidad as PiscinaDeGenesManager;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_productor == null)
			{
				m_productor = GetComponent<ISujetoNpcProductor<ISujetoIdentificableNpc>>() as UnityEngine.Object;
				if (m_productor == null)
				{
					throw new ArgumentNullException("m_productor", "m_productor null reference.");
				}
			}
			if (m_memoriaDeSujetos == null)
			{
				m_memoriaDeSujetos = GetComponent<ISujetosNpcMemoria<ISujetoIdentificableNpc>>() as UnityEngine.Object;
				if (m_memoriaDeSujetos == null)
				{
					throw new ArgumentNullException("m_memoriaDeSujetos", "m_memoriaDeSujetos null reference.");
				}
			}
			if (m_memoriaDePiscina == null)
			{
				m_memoriaDePiscina = GetComponent<ISujetosNpcMemoriaDePiscina<ISujetoIdentificableNpc>>() as UnityEngine.Object;
				if (m_memoriaDePiscina == null)
				{
					throw new ArgumentNullException("m_memoriaDePiscina", "m_memoriaDePiscina null reference.");
				}
			}
			SetManualStart();
			SetInicializable();
		}

		public ISujetoIdentificableNpc ObtenerAleatorioIgnorando(HashSet<Guid> ignorando)
		{
			try
			{
				foreach (ISujetoIdentificableNpc nPC in NPCs)
				{
					if (!ignorando.Contains(nPC.NpcID))
					{
						m_tempSuejotsNpc.Add(nPC);
					}
				}
				if (m_tempSuejotsNpc.Count == 0)
				{
					return null;
				}
				return m_tempSuejotsNpc[UnityEngine.Random.Range(0, m_tempSuejotsNpc.Count)];
			}
			finally
			{
				m_tempSuejotsNpc.Clear();
			}
		}

		public ISujetoIdentificableNpc Obtener(Guid ID)
		{
			try
			{
				ObtenerTodosLosSujetos(m_tempSuejotsNpc);
				return m_tempSuejotsNpc.FirstOrDefault((ISujetoIdentificableNpc s) => s.NpcID == ID);
			}
			finally
			{
				m_tempSuejotsNpc.Clear();
			}
		}

		public ISujetoIdentificableNpc ObtenerAleatorio()
		{
			if (NPCs.Count == 0)
			{
				return null;
			}
			return (ISujetoIdentificableNpc)NPCs[UnityEngine.Random.Range(0, NPCs.Count)];
		}

		public ISujetoIdentificableNpc Obtener(int index)
		{
			return (ISujetoIdentificableNpc)NPCs[index];
		}

		public ISujetoIdentificableNpc ObtenerSujetoNonInterviewed()
		{
			try
			{
				for (int i = 0; i < NPCs.Count; i++)
				{
					ISujetoIdentificableNpc sujetoIdentificableNpc = NPCs[i] as ISujetoIdentificableNpc;
					if (sujetoIdentificableNpc is ISujetoCalificable { interviewed: false, rated: not false })
					{
						m_tempSuejotsNpc.Add(sujetoIdentificableNpc);
					}
				}
				if (m_tempSuejotsNpc.Count == 0)
				{
					return null;
				}
				int index = m_tempSuejotsNpc.RandomIndexConPreferenciaAlPrimero(25f);
				return m_tempSuejotsNpc[index];
			}
			finally
			{
				m_tempSuejotsNpc.Clear();
			}
		}

		public ISujetoIdentificableNpc ObtenerSujetoNonRated()
		{
			try
			{
				for (int i = 0; i < NPCs.Count; i++)
				{
					ISujetoIdentificableNpc sujetoIdentificableNpc = NPCs[i] as ISujetoIdentificableNpc;
					if (sujetoIdentificableNpc is ISujetoCalificable { rated: false })
					{
						m_tempSuejotsNpc.Add(sujetoIdentificableNpc);
					}
				}
				if (m_tempSuejotsNpc.Count == 0)
				{
					return null;
				}
				int index = m_tempSuejotsNpc.RandomIndexConPreferenciaAlPrimero(25f);
				return m_tempSuejotsNpc[index];
			}
			finally
			{
				m_tempSuejotsNpc.Clear();
			}
		}

		[Obsolete("", true)]
		public ISujetoIdentificableNpc ObtenerSujetoNoCalificado()
		{
			try
			{
				for (int i = 0; i < NPCs.Count; i++)
				{
					ISujetoIdentificableNpc sujetoIdentificableNpc = NPCs[i] as ISujetoIdentificableNpc;
					if (sujetoIdentificableNpc is ISujetoCalificable { rated: false })
					{
						m_tempSuejotsNpc.Add(sujetoIdentificableNpc);
					}
				}
				int index = m_tempSuejotsNpc.RandomIndexConPreferenciaAlPrimero(25f);
				return m_tempSuejotsNpc[index];
			}
			finally
			{
				m_tempSuejotsNpc.Clear();
			}
		}

		public void FlagSujetoComoRated(ISujetoIdentificableNpc sujeto)
		{
			UnityEngine.Object value = sujeto as UnityEngine.Object;
			if (!NPCs.Contains(value))
			{
				throw new InvalidOperationException();
			}
			if (sujeto is ISujetoCalificable sujetoCalificable)
			{
				sujetoCalificable.rated = true;
				memoriaDeSujetos.Escribir_DATA_DeNpcAMemoria(sujeto.NpcID.ToString(), sujeto);
			}
			memoriaDeSujetos.EscribirSujetoEnMemoria(sujeto.NpcID.ToString(), sujeto);
		}

		public void FlagSujetoComoInterviewed(ISujetoIdentificableNpc sujeto)
		{
			UnityEngine.Object value = sujeto as UnityEngine.Object;
			if (!NPCs.Contains(value))
			{
				throw new InvalidOperationException();
			}
			if (sujeto is ISujetoCalificable sujetoCalificable)
			{
				sujetoCalificable.interviewed = true;
				memoriaDeSujetos.Escribir_DATA_DeNpcAMemoria(sujeto.NpcID.ToString(), sujeto);
			}
			memoriaDeSujetos.EscribirSujetoEnMemoria(sujeto.NpcID.ToString(), sujeto);
		}

		[Obsolete("", true)]
		public void FlagSujetoComoCalificado(ISujetoIdentificableNpc sujeto)
		{
			UnityEngine.Object value = sujeto as UnityEngine.Object;
			if (!NPCs.Contains(value))
			{
				throw new InvalidOperationException();
			}
			if (sujeto is ISujetoCalificable sujetoCalificable)
			{
				sujetoCalificable.rated = true;
				memoriaDeSujetos.Escribir_DATA_DeNpcAMemoria(sujeto.NpcID.ToString(), sujeto);
			}
			memoriaDeSujetos.EscribirSujetoEnMemoria(sujeto.NpcID.ToString(), sujeto);
		}

		public ISujetoIdentificableNpc ObtenerSujetoAleatorioAgrupado()
		{
			try
			{
				LoadSujetosPrincipalesDeGruposPorApariencia(m_tempSuejotsNpc);
				if (m_tempSuejotsNpc.Count == 0)
				{
					return null;
				}
				return m_tempSuejotsNpc[UnityEngine.Random.Range(0, m_tempSuejotsNpc.Count)];
			}
			finally
			{
				m_tempSuejotsNpc.Clear();
			}
		}

		public ISujetoIdentificableNpc ObtenerSujetoAleatorioAgrupadoNonRated()
		{
			int cantidadDeSujetosNonRated;
			return ObtenerSujetoAleatorioAgrupadoNonRated(out cantidadDeSujetosNonRated);
		}

		public ISujetoIdentificableNpc ObtenerSujetoAleatorioAgrupadoNonInterviewedHigherRated()
		{
			int cantidadDeSujetosNonInterviewed;
			return ObtenerSujetoAleatorioAgrupadoNonInterviewedHigherRated(out cantidadDeSujetosNonInterviewed);
		}

		public ISujetoIdentificableNpc ObtenerSujetoAleatorioAgrupadoNonRated(out int cantidadDeSujetosNonRated)
		{
			try
			{
				LoadSujetosPrincipalesDeGruposPorAparienciaNonRated(m_tempSuejotsNpc);
				cantidadDeSujetosNonRated = m_tempSuejotsNpc.Count;
				if (m_tempSuejotsNpc.Count == 0)
				{
					return null;
				}
				return m_tempSuejotsNpc[UnityEngine.Random.Range(0, m_tempSuejotsNpc.Count)];
			}
			finally
			{
				m_tempSuejotsNpc.Clear();
			}
		}

		public ISujetoIdentificableNpc ObtenerSujetoAleatorioAgrupadoNonInterviewedHigherRated(out int cantidadDeSujetosNonInterviewed)
		{
			try
			{
				LoadSujetosPrincipalesDeGruposPorAparienciaNonInterviewed(m_tempSuejotsNpc);
				cantidadDeSujetosNonInterviewed = m_tempSuejotsNpc.Count;
				if (m_tempSuejotsNpc.Count == 0)
				{
					return null;
				}
				ISujetoIdentificableNpc sujetoIdentificableNpc = null;
				float num = float.MinValue;
				foreach (ISujetoIdentificableNpc item in m_tempSuejotsNpc)
				{
					float num2 = 0f;
					if (item.aparienciaFisica != null)
					{
						foreach (KeyValuePair<string, IConjuntoDeGenes> item2 in item.aparienciaFisica.conjuntoPorNombre)
						{
							num2 += item2.Value.fitnes;
						}
						num2 /= (float)item.aparienciaFisica.conjuntoPorNombre.Count;
					}
					float num3 = 0f;
					if (item.personalidad != null)
					{
						foreach (KeyValuePair<string, IConjuntoDeGenes> item3 in item.personalidad.conjuntoPorNombre)
						{
							num3 += item3.Value.fitnes;
						}
						num3 /= (float)item.personalidad.conjuntoPorNombre.Count;
					}
					float num4 = num2 * 0.7f + num3 * 0.3f;
					if (num4 > num || sujetoIdentificableNpc == null)
					{
						num = num4;
						sujetoIdentificableNpc = item;
					}
				}
				return sujetoIdentificableNpc;
			}
			finally
			{
				m_tempSuejotsNpc.Clear();
			}
		}

		[Obsolete("", true)]
		public ISujetoIdentificableNpc ObtenerSujetoAleatorioAgrupadoNoCalificado()
		{
			int cantidadDeSujetosNoCalificados;
			return ObtenerSujetoAleatorioAgrupadoNoCalificado(out cantidadDeSujetosNoCalificados);
		}

		[Obsolete("", true)]
		public ISujetoIdentificableNpc ObtenerSujetoAleatorioAgrupadoNoCalificado(out int cantidadDeSujetosNoCalificados)
		{
			try
			{
				LoadSujetosPrincipalesDeGruposPorAparienciaNoCalificados(m_tempSuejotsNpc);
				cantidadDeSujetosNoCalificados = m_tempSuejotsNpc.Count;
				if (m_tempSuejotsNpc.Count == 0)
				{
					return null;
				}
				return m_tempSuejotsNpc[UnityEngine.Random.Range(0, m_tempSuejotsNpc.Count)];
			}
			finally
			{
				m_tempSuejotsNpc.Clear();
			}
		}

		public int ObtenerSujetosAgrupadoNonRatedCount()
		{
			try
			{
				LoadSujetosPrincipalesDeGruposPorAparienciaNonRated(m_tempSuejotsNpc);
				if (m_tempSuejotsNpc.Count == 0)
				{
					return 0;
				}
				return m_tempSuejotsNpc.Count;
			}
			finally
			{
				m_tempSuejotsNpc.Clear();
			}
		}

		public int ObtenerSujetosAgrupadoNonInterviewedCount()
		{
			try
			{
				LoadSujetosPrincipalesDeGruposPorAparienciaNonInterviewed(m_tempSuejotsNpc);
				if (m_tempSuejotsNpc.Count == 0)
				{
					return 0;
				}
				return m_tempSuejotsNpc.Count;
			}
			finally
			{
				m_tempSuejotsNpc.Clear();
			}
		}

		[Obsolete("", true)]
		public int ObtenerSujetosAgrupadoNoCalificadoCount()
		{
			try
			{
				LoadSujetosPrincipalesDeGruposPorAparienciaNoCalificados(m_tempSuejotsNpc);
				if (m_tempSuejotsNpc.Count == 0)
				{
					return 0;
				}
				return m_tempSuejotsNpc.Count;
			}
			finally
			{
				m_tempSuejotsNpc.Clear();
			}
		}

		public void LoadSujetosPrincipalesDeGruposPorAparienciaNonRated(IList<ISujetoIdentificableNpc> resultado)
		{
			foreach (Grupos.Grupo grupo in m_Grupos.grupos)
			{
				UnityEngine.Object main = grupo.main;
				if (piscina.sujetos.IndexOf(main) < 0)
				{
					Debug.LogWarning("Discrepancia entre grupos de npc y sujetos npc. mapa: " + main.name, main);
				}
				else if (main is ISujetoCalificable { rated: false })
				{
					resultado.Add(main as ISujetoIdentificableNpc);
				}
			}
		}

		public void LoadSujetosPrincipalesDeGruposPorAparienciaNonInterviewed(IList<ISujetoIdentificableNpc> resultado)
		{
			foreach (Grupos.Grupo grupo in m_Grupos.grupos)
			{
				UnityEngine.Object main = grupo.main;
				if (piscina.sujetos.IndexOf(main) < 0)
				{
					Debug.LogWarning("Discrepancia entre grupos de npc y sujetos npc. mapa: " + main.name, main);
				}
				else if (main is ISujetoCalificable { interviewed: false, rated: not false })
				{
					resultado.Add(main as ISujetoIdentificableNpc);
				}
			}
		}

		[Obsolete("", true)]
		public void LoadSujetosPrincipalesDeGruposPorAparienciaNoCalificados(IList<ISujetoIdentificableNpc> resultado)
		{
			foreach (Grupos.Grupo grupo in m_Grupos.grupos)
			{
				UnityEngine.Object main = grupo.main;
				if (piscina.sujetos.IndexOf(main) < 0)
				{
					Debug.LogWarning("Discrepancia entre grupos de npc y sujetos npc. mapa: " + main.name, main);
				}
				else if (main is ISujetoCalificable { rated: false })
				{
					resultado.Add(main as ISujetoIdentificableNpc);
				}
			}
		}

		public void LoadSujetosPrincipalesDeGruposPorApariencia(IList<ISujetoIdentificableNpc> resultado)
		{
			foreach (Grupos.Grupo grupo in m_Grupos.grupos)
			{
				UnityEngine.Object main = grupo.main;
				if (piscina.sujetos.IndexOf(main) >= 0)
				{
					resultado.Add((ISujetoIdentificableNpc)main);
				}
				else
				{
					Debug.LogWarning("Discrepancia entre grupos de npc y sujetos npc. mapa: " + main.name, main);
				}
			}
		}

		public void Init(int? cantidadDeSujetos, string idDeEstaPisina, string idPiscinaApariencia, string idPiscinaPersonalidad, TipoDeRandomizadoParaSujeto? tipoDeRandomizado = null)
		{
			if (base.isInitiated)
			{
				throw new InvalidOperationException();
			}
			if (idDeEstaPisina != idPiscinaApariencia || idDeEstaPisina != idPiscinaPersonalidad)
			{
				throw new InvalidOperationException();
			}
			if (m_apariencia != null)
			{
				if (m_apariencia.isStared)
				{
					throw new InvalidOperationException();
				}
				if (!m_apariencia.isAwaken)
				{
					m_apariencia.ManualAwake();
				}
			}
			if (m_personalidad != null)
			{
				if (m_personalidad.isStared)
				{
					throw new InvalidOperationException();
				}
				if (!m_personalidad.isAwaken)
				{
					m_personalidad.ManualAwake();
				}
			}
			productor.Init();
			memoriaDeSujetos.Init();
			memoriaDePiscina.Init();
			if (string.IsNullOrWhiteSpace(idDeEstaPisina))
			{
				throw new InvalidOperationException();
			}
			m_id = idDeEstaPisina;
			if (!base.isAwaken)
			{
				ManualAwake();
			}
			if (m_piscina != null)
			{
				m_piscina = UnityEngine.Object.Instantiate(m_piscina);
			}
			else
			{
				m_piscina = ScriptableObject.CreateInstance<PiscinaDeNpcsIdentificables>();
			}
			List<ISujetoIdentificableNpc> list = memoriaDePiscina.LeerSujetosEnMemoria();
			m_cantidadDeSujetos = (cantidadDeSujetos.HasValue ? cantidadDeSujetos.Value : list.Count);
			foreach (UnityEngine.Object sujeto in piscina.sujetos)
			{
				if (sujeto != null && sujeto is ISujetoIdentificableNpc)
				{
					list.Add(productor.DeepInstantiate(sujeto as ISujetoIdentificableNpc));
				}
			}
			piscina.sujetos.Clear();
			if (list.Count > m_cantidadDeSujetos)
			{
				int num = m_cantidadDeSujetos - 1;
				int num2 = list.Count - num;
				list.RemoveRange(num, num2);
			}
			InyectarOProducirSuejtos(list, dummies: false, tipoDeRandomizado);
			m_apariencia?.Init(m_cantidadDeSujetos, idPiscinaApariencia, loadSujetosDesdeMemoria: false);
			m_personalidad?.Init(m_cantidadDeSujetos, idPiscinaPersonalidad, loadSujetosDesdeMemoria: false);
			CalcularNivel();
			ActualizarMemoria();
			ExtenderGemelosAPersonalidad();
			GenerarGruposPropios();
			Initialize();
			ManualStart();
		}

		public bool Diferentes()
		{
			if (count == 0)
			{
				throw new NotSupportedException();
			}
			bool argument = false;
			piscina.sujetos.CheckColisionASC(isCollisionDelegate, onCollisionDelegate, ref argument);
			return !argument;
		}

		public bool NPCsSonValidos()
		{
			if (NPCs.Count != memoriaDePiscina.Count)
			{
				return false;
			}
			for (int i = 0; i < NPCs.Count; i++)
			{
				string npcID = (NPCs[i] as INpcIdentificable)?.NpcID.ToString();
				if (!memoriaDePiscina.Contiene(npcID) || !memoriaDeSujetos.EsValido(npcID))
				{
					return false;
				}
			}
			return true;
		}

		public void RemoverNPCDeEstaPool(string id)
		{
			memoriaDePiscina.QuitarDeMemoriaDePiscina(id);
		}

		private void InyectarOProducirSuejtos(IList<ISujetoIdentificableNpc> OpcionalesInyectados, bool dummies, TipoDeRandomizadoParaSujeto? tipoDeRandomizado = null)
		{
			List<ISujetoIdentificableNpc> list = new List<ISujetoIdentificableNpc>(initialCount);
			if (OpcionalesInyectados != null && OpcionalesInyectados.Count > 0)
			{
				if (OpcionalesInyectados.Count > initialCount)
				{
					throw new InvalidOperationException();
				}
				IEnumerable<ISujetoIdentificableNpc> collection = from npc in OpcionalesInyectados.Distinct()
					group npc by npc.NpcID into npcs
					select npcs.First() into npc
					group npc by npc.aparienciaFisica.sujetoID into npcs
					select npcs.First() into npc
					group npc by npc.personalidad.sujetoID into npcs
					select npcs.First();
				list.AddRange(collection);
				if (list.Count != OpcionalesInyectados.Count)
				{
					Debug.LogError("mapas descartados por estar duplicados: " + Mathf.Abs(list.Count - OpcionalesInyectados.Count), this);
				}
			}
			if (list.Count < initialCount)
			{
				int num = initialCount - list.Count;
				for (int num2 = 0; num2 < num; num2++)
				{
					if (!tipoDeRandomizado.HasValue)
					{
						list.Add(productor.ProducirSujetoNpc(dummies));
					}
					else
					{
						list.Add(productor.ProducirSujetoNpc(tipoDeRandomizado.Value, tipoDeRandomizado.Value, dummies));
					}
				}
			}
			if (list.Count != initialCount)
			{
				throw new InvalidOperationException();
			}
			foreach (ISujetoIdentificableNpc item in list)
			{
				UnityEngine.Object obj = item as UnityEngine.Object;
				if ((bool)obj)
				{
					piscina.sujetos.Add(obj);
				}
			}
			if ((bool)m_apariencia)
			{
				m_apariencia.piscina = ScriptableObject.CreateInstance<PiscinaDeGenesDeSujetosIdentificables>();
				foreach (ISujetoIdentificableNpc item2 in (IEnumerable<ISujetoIdentificableNpc>)piscina)
				{
					if (item2?.aparienciaFisica != null)
					{
						m_apariencia.piscina.AddSujeto(item2.aparienciaFisica);
					}
				}
				if (!dummies)
				{
					m_apariencia.piscina.GenerarGrupos(detectarGemelos: true);
				}
			}
			if ((bool)m_personalidad)
			{
				m_personalidad.piscina = ScriptableObject.CreateInstance<PiscinaDeGenesDeSujetosIdentificables>();
				foreach (ISujetoIdentificableNpc item3 in (IEnumerable<ISujetoIdentificableNpc>)piscina)
				{
					if (item3?.personalidad != null)
					{
						m_personalidad.piscina.AddSujeto(item3.personalidad);
					}
				}
				if (!dummies)
				{
					m_personalidad.piscina.GenerarGrupos(detectarGemelos: false);
				}
			}
			if ((bool)m_apariencia)
			{
				if (m_apariencia.piscina.Count != initialCount)
				{
					throw new InvalidOperationException("mapas de apariencia no son iguales a la cantidad de npc");
				}
				if (m_apariencia.piscina.Count > 0 && !m_apariencia.Diferentes())
				{
					Debug.LogError("hay mapas iguales en piscina manager de apariencia", this);
				}
			}
			if ((bool)m_personalidad)
			{
				if (m_personalidad.piscina.Count != initialCount)
				{
					throw new InvalidOperationException("mapas de personalidad no son iguales a la cantidad de npc");
				}
				if (m_personalidad.piscina.Count > 0 && !m_personalidad.Diferentes())
				{
					Debug.LogError("hay mapas iguales en piscina manager de personalidad", this);
				}
			}
			if ((bool)m_apariencia && (bool)m_personalidad && m_apariencia.piscina.Count != m_personalidad.piscina.Count)
			{
				throw new InvalidOperationException("mapas de personalidad y apariencia no son la misma cantidad");
			}
			if (count > 0 && !Diferentes())
			{
				Debug.LogError("hay mapas iguales en piscinNpcManager ", this);
			}
		}

		public void RemoverNPCs(IReadOnlyList<ISujetoIdentificableNpc> sujetosARemover, bool borrarNpcIDsDeMemoriaDePiscina, bool borrarSujetosDeMemoria)
		{
			if (borrarSujetosDeMemoria)
			{
				throw new NotImplementedException();
			}
			foreach (ISujetoIdentificableNpc item in sujetosARemover)
			{
				UnityEngine.Object obj = item as UnityEngine.Object;
				if ((bool)obj)
				{
					piscina.sujetos.Remove(obj);
				}
				if ((bool)m_apariencia && item.aparienciaFisica != null)
				{
					m_apariencia.piscina.RemoverSujeto(item.aparienciaFisica);
				}
				if ((bool)m_personalidad && item.personalidad != null)
				{
					m_personalidad.piscina.RemoverSujeto(item.personalidad);
				}
			}
			if ((bool)m_apariencia)
			{
				m_apariencia.piscina.GenerarGrupos(detectarGemelos: true);
			}
			if ((bool)m_personalidad)
			{
				m_personalidad.piscina.GenerarGrupos(detectarGemelos: false);
			}
			if (borrarNpcIDsDeMemoriaDePiscina)
			{
				memoriaDePiscina.QuitarDeMemoriaDePiscina(sujetosARemover);
			}
			CalcularNivel();
			ExtenderGemelosAPersonalidad();
			GenerarGruposPropios();
		}

		public void InyectarYReemplazarSujetos(IList<ISujetoIdentificableNpc> inyectados, bool borrarMemoriaDeSujetosExistentes, bool borrarInstanciasDeSujetosExistentes = true)
		{
			BorrarMemoria(borrarMemoriaDeSujetosExistentes);
			PiscinaDeNpcsIdentificables piscinaDeNpcsIdentificables = m_piscina;
			m_piscina = ScriptableObject.CreateInstance<PiscinaDeNpcsIdentificables>();
			PiscinaDeGenesDeSujetosIdentificables piscinaDeGenesDeSujetosIdentificables = null;
			PiscinaDeGenesDeSujetosIdentificables piscinaDeGenesDeSujetosIdentificables2 = null;
			if ((bool)m_apariencia)
			{
				piscinaDeGenesDeSujetosIdentificables = m_apariencia.piscina;
			}
			if ((bool)m_personalidad)
			{
				piscinaDeGenesDeSujetosIdentificables2 = m_personalidad.piscina;
			}
			m_cantidadDeSujetos = inyectados.Count;
			InyectarOProducirSuejtos(inyectados, dummies: false);
			piscinaDeNpcsIdentificables?.Destruir(borrarInstanciasDeSujetosExistentes);
			piscinaDeGenesDeSujetosIdentificables?.Destruir(borrarInstanciasDeSujetosExistentes);
			piscinaDeGenesDeSujetosIdentificables2?.Destruir(borrarInstanciasDeSujetosExistentes);
			CalcularNivel();
			ActualizarMemoria();
			ExtenderGemelosAPersonalidad();
			GenerarGruposPropios();
		}

		private void reproducirConMenosNPCs()
		{
			Debug.LogWarning("Reproduciendo con muy pocos NPCs, pueden haber problemas", this);
			int num = initialCount;
			BorrarMemoria(borrarSujetos: true);
			PiscinaDeNpcsIdentificables piscinaDeNpcsIdentificables = m_piscina;
			PiscinaDeGenesDeSujetosIdentificables piscinaDeGenesDeSujetosIdentificables = m_apariencia?.piscina;
			PiscinaDeGenesDeSujetosIdentificables piscinaDeGenesDeSujetosIdentificables2 = m_personalidad?.piscina;
			if (piscinaDeNpcsIdentificables.sujetos.Count < 2)
			{
				while (piscinaDeNpcsIdentificables.sujetos.Count < 2)
				{
					ISujetoIdentificableNpc sujetoIdentificableNpc = productor.ProducirSujetoNpc(dummy: false);
					piscinaDeNpcsIdentificables.sujetos.Add((UnityEngine.Object)sujetoIdentificableNpc);
					piscinaDeGenesDeSujetosIdentificables?.AddSujeto(sujetoIdentificableNpc.aparienciaFisica);
					piscinaDeGenesDeSujetosIdentificables2?.AddSujeto(sujetoIdentificableNpc.personalidad);
				}
			}
			m_piscina = ScriptableObject.CreateInstance<PiscinaDeNpcsIdentificables>();
			InyectarOProducirSuejtos(null, dummies: true);
			if (m_piscina.sujetos.Count < 2)
			{
				while (m_piscina.sujetos.Count < 2)
				{
					ISujetoIdentificableNpc sujetoIdentificableNpc2 = productor.ProducirSujetoNpc(dummy: true);
					m_piscina.sujetos.Add((UnityEngine.Object)sujetoIdentificableNpc2);
					m_apariencia?.piscina?.AddSujeto(sujetoIdentificableNpc2.aparienciaFisica);
					m_personalidad?.piscina?.AddSujeto(sujetoIdentificableNpc2.personalidad);
				}
			}
			IProductorDeConjuntos component = GetComponent<IProductorDeConjuntos>();
			if (m_apariencia != null && piscinaDeGenesDeSujetosIdentificables != null)
			{
				m_apariencia.piscina.AvanzarUnaGeneracionDesdeOtherInPlace(() => m_apariencia.productor.ProducirSujeto(TipoDeRandomizadoParaSujeto.complete, dummy: false), piscinaDeGenesDeSujetosIdentificables, component?.conjuntosParaApariencia, num >= 2);
			}
			if (m_personalidad != null && piscinaDeGenesDeSujetosIdentificables2 != null)
			{
				m_personalidad.piscina.AvanzarUnaGeneracionDesdeOtherInPlace(() => m_personalidad.productor.ProducirSujeto(TipoDeRandomizadoParaSujeto.complete, dummy: false), piscinaDeGenesDeSujetosIdentificables2, component?.conjuntosParaPersonalidad, detectarGemelos: false);
			}
			piscinaDeNpcsIdentificables?.Destruir(destroirTambienSuejtos: true);
			piscinaDeGenesDeSujetosIdentificables?.Destruir(destroirTambienSuejtos: true);
			piscinaDeGenesDeSujetosIdentificables2?.Destruir(destroirTambienSuejtos: true);
			if (m_piscina.sujetos.Count <= num)
			{
				return;
			}
			while (m_piscina.sujetos.Count > num)
			{
				UnityEngine.Object obj = m_piscina.sujetos.LastOrDefault();
				ISujetoIdentificableNpc sujetoIdentificableNpc3 = obj as ISujetoIdentificableNpc;
				m_piscina.sujetos.Remove(obj);
				m_apariencia?.piscina?.RemoverSujeto(sujetoIdentificableNpc3?.aparienciaFisica);
				m_personalidad?.piscina?.RemoverSujeto(sujetoIdentificableNpc3?.personalidad);
				if (sujetoIdentificableNpc3 != null)
				{
					memoriaDePiscina.QuitarDeMemoriaDePiscina(sujetoIdentificableNpc3.NpcID.ToString());
					memoriaDeSujetos.BorrarSujetoDeLaMemoria(sujetoIdentificableNpc3.NpcID.ToString(), forzar: false);
				}
			}
			m_apariencia.piscina.GenerarGrupos(detectarGemelos: true);
			m_personalidad.piscina.GenerarGrupos(detectarGemelos: false);
		}

		private void reproducir()
		{
			_ = initialCount;
			BorrarMemoria(borrarSujetos: true);
			PiscinaDeNpcsIdentificables piscinaDeNpcsIdentificables = m_piscina;
			PiscinaDeGenesDeSujetosIdentificables piscinaDeGenesDeSujetosIdentificables = m_apariencia?.piscina;
			PiscinaDeGenesDeSujetosIdentificables piscinaDeGenesDeSujetosIdentificables2 = m_personalidad?.piscina;
			m_piscina = ScriptableObject.CreateInstance<PiscinaDeNpcsIdentificables>();
			InyectarOProducirSuejtos(null, dummies: true);
			IProductorDeConjuntos component = GetComponent<IProductorDeConjuntos>();
			if (m_apariencia != null && piscinaDeGenesDeSujetosIdentificables != null)
			{
				m_apariencia.piscina.AvanzarUnaGeneracionDesdeOtherInPlace(() => m_apariencia.productor.ProducirSujeto(TipoDeRandomizadoParaSujeto.complete, dummy: false), piscinaDeGenesDeSujetosIdentificables, component?.conjuntosParaApariencia, detectarGemelos: true);
			}
			if (m_personalidad != null && piscinaDeGenesDeSujetosIdentificables2 != null)
			{
				m_personalidad.piscina.AvanzarUnaGeneracionDesdeOtherInPlace(() => m_personalidad.productor.ProducirSujeto(TipoDeRandomizadoParaSujeto.complete, dummy: false), piscinaDeGenesDeSujetosIdentificables2, component?.conjuntosParaPersonalidad, detectarGemelos: false);
			}
			piscinaDeNpcsIdentificables?.Destruir(destroirTambienSuejtos: true);
			piscinaDeGenesDeSujetosIdentificables?.Destruir(destroirTambienSuejtos: true);
			piscinaDeGenesDeSujetosIdentificables2?.Destruir(destroirTambienSuejtos: true);
		}

		public void Reproducir()
		{
			if (NPCs.Count != 0)
			{
				if (piscina.sujetos.Count >= 2)
				{
					reproducir();
				}
				else
				{
					reproducirConMenosNPCs();
				}
				CalcularNivel();
				ActualizarMemoria();
				ExtenderGemelosAPersonalidad();
				GenerarGruposPropios();
			}
		}

		private void ExtenderGemelosAPersonalidad()
		{
			if (m_personalidad == null)
			{
				throw new ArgumentNullException("someObject", "someObject null reference.");
			}
			if (m_apariencia == null)
			{
				throw new ArgumentNullException("m_apariencia", "m_apariencia null reference.");
			}
			try
			{
				PiscinaDeGenesDeSujetosIdentificables.GruposV2Addicionable gruposV2Addicionable = new PiscinaDeGenesDeSujetosIdentificables.GruposV2Addicionable();
				ObtenerTodosLosSujetos(m_sujetosTemp);
				foreach (KeyValuePair<ISujetoIdentificable, ResultadoDeGrupos<ISujetoIdentificable>.Grupo> parAparienciaMainGemelos in m_apariencia.piscina.gruposV2.grupos)
				{
					ISujetoIdentificableNpc sujetoIdentificableNpc = m_sujetosTemp.FirstOrDefault((ISujetoIdentificableNpc s) => s.aparienciaFisica == parAparienciaMainGemelos.Key);
					if (sujetoIdentificableNpc == null)
					{
						Debug.Log("No se pudo externder grupo personalidad. no se encontro main mapa, version personalidad", parAparienciaMainGemelos.Key as UnityEngine.Object);
						continue;
					}
					ResultadoDeGrupos<ISujetoIdentificable>.Grupo grupo = new ResultadoDeGrupos<ISujetoIdentificable>.Grupo();
					grupo.main = sujetoIdentificableNpc.personalidad;
					grupo.gemelos = new List<ISujetoIdentificable>();
					foreach (ISujetoIdentificable gemeloApariencia in parAparienciaMainGemelos.Value.gemelos)
					{
						ISujetoIdentificableNpc sujetoIdentificableNpc2 = m_sujetosTemp.FirstOrDefault((ISujetoIdentificableNpc s) => s.aparienciaFisica == gemeloApariencia);
						if (sujetoIdentificableNpc2 == null)
						{
							Debug.Log("No se pudo extender grupo. no se encontro mapa gemelo version personalidad", gemeloApariencia as UnityEngine.Object);
						}
						else
						{
							grupo.gemelos.Add(sujetoIdentificableNpc2.personalidad);
						}
					}
					gruposV2Addicionable.Add(grupo.main, grupo);
				}
				m_personalidad.piscina.ClearGrupos();
				m_personalidad.piscina.AddGrupos(gruposV2Addicionable);
			}
			finally
			{
				m_sujetosTemp.Clear();
			}
		}

		private void GenerarGruposPropios()
		{
			m_Grupos.Clear();
			m_Grupos.Load(this, m_apariencia.piscina.gruposV2);
		}

		public bool NingunSujetoHaSidoRated()
		{
			for (int i = 0; i < NPCs.Count; i++)
			{
				if (NPCs[i] is ISujetoCalificable { rated: not false })
				{
					return false;
				}
			}
			return true;
		}

		public bool NingunSujetoHaSidoInterviewed()
		{
			for (int i = 0; i < NPCs.Count; i++)
			{
				if (NPCs[i] is ISujetoCalificable { interviewed: not false })
				{
					return false;
				}
			}
			return true;
		}

		[Obsolete("", true)]
		public bool NingunSujetoHaSidoCalificado()
		{
			for (int i = 0; i < NPCs.Count; i++)
			{
				if (NPCs[i] is ISujetoCalificable { rated: not false })
				{
					return false;
				}
			}
			return true;
		}

		[Obsolete("", true)]
		public bool SujetosHanSidoCalificados()
		{
			return ObtenerSujetoAleatorioAgrupadoNoCalificado() == null;
		}

		public bool SujetosHanSidoRated()
		{
			return ObtenerSujetoAleatorioAgrupadoNonRated() == null;
		}

		public bool SujetosHanSidoInterviewed()
		{
			return ObtenerSujetoAleatorioAgrupadoNonInterviewedHigherRated() == null;
		}

		public void CalcularNivel()
		{
			try
			{
				int num = 0;
				ObtenerTodosLosSujetos(m_tempSuejotsNpc);
				if (m_tempSuejotsNpc.Count == 0)
				{
					m_mayorNivel = (m_nivel = num);
					return;
				}
				for (int i = 0; i < m_tempSuejotsNpc.Count; i++)
				{
					int num2 = ((ISujetoNivel)m_tempSuejotsNpc[i]).nivel;
					m_mayorNivel = Mathf.Max(num2, m_mayorNivel);
					num += num2;
				}
				m_nivel = num / m_tempSuejotsNpc.Count;
			}
			finally
			{
				m_tempSuejotsNpc.Clear();
			}
		}

		protected void BorrarMemoria(bool borrarSujetos)
		{
			memoriaDePiscina.BorrarMemoria(borrarSujetos);
			if ((bool)m_apariencia)
			{
				m_apariencia.memoriaDePiscina.BorrarSujetosIDsEnMemoria();
			}
			if ((bool)m_personalidad)
			{
				m_personalidad.memoriaDePiscina.BorrarSujetosIDsEnMemoria();
			}
		}

		public void ActualizarMemoria()
		{
			memoriaDePiscina.BorrarMemoria(borrarSujetos: false);
			memoriaDePiscina.EscribirAMemoria();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (flagDestruirNPCsOnDestroy)
			{
				if (productor == null || NPCs == null)
				{
					Debug.LogError("No se pudo destroir NPCs de " + base.name + ". por q la piscina  ya estaba destruida", this);
				}
				foreach (UnityEngine.Object nPC in NPCs)
				{
					(nPC as ISujetoIdentificableNpc)?.Destruir();
				}
			}
			if (piscina != null)
			{
				UnityEngine.Object.Destroy(piscina);
			}
			m_piscina = null;
		}

		public void ObtenerTodosLosSujetos(IList<ISujetoIdentificableNpc> sujetosResultado)
		{
			for (int i = 0; i < NPCs.Count; i++)
			{
				if (NPCs[i] is ISujetoIdentificableNpc item)
				{
					sujetosResultado.Add(item);
				}
			}
		}

		public ISujetoIdentificableNpc ObtenerSujeto(Guid sujetoID)
		{
			for (int i = 0; i < NPCs.Count; i++)
			{
				if (NPCs[i] is ISujetoIdentificableNpc sujetoIdentificableNpc && sujetoIdentificableNpc.NpcID == sujetoID)
				{
					return sujetoIdentificableNpc;
				}
			}
			return null;
		}

		public object ObtenerSujetoAleatorio()
		{
			return ObtenerAleatorio();
		}

		public object ObtenerSujeto(int index)
		{
			return Obtener(index);
		}

		public void DestruirPiscina(bool destroirTambienSuejtos)
		{
			piscina?.Destruir(destroirTambienSuejtos);
			m_apariencia?.DestruirPiscina(destroirTambienSuejtos);
			m_personalidad?.DestruirPiscina(destroirTambienSuejtos);
			if (!TValleEditorTools.IsPersistent(base.gameObject))
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}

		public void BorrarPiscinaDeMemoria(bool borrarTambienSuejtos)
		{
			if (this == null)
			{
				Debug.LogError("No llamar borrar despues de destruida la piscina", this);
			}
			BorrarMemoria(borrarTambienSuejtos);
		}

		[Obsolete("", true)]
		public void Destruir()
		{
			throw new NotSupportedException();
		}

		[Obsolete("", true)]
		public void Destruir(bool borrarMemoria, bool borrarSujetosEnMemoria)
		{
			throw new NotSupportedException();
		}
	}
}
