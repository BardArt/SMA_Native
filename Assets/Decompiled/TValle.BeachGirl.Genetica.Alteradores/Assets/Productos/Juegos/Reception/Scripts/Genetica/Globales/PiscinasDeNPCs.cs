using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Plugins.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Genetica.Globales
{
	public sealed class PiscinasDeNPCs : Singleton<PiscinasDeNPCs>, IEnumerable<PiscinaDeNpcsManager>, IEnumerable
	{
		[Serializable]
		[Obsolete]
		public class PiscinaData
		{
		}

		[Serializable]
		[Obsolete("", true)]
		public class PiscinaConfig
		{
			[SerializeField]
			[ReadOnlyUI]
			private int m_count = 10;

			public int count => m_count;
		}

		public const string rutaMemPiscinasExistentes = "root/Piscinas/Existentes/";

		public const string KEY_DATANAME = "KEY";

		public PiscinaDeNpcsManager prefabDePiscina;

		[Obsolete("", true)]
		public PiscinaConfig config = new PiscinaConfig();

		private Dictionary<Guid, PiscinaDeNpcsManager> m_piscinasExistentes = new Dictionary<Guid, PiscinaDeNpcsManager>();

		[ReadOnlyUI]
		[SerializeField]
		private List<PiscinaDeNpcsManager> m_piscinasExistentesList = new List<PiscinaDeNpcsManager>();

		[NonSerialized]
		[Obsolete("", true)]
		private bool m_loadingPiscinas;

		[Obsolete("", true)]
		private bool m_flagGuardarNuevasPiscinasEnMemoria = true;

		[Obsolete("usar indexer PiscinasDeNPCs[i]", true)]
		public IReadOnlyList<PiscinaDeNpcsManager> managersDePiscinasList => m_piscinasExistentesList;

		[Obsolete("usar indexer PiscinasDeNPCs[key]", true)]
		public IReadOnlyDictionary<Guid, PiscinaDeNpcsManager> managersDePiscinas => m_piscinasExistentes;

		public PiscinaDeNpcsManager this[int i]
		{
			get
			{
				if (m_piscinasExistentesList.ContieneIndex(i))
				{
					return m_piscinasExistentesList[i];
				}
				return null;
			}
		}

		public PiscinaDeNpcsManager this[Guid key]
		{
			get
			{
				if (m_piscinasExistentes.TryGetValue(key, out var value))
				{
					return value;
				}
				return null;
			}
		}

		public PiscinaDeNpcsManager this[string id]
		{
			get
			{
				Guid key;
				try
				{
					key = Guid.Parse(id);
				}
				catch (Exception)
				{
					throw;
				}
				return this[key];
			}
		}

		public int cantidadEnMemoria => GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/Piscinas/Existentes/", crear: true).children.Count;

		public int cantidadInstanciadas => m_piscinasExistentes.Count;

		IEnumerator<PiscinaDeNpcsManager> IEnumerable<PiscinaDeNpcsManager>.GetEnumerator()
		{
			return m_piscinasExistentesList.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return m_piscinasExistentesList.GetEnumerator();
		}

		protected override void Initiating()
		{
			base.Initiating();
			if (prefabDePiscina == null)
			{
				throw new ArgumentNullException("prefabDePiscina", "prefabDePiscina null reference.");
			}
		}

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime)
			{
				LoadPiscinas();
			}
		}

		public void DestruirTodasLasInstancias(bool destroirTambienSuejtos)
		{
			foreach (KeyValuePair<Guid, PiscinaDeNpcsManager> piscinasExistente in m_piscinasExistentes)
			{
				piscinasExistente.Value.DestruirPiscina(destroirTambienSuejtos);
			}
			m_piscinasExistentes.Clear();
			m_piscinasExistentesList.Clear();
		}

		public void ReloadPiscinas(bool destroirTambienSuejtos)
		{
			DestruirTodasLasInstancias(destroirTambienSuejtos);
			LoadPiscinas();
		}

		private void LoadPiscinas()
		{
			foreach (IMemoryNode<string, string> child in GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/Piscinas/Existentes/", crear: true).children)
			{
				Guid id;
				try
				{
					id = Guid.Parse(child.nodeID);
				}
				catch (Exception exception)
				{
					Debug.LogWarning("error ahead: no se pudo convertir id de piscina: " + child.nodeID + " a guid");
					Debug.LogException(exception, this);
					ForzarBorrarMemoriaDePiscina(child.nodeID);
					continue;
				}
				instanciarDesdeMemoria(id);
			}
		}

		public PiscinaDeNpcsManager CrearNuevaPiscina(int cantidadDeSujetos, TipoDeRandomizadoParaSujeto? tipoDeRandomizado = null)
		{
			return instanciarNuevaYGuardarEnMemoria(cantidadDeSujetos, tipoDeRandomizado);
		}

		public PiscinaDeNpcsManager LeerOrCreatePiscina(int cantidadDeSujetos)
		{
			Guid result;
			IMemoryNode<string, string> memoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/Piscinas/Existentes/", crear: true).children.FirstOrDefault((IMemoryNode<string, string> par) => !string.IsNullOrEmpty(par.nodeID) && Guid.TryParse(par.nodeID, out result) && !m_piscinasExistentes.ContainsKey(result));
			if (memoryNode != null)
			{
				return instanciarDesdeMemoria(Guid.Parse(memoryNode.nodeID));
			}
			return instanciarNuevaYGuardarEnMemoria(cantidadDeSujetos);
		}

		public PiscinaDeNpcsManager ObtenerOrLoadOrCreatePiscina(Guid id, int cantidadDeSujetos)
		{
			if (m_piscinasExistentes.TryGetValue(id, out var value))
			{
				return value;
			}
			if (GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/Piscinas/Existentes/", crear: true).FindChild(id.ToString()) != null)
			{
				return instanciarDesdeMemoria(id);
			}
			return instanciarNuevaYGuardarEnMemoria(id, cantidadDeSujetos);
		}

		public PiscinaDeNpcsManager LoadOrCreatePiscina(string id, int cantidadDeSujetos)
		{
			Guid id2;
			try
			{
				id2 = Guid.Parse(id);
			}
			catch (Exception)
			{
				throw;
			}
			return ObtenerOrLoadOrCreatePiscina(id2, cantidadDeSujetos);
		}

		[Obsolete("", true)]
		public PiscinaDeNpcsManager LoadPiscinaNotNull()
		{
			throw new NotSupportedException();
		}

		[Obsolete("", true)]
		public PiscinaDeNpcsManager LoadPiscinaNotNull(string id)
		{
			throw new NotSupportedException();
		}

		[Obsolete("", true)]
		public PiscinaDeNpcsManager LoadPiscinaNotNull(Guid id)
		{
			throw new NotSupportedException();
		}

		[Obsolete("", true)]
		public PiscinaDeNpcsManager LoadPiscina(string id)
		{
			throw new NotSupportedException();
		}

		[Obsolete("", true)]
		public PiscinaDeNpcsManager LoadPiscina(Guid id)
		{
			throw new NotSupportedException();
		}

		public void BorrarCompletamentePiscina(PiscinaDeNpcsManager piscina)
		{
			try
			{
				m_piscinasExistentes.Remove(Guid.Parse(piscina.ID));
				m_piscinasExistentesList.Remove(piscina);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
			GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/Piscinas/Existentes/").RemoverChild(piscina.ID);
			Debug.Log("Piscina Borrada En Memoria " + piscina.ID, this);
			piscina.BorrarPiscinaDeMemoria(borrarTambienSuejtos: true);
			piscina.DestruirPiscina(destroirTambienSuejtos: true);
		}

		private void ForzarBorrarMemoriaDePiscina(string piscinaID)
		{
			GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/Piscinas/Existentes/")?.RemoverChild(piscinaID);
			MemoriaDePiscinaDeDeSujetosNpcFemenina.BorrarNPCs(piscinaID, forzar: false);
			MemoriaDePiscinaDeDeSujetosNpcFemenina.BorrarTodasLasIDsDeNPCs(piscinaID);
		}

		[Obsolete("", true)]
		public PiscinaDeNpcsManager InstanciarNuevaPiscina(bool empty)
		{
			throw new NotSupportedException();
		}

		private PiscinaDeNpcsManager instanciarNuevaYGuardarEnMemoria(int cantidadDeSujetos, TipoDeRandomizadoParaSujeto? tipoDeRandomizado = null)
		{
			Guid guid;
			do
			{
				guid = Guid.NewGuid();
			}
			while (m_piscinasExistentes.ContainsKey(guid));
			return instanciarNuevaYGuardarEnMemoria(guid, cantidadDeSujetos, tipoDeRandomizado);
		}

		private PiscinaDeNpcsManager instanciarNuevaYGuardarEnMemoria(Guid id, int cantidadDeSujetos, TipoDeRandomizadoParaSujeto? tipoDeRandomizado = null)
		{
			if (m_piscinasExistentes.ContainsKey(id))
			{
				throw new InvalidOperationException();
			}
			PiscinaDeNpcsManager piscinaDeNpcsManager = UnityEngine.Object.Instantiate(prefabDePiscina, base.transform);
			string text = id.ToString();
			piscinaDeNpcsManager.Init(cantidadDeSujetos, text, text, text, tipoDeRandomizado);
			GlobalSingletonV2<MemoriaJson>.instance.EscribirDeep("root/Piscinas/Existentes/").FindChildNotNull(text);
			Debug.Log("Nueva Piscina Escrita En Memoria " + id.ToString(), this);
			m_piscinasExistentes.Add(id, piscinaDeNpcsManager);
			m_piscinasExistentesList.Add(piscinaDeNpcsManager);
			return piscinaDeNpcsManager;
		}

		private PiscinaDeNpcsManager instanciarDesdeMemoria(Guid id)
		{
			if (m_piscinasExistentes.ContainsKey(id))
			{
				throw new InvalidOperationException();
			}
			string text = id.ToString();
			GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/Piscinas/Existentes/", crear: true).FindChildNotNull(text);
			PiscinaDeNpcsManager piscinaDeNpcsManager = UnityEngine.Object.Instantiate(prefabDePiscina, base.transform);
			piscinaDeNpcsManager.Init(null, text, text, text);
			m_piscinasExistentes.Add(id, piscinaDeNpcsManager);
			m_piscinasExistentesList.Add(piscinaDeNpcsManager);
			return piscinaDeNpcsManager;
		}

		[Obsolete("", true)]
		public PiscinaDeNpcsManager ObtenerPiscinaNotNull(string id)
		{
			throw new NotSupportedException();
		}

		[Obsolete("", true)]
		public PiscinaDeNpcsManager ObtenerPiscinaNotNull(Guid id)
		{
			throw new NotSupportedException();
		}

		public bool ContieneEnMemoria(Guid id)
		{
			return contieneEnMemoria(id.ToString(), id);
		}

		public bool ContieneEnMemoria(string id)
		{
			return contieneEnMemoria(id, null);
		}

		private bool contieneEnMemoria(string id, Guid? ID)
		{
			if (!ID.HasValue)
			{
				try
				{
					ID = Guid.Parse(id);
				}
				catch (Exception)
				{
					throw;
				}
			}
			IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/Piscinas/Existentes/");
			if (jsonMemoryNode == null)
			{
				return false;
			}
			bool num = jsonMemoryNode.FindChild(id) != null;
			bool flag = m_piscinasExistentes.ContainsKey(ID.Value);
			if (num != flag)
			{
				Debug.LogWarning("Piscina No existe en manager o en memoria", this);
			}
			return num;
		}

		public bool EsValida(PiscinaDeNpcsManager piscina)
		{
			Guid key;
			try
			{
				key = Guid.Parse(piscina.ID);
			}
			catch (Exception)
			{
				throw;
			}
			if (!m_piscinasExistentes.ContainsKey(key))
			{
				return false;
			}
			return EsValida(piscina.ID);
		}

		public bool EsValida(Guid id)
		{
			return esValida(id.ToString(), id);
		}

		public bool EsValida(string id)
		{
			return esValida(id, null);
		}

		private bool esValida(string id, Guid? ID)
		{
			if (!ID.HasValue)
			{
				try
				{
					ID = Guid.Parse(id);
				}
				catch (Exception)
				{
					throw;
				}
			}
			if (!contieneEnMemoria(id, ID))
			{
				return false;
			}
			PiscinaDeNpcsManager piscinaDeNpcsManager = instanciarDesdeMemoria(ID.Value);
			if (piscinaDeNpcsManager != null)
			{
				return piscinaDeNpcsManager.NPCsSonValidos();
			}
			return false;
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				text = "Print Piscinas en Memoria",
				editorTimeVisible = false
			};
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = "root/Piscinas/Existentes/";
			foreach (IMemoryNode<string, string> child in GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(nodeRuta).children)
			{
				MonoBehaviour.print("Piscina Existente en memoria: " + child.nodeID);
			}
		}

		public override SingletonEditorBotones Boton2()
		{
			return new SingletonEditorBotones
			{
				text = "InstanciarNuevaPiscina",
				editorTimeVisible = false,
				confirmar = true
			};
		}

		public override void Aplicar2()
		{
			base.Aplicar2();
			CrearNuevaPiscina(10);
		}
	}
}
