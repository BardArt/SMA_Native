using System;
using System.Linq;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.Memorias.JsonMemorias.Clases;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public sealed class MemoriaJson : GlobalSingletonV2<MemoriaJson>, IMemoria
	{
		[ReadOnlyUI]
		[SerializeField]
		private bool m_isLoadedFromDisk;

		[SerializeField]
		private NodeDeMemoriaBehaviour m_rootInitialMemory;

		[NonSerialized]
		private JsonMemoryNode m_memoria;

		[TextArea]
		[SerializeField]
		private string m_jsonInyect;

		[SerializeField]
		private string m_InyectFile;

		public string pathDebug = "Assets/DEBUG_PRINT/MemoryDump.txt";

		public bool isLoadedFromDisk => m_isLoadedFromDisk;

		public IJsonMemoryNode root => m_memoria;

		public event Action<MemoriaJson> savingToDisk;

		public event Action<MemoriaJson> justLoadedFromDisk;

		public event Action<MemoriaJson> loadedFromDisk;

		public event Action<MemoriaJson> onResetMemory;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void OnJuegoLanzado()
		{
			SingletonV2<MemoriaJson>.Iniciar();
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void BeforeJuegoLanzado()
		{
			SingletonV2<MemoriaJson>.Finalizar();
		}

		protected override void BeforeInitData()
		{
			InitMemory();
		}

		private void InitMemory()
		{
			if (m_rootInitialMemory == null)
			{
				m_rootInitialMemory = base.transform.GetComponentInChildren<NodeDeMemoriaBehaviour>();
				if (m_rootInitialMemory == null)
				{
					m_rootInitialMemory = base.transform.CreateChild("root").gameObject.AddComponent<NodeDeMemoriaBehaviour>();
				}
			}
			m_memoria = JsonMemoryNode.ProducirRoot("root", this);
			m_rootInitialMemory.Load(m_memoria);
			m_rootInitialMemory.SaveToNode(m_memoria);
			InyectJson(m_jsonInyect);
			m_jsonInyect = string.Empty;
			InyectJsonFile(m_InyectFile);
			m_InyectFile = string.Empty;
		}

		private void InyectJson(string jsonInyect)
		{
			if (!string.IsNullOrWhiteSpace(jsonInyect))
			{
				((IMemoryNode<string, string>)m_memoria).Load(jsonInyect);
			}
		}

		private void InyectJsonFile(string InyectFile)
		{
			if (!string.IsNullOrWhiteSpace(InyectFile))
			{
				string loadData = SaveLoadJson.CargarDebugInyect(InyectFile);
				((IMemoryNode<string, string>)m_memoria).Load(loadData);
			}
		}

		protected override void InitData(bool esEditorTime)
		{
		}

		public IJsonMemoryNode EscribirDeep(string nodeRuta)
		{
			return LeerDeep(nodeRuta, crear: true);
		}

		public IJsonMemoryNode LeerDeep(string nodeRuta, bool crear = false)
		{
			string[] array = nodeRuta.Split('/');
			IJsonMemoryNode node = m_memoria;
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				if ((i != 0 || !(text == "root") || !(node.nodeID == text)) && !string.IsNullOrEmpty(text))
				{
					Leer(text, ref node, crear);
					if (node == null)
					{
						return null;
					}
				}
			}
			return node;
		}

		public void Leer(string nodeId, ref IJsonMemoryNode node, bool crear = false)
		{
			if (nodeId == null || node == null)
			{
				throw new NotSupportedException();
			}
			if (!(string.Empty == nodeId))
			{
				if (!crear)
				{
					node = (IJsonMemoryNode)node.FindChild(nodeId);
				}
				else
				{
					node = (IJsonMemoryNode)node.FindChildNotNull(nodeId);
				}
			}
		}

		public IJsonMemoryNode RemoverDeep(string nodeRuta)
		{
			string[] array = nodeRuta.Split('/');
			if (array.Length <= 1)
			{
				Debug.LogWarning("Rota: " + nodeRuta + ", es muy corta. Remover directamente");
			}
			IJsonMemoryNode node = m_memoria;
			for (int i = 0; i < array.Length - 1; i++)
			{
				string text = array[i];
				if ((i != 0 || !(text == "root") || !(node.nodeID == text)) && !string.IsNullOrEmpty(text))
				{
					Leer(text, ref node);
					if (node == null)
					{
						return null;
					}
				}
			}
			if (node != null)
			{
				return Remover(array.Last(), node);
			}
			return null;
		}

		public IJsonMemoryNode Remover(string nodeId, IJsonMemoryNode parent)
		{
			if (nodeId == null)
			{
				throw new NotSupportedException();
			}
			if (string.Empty == nodeId)
			{
				return null;
			}
			if (parent == null)
			{
				parent = m_memoria;
			}
			IJsonMemoryNode jsonMemoryNode = (IJsonMemoryNode)parent.FindChild(nodeId);
			if (jsonMemoryNode != null)
			{
				parent.RemoverChild(jsonMemoryNode);
			}
			return jsonMemoryNode;
		}

		protected override void OnAwake()
		{
		}

		protected override void OnGlobalizado()
		{
		}

		public void LoadFromDiskMasReciente()
		{
			if (SaveLoadJson.ExisteAny_VerisonDos(out var version))
			{
				if (version != 2)
				{
					throw new InvalidOperationException();
				}
				string loadData = SaveLoadJson.CargarMasReciente(GameFolders.Tipo.saveV2);
				((IMemoryNode<string, string>)m_memoria).Load(loadData);
			}
			m_isLoadedFromDisk = true;
			this.justLoadedFromDisk?.Invoke(this);
			this.loadedFromDisk?.Invoke(this);
		}

		public void LoadFromDisk(string archivo)
		{
			if (SaveLoadJson.Existe_VerisonDos(archivo, out var version))
			{
				if (version != 2)
				{
					throw new InvalidOperationException();
				}
				string loadData = SaveLoadJson.CargarV2(archivo);
				((IMemoryNode<string, string>)m_memoria).Load(loadData);
			}
			m_isLoadedFromDisk = true;
			this.justLoadedFromDisk?.Invoke(this);
			this.loadedFromDisk?.Invoke(this);
		}

		public void SaveToDisk(string archivo)
		{
			this.savingToDisk?.Invoke(this);
			string data = m_memoria.Save();
			SaveLoadJson.Guardar2(archivo, data);
		}

		public void ResetLoadedMemoria()
		{
			m_memoria.ResetMemoria();
			m_isLoadedFromDisk = false;
			InitMemory();
			this.onResetMemory?.Invoke(this);
		}

		public void LoadFromDiskDefaultFile()
		{
			LoadFromDisk("Default");
		}

		public void SaveToDiskDefaultFile()
		{
			SaveToDisk("Default");
		}

		public bool ExisteDefaultFile(out int version)
		{
			return SaveLoadJson.Existe_VerisonDos("Default", out version);
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				text = "Save To: Debug File",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			SaveToDisk("DEBUG");
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				text = "Load Desde Memoria",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				text = "Save a Memoria",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			SaveToDiskDefaultFile();
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				text = "Print Memoria",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
			HandleTextFile.WriteTextFile(pathDebug, JsonUtility.ToJson(m_memoria, prettyPrint: true));
			MonoBehaviour.print("Memory Dumped");
		}

		protected override CustomMonobehaviourBotonConfig Boton6()
		{
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				text = "Inyect Json",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar6()
		{
			base.OnAplicar6();
			InyectJson(m_jsonInyect);
			m_jsonInyect = string.Empty;
			InyectJsonFile(m_InyectFile);
			m_InyectFile = string.Empty;
		}

		protected override CustomMonobehaviourBotonConfig Boton5()
		{
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				text = "Clear Inyect Json",
				playTimeVisible = false
			};
		}

		protected override void OnAplicar5()
		{
			base.OnAplicar5();
			m_jsonInyect = string.Empty;
		}
	}
}
