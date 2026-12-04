using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Genetica.NPCs;
using InterfaceFields;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Genetica.Globales
{
	[Obsolete("Now on, ther will be only a single pool", true)]
	public class NPCsFinalesEsperandoPiscina : Singleton<NPCsFinalesEsperandoPiscina>, IPiscinaManagerDeSujetosBase<ISujetoIdentificableNpc>, IPiscinaManagerBase
	{
		public delegate void CanLevelUpHandler(ref bool canlevelUp, NPCsFinalesEsperandoPiscina sender);

		public const string piscinaID = "NPCsFinalesEsperandoPiscina";

		public const string finalistaDePiscinaID = "NPCsFinalesDePiscina";

		[SerializeField]
		[ConstraintType(typeof(ISujetosNpcMemoriaDePiscina<ISujetoIdentificableNpc>), true)]
		private UnityEngine.Object m_memoriaDePiscina;

		[ConstraintType(typeof(ISujetoNpcProductor<ISujetoIdentificableNpc>), true)]
		[SerializeField]
		private UnityEngine.Object m_productor;

		[ConstraintType(typeof(ISujetosNpcMemoria<ISujetoIdentificableNpc>), true)]
		[SerializeField]
		private UnityEngine.Object m_memoriaDeSujetos;

		[ConstraintType(typeof(ISujetoIdentificableNpc), true)]
		[SerializeField]
		private List<UnityEngine.Object> m_sujetosDebug = new List<UnityEngine.Object>();

		private static readonly Func<string, string, bool> isCollisionDelegate = (string a, string b) => a == b;

		private static readonly ListColisionesEXT.OnListCollisionHandler<string, bool> onCollisionDelegate = delegate(string a, string b, ref bool r)
		{
			r = true;
		};

		public string ID => "NPCsFinalesEsperandoPiscina";

		public int count => memoria.Count;

		protected ISujetosNpcMemoriaDePiscina<ISujetoIdentificableNpc> memoria => (ISujetosNpcMemoriaDePiscina<ISujetoIdentificableNpc>)m_memoriaDePiscina;

		private ISujetoNpcProductor<ISujetoIdentificableNpc> productor => m_productor as ISujetoNpcProductor<ISujetoIdentificableNpc>;

		private ISujetosNpcMemoria<ISujetoIdentificableNpc> memoriaDeSujetos => m_memoriaDeSujetos as ISujetosNpcMemoria<ISujetoIdentificableNpc>;

		[Obsolete("ahora se hace dequee a solo un sujeto")]
		public event Action<NPCsFinalesEsperandoPiscina, IReadOnlyList<ISujetoIdentificableNpc>, int> dequeuedOLD;

		public event CanLevelUpHandler canDoALevelUp;

		public event Action poolLeveledUp;

		public int GetNivel()
		{
			return memoria.GetNivel(0);
		}

		public void ObtenerNPCsIDs(List<string> resultado)
		{
			memoria.LeerSujetoIDsEnMemoria(resultado);
		}

		public int ObtenerCount()
		{
			return memoria.Count;
		}

		public bool Contiene(ISujetoIdentificableNpc npc)
		{
			string npcID = npc.NpcID.ToString();
			return memoria.Contiene(npcID);
		}

		[Obsolete("solo puede haber un sujeto por piscina id", true)]
		public void Enqueue(IReadOnlyList<ISujetoIdentificableNpc> sujetos, string fromPiscinaID, bool destruirInstanciasAlTerminar)
		{
			for (int i = 0; i < sujetos.Count; i++)
			{
				ISujetoIdentificableNpc sujeto = sujetos[i];
				Enqueue(sujeto, fromPiscinaID, destruirInstanciasAlTerminar);
			}
		}

		public void Enqueue(ISujetoIdentificableNpc sujeto, string fromPiscinaID, bool destruirInstanciasAlTerminar)
		{
			try
			{
				while (Dequeue(fromPiscinaID) != null)
				{
				}
			}
			catch (Exception)
			{
				throw;
			}
			try
			{
				if (string.IsNullOrWhiteSpace(fromPiscinaID))
				{
					throw new NotSupportedException();
				}
				if (sujeto == null)
				{
					Debug.LogWarning("No se pudo añadir sujeto a " + GetType().Name + ". sujeto es nullo", this);
					return;
				}
				if (sujeto as UnityEngine.Object == null)
				{
					Debug.LogWarning("No se pudo añadir sujeto: " + sujeto.NpcID.ToString() + " a " + GetType().Name + ". sujeto no es unity.object", this);
					return;
				}
				string text = sujeto.NpcID.ToString();
				if (memoria.Contiene(text))
				{
					Debug.LogWarning("Esperando Npc ya contiene Npc: " + text, this);
					return;
				}
				if (!memoriaDeSujetos.EsValido(text))
				{
					memoriaDeSujetos.EscribirSujetoEnMemoria(text, sujeto);
					if (!memoriaDeSujetos.EsValido(text))
					{
						Debug.LogError("Esperando Npc , no puede añadir Npc: " + text + ". es invalido", this);
						memoriaDeSujetos.BorrarSujetoDeLaMemoria(text, forzar: false);
						return;
					}
				}
				sujeto.dataContainer.AddData("NPCsFinalesDePiscina", fromPiscinaID);
				memoria.PonerEnMemoriaDePiscina(sujeto);
				memoriaDeSujetos.Escribir_DATA_DeNpcAMemoria(sujeto.NpcID.ToString(), sujeto);
				LevelUp();
			}
			finally
			{
				if (destruirInstanciasAlTerminar)
				{
					sujeto.Destruir();
				}
			}
		}

		public void LevelUp()
		{
			bool canlevelUp = true;
			this.canDoALevelUp?.Invoke(ref canlevelUp, this);
			if (canlevelUp)
			{
				memoria.AddNivel(1);
				this.poolLeveledUp?.Invoke();
			}
		}

		public ISujetoIdentificableNpc Peek(string fromPiscinaID)
		{
			List<string> list = new List<string>();
			memoria.LeerSujetoIDsEnMemoria(list);
			ISujetoIdentificableNpc sujetoIdentificableNpc = null;
			for (int i = 0; i < list.Count; i++)
			{
				string text = list[i];
				if (!(memoriaDeSujetos.LeerData(text, "NPCsFinalesDePiscina") == fromPiscinaID))
				{
					continue;
				}
				if (!memoriaDeSujetos.EsValido(text))
				{
					Debug.LogError("Esperando Npc , contiene Npc invalido: " + text + ". se borrara de la memoria", this);
					memoria.QuitarDeMemoriaDePiscina(text);
					continue;
				}
				try
				{
					sujetoIdentificableNpc = memoria.LeerSujetoEnMemoria(text);
				}
				catch (Exception ex)
				{
					Debug.LogError("Error reading Npc " + text + " from memory", this);
					throw ex;
				}
			}
			if (sujetoIdentificableNpc == null)
			{
				return null;
			}
			Debug.Log("Se encontro Npc finalista de evento id: " + fromPiscinaID + ". sujeto: " + sujetoIdentificableNpc.NpcID.ToString(), this);
			return sujetoIdentificableNpc;
		}

		public ISujetoIdentificableNpc Dequeue(string fromPiscinaID)
		{
			ISujetoIdentificableNpc sujetoIdentificableNpc = Peek(fromPiscinaID);
			if (sujetoIdentificableNpc == null)
			{
				return null;
			}
			memoria.QuitarDeMemoriaDePiscina(sujetoIdentificableNpc.NpcID.ToString());
			return sujetoIdentificableNpc;
		}

		[Obsolete("ya no se necesita hacer Dequeue en lista", true)]
		public void Dequeue(IList<ISujetoIdentificableNpc> result, int count)
		{
			int num = ObtenerCount();
			if (count > num)
			{
				throw new InvalidOperationException();
			}
			List<string> list = new List<string>();
			memoria.LeerSujetoIDsEnMemoria(list);
			list.Shuffle();
			int num2 = count;
			List<ISujetoIdentificableNpc> list2 = new List<ISujetoIdentificableNpc>(count);
			for (int i = 0; i < num2; i++)
			{
				string text = list[i];
				if (!memoriaDeSujetos.EsValido(text))
				{
					Debug.LogError("Esperando Npc , contiene Npc invalido: " + text + ". se borrara de la memoria", this);
					memoria.QuitarDeMemoriaDePiscina(text);
					num2 = Mathf.Min(num, num2 + 1);
					continue;
				}
				string text2 = list[i];
				ISujetoIdentificableNpc sujetoIdentificableNpc;
				try
				{
					sujetoIdentificableNpc = memoria.LeerSujetoEnMemoria(text2);
				}
				catch (Exception ex)
				{
					Debug.LogError("Error reading Npc " + text2 + " from memory", this);
					throw ex;
				}
				if (string.IsNullOrWhiteSpace(sujetoIdentificableNpc.dataContainer.FindData("NPCsFinalesDePiscina")))
				{
					Debug.LogError("Finalista: " + sujetoIdentificableNpc.NpcID.ToString() + " no tiene data de piscina finalista de", this);
				}
				list2.Add(sujetoIdentificableNpc);
			}
			if (list2.Count < count)
			{
				while (list2.Count < count)
				{
					Debug.LogError("Creando NPC desde finaliztas, esto No deberia ocurrir", this);
					list2.Add(productor.ProducirSujetoNpc(dummy: false));
				}
			}
			memoria.QuitarDeMemoriaDePiscina(list2);
			for (int j = 0; j < list2.Count; j++)
			{
				result.Add(list2[j]);
			}
			bool canlevelUp = true;
			this.canDoALevelUp?.Invoke(ref canlevelUp, this);
			if (canlevelUp)
			{
				memoria.AddNivel(1);
			}
			this.dequeuedOLD?.Invoke(this, result as IReadOnlyList<ISujetoIdentificableNpc>, count);
		}

		public void ObtenerTodosLosSujetos(IList<ISujetoIdentificableNpc> sujetosResultado)
		{
			Debug.LogWarning("Metodo Costoso, no usar", this);
			memoria.LeerSujetosEnMemoria(sujetosResultado);
		}

		public ISujetoIdentificableNpc ObtenerSujeto(Guid sujetoID)
		{
			Debug.LogWarning("Metodo Costoso, no usar", this);
			List<ISujetoIdentificableNpc> list = new List<ISujetoIdentificableNpc>();
			ObtenerTodosLosSujetos(list);
			for (int i = 0; i < list.Count; i++)
			{
				ISujetoIdentificableNpc sujetoIdentificableNpc = list[i];
				if (sujetoIdentificableNpc != null && sujetoIdentificableNpc.NpcID == sujetoID)
				{
					return sujetoIdentificableNpc;
				}
			}
			return null;
		}

		protected override void Initiating()
		{
			base.Initiating();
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
		}

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime)
			{
				memoria.Init();
				productor.Init();
			}
		}

		public bool Diferentes()
		{
			if (count == 0)
			{
				throw new NotSupportedException();
			}
			bool argument = false;
			List<string> list = new List<string>();
			ObtenerNPCsIDs(list);
			list.CheckColisionASC(isCollisionDelegate, onCollisionDelegate, ref argument);
			return !argument;
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				editorTimeVisible = false,
				text = "Visualizar Sujetos Esperando"
			};
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
			List<ISujetoIdentificableNpc> source = memoria.LeerSujetosEnMemoria();
			m_sujetosDebug = source.Cast<UnityEngine.Object>().ToList();
		}

		public override SingletonEditorBotones Boton2()
		{
			return new SingletonEditorBotones
			{
				editorTimeVisible = false,
				text = "Dejar de Visualizar Sujetos Esperando"
			};
		}

		public override void Aplicar2()
		{
			base.Aplicar2();
			m_sujetosDebug.ForEach(delegate(UnityEngine.Object t)
			{
				((ISujetoIdentificableNpc)t).Destruir();
			});
			m_sujetosDebug.Clear();
		}

		public override SingletonEditorBotones Boton3()
		{
			return new SingletonEditorBotones
			{
				confirmar = true,
				text = "Inyectar Aleatorio",
				editorTimeVisible = false
			};
		}

		public override void Aplicar3()
		{
			base.Aplicar3();
			ISujetoIdentificableNpc sujetoIdentificableNpc = productor.ProducirSujetoNpc(dummy: false);
			memoriaDeSujetos.EscribirSujetoEnMemoria(sujetoIdentificableNpc.NpcID.ToString(), sujetoIdentificableNpc);
			Enqueue(sujetoIdentificableNpc, typeof(DayOfWeek).GetEnumRandom().ToString(), destruirInstanciasAlTerminar: true);
		}
	}
}
