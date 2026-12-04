using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Memorias.JsonMemorias.Clases;
using Assets._ReusableScripts.Memorias.JsonMemorias.Mapas.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.Memorias.JsonMemorias
{
	public class NodeDeMemoriaBehaviour : CustomMonobehaviour, IJsonMemoryNodeBehaviour, IMemoryNode<string, IJsonMemoryNode>, IMemoryNodeEvents, IDataContainer<string>, ISerializedDataContainer, IJsonMemoryNodeReadOnlyBehaviour, IMemoryNodeReadOnly<string, IJsonMemoryNodeReadOnly>, IDataContainerReadOnly<string>
	{
		[HideInInspector]
		[SerializeField]
		private StringKeyStringValueDictionary m_data = new StringKeyStringValueDictionary();

		[HideInInspector]
		[SerializeField]
		private List<NodeDeMemoriaBehaviour> m_children = new List<NodeDeMemoriaBehaviour>();

		[NonSerialized]
		private IJsonMemoryNode m_node;

		[CoolArrayItem]
		[SerializeField]
		private List<MapaInyectorDeMemoriaString> m_inyectores = new List<MapaInyectorDeMemoriaString>();

		[SerializeField]
		private StringKeyStringValueDictionary m_stringInyectores = new StringKeyStringValueDictionary();

		[SerializeField]
		private StringKeyIntValueDictionary m_intInyectores = new StringKeyIntValueDictionary();

		[SerializeReference]
		private IJsonMemoryNodeBehaviour m_rootBehaviour;

		public string id
		{
			get
			{
				return base.name;
			}
			private set
			{
				base.name = value;
			}
		}

		public IJsonMemoryNode node => m_node;

		public IReadOnlyDictionary<string, string> data => m_data;

		public IReadOnlyList<NodeDeMemoriaBehaviour> children => m_children;

		public bool isRoot => m_rootBehaviour == this;

		public IJsonMemoryNode root => ((NodeDeMemoriaBehaviour)m_rootBehaviour).node;

		IReadOnlyList<IMemoryNode<string, IJsonMemoryNode>> IMemoryNode<string, IJsonMemoryNode>.children => m_children;

		IReadOnlyDictionary<string, string> IMemoryNode<string, IJsonMemoryNode>.data => m_data;

		string IMemoryNode<string, IJsonMemoryNode>.nodeID => id;

		string IMemoryNodeReadOnly<string, IJsonMemoryNodeReadOnly>.nodeID => id;

		IReadOnlyDictionary<string, string> IMemoryNodeReadOnly<string, IJsonMemoryNodeReadOnly>.data => m_data;

		IReadOnlyList<IMemoryNodeReadOnly<string, IJsonMemoryNodeReadOnly>> IMemoryNodeReadOnly<string, IJsonMemoryNodeReadOnly>.childrenReadOnly => m_children;

		public event Action<IMemoryNode<string, IJsonMemoryNode>> loaded;

		public event Action<IMemoryNode<string, IJsonMemoryNode>> saving;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_rootBehaviour = GetRootBehaviour(this);
			if (m_rootBehaviour == null)
			{
				throw new ArgumentNullException("m_rootBehaviour", "m_rootBehaviour null reference.");
			}
		}

		private static IJsonMemoryNodeBehaviour GetRootBehaviour(IJsonMemoryNodeBehaviour self)
		{
			Transform parent = self.transform.parent;
			if (parent != null && parent.TryGetComponent<IJsonMemoryNodeBehaviour>(out var component))
			{
				return GetRootBehaviour(component);
			}
			return self;
		}

		public void AddData(string id, string data, bool replace = true)
		{
			m_data.AddData(id, data, replace);
		}

		public string FindData(string id)
		{
			return m_data.FindData(id);
		}

		public bool RemoverData(string id)
		{
			return m_data.RemoverData(id);
		}

		public void ClearData()
		{
			m_data.ClearData();
		}

		public void ResetMemoria()
		{
			m_data = new StringKeyStringValueDictionary();
			m_children = new List<NodeDeMemoriaBehaviour>();
			InyectExtraData();
		}

		public NodeDeMemoriaBehaviour FindChild(string id)
		{
			return base.transform.Find(id)?.GetComponent<NodeDeMemoriaBehaviour>();
		}

		public NodeDeMemoriaBehaviour FindChildNotNull(string id)
		{
			NodeDeMemoriaBehaviour nodeDeMemoriaBehaviour = FindChild(id);
			if (nodeDeMemoriaBehaviour != null)
			{
				return nodeDeMemoriaBehaviour;
			}
			nodeDeMemoriaBehaviour = base.transform.CreateChild(id).gameObject.AddComponent<NodeDeMemoriaBehaviour>();
			nodeDeMemoriaBehaviour.id = id;
			m_children.Add(nodeDeMemoriaBehaviour);
			return nodeDeMemoriaBehaviour;
		}

		public void AddChild(NodeDeMemoriaBehaviour child)
		{
			if (!(child == null))
			{
				if (child.id == null)
				{
					throw new ArgumentNullException("id", "id null reference.");
				}
				child.transform.parent = base.transform;
				m_children.Add(child);
			}
		}

		public bool RemoverChild(IMemoryNode<string, IJsonMemoryNode> child)
		{
			NodeDeMemoriaBehaviour nodeDeMemoriaBehaviour = child as NodeDeMemoriaBehaviour;
			if (nodeDeMemoriaBehaviour == null)
			{
				return false;
			}
			if (m_children.Remove(nodeDeMemoriaBehaviour))
			{
				nodeDeMemoriaBehaviour.transform.parent = null;
				return true;
			}
			return false;
		}

		public bool RemoverChild(string id)
		{
			NodeDeMemoriaBehaviour nodeDeMemoriaBehaviour = m_children.FirstOrDefault((NodeDeMemoriaBehaviour c) => c.id == id);
			if (nodeDeMemoriaBehaviour != null)
			{
				return RemoverChild(nodeDeMemoriaBehaviour);
			}
			return false;
		}

		private void InyectExtraData()
		{
			InyectData();
			InyectDataInMaps();
		}

		public void Load(IJsonMemoryNode loadData)
		{
			m_node = loadData;
			id = loadData.nodeID;
			m_data = new StringKeyStringValueDictionary();
			m_data.LoadFrom(loadData.data);
			for (int i = 0; i < loadData.children.Count; i++)
			{
				IJsonMemoryNode jsonMemoryNode = (IJsonMemoryNode)loadData.children[i];
				IMemoryNodeEvents memoryNodeEvents2;
				IMemoryNodeEvents memoryNodeEvents = (memoryNodeEvents2 = FindChildNotNull(jsonMemoryNode.nodeID));
				memoryNodeEvents2.Loading();
				((IMemoryNode<string, IJsonMemoryNode>)memoryNodeEvents).Load(jsonMemoryNode);
				memoryNodeEvents2.Loaded();
			}
			this.loaded?.Invoke(this);
		}

		public IJsonMemoryNode Save()
		{
			if (!base.isAwaken)
			{
				ManualAwake();
			}
			m_node = new JsonMemoryNode(id, root);
			foreach (KeyValuePair<string, string> datum in m_data)
			{
				m_node.AddData(datum.Key, datum.Value);
			}
			save();
			return m_node;
		}

		public IJsonMemoryNode Save(IJsonMemoryNode Root)
		{
			if (!base.isAwaken)
			{
				ManualAwake();
			}
			m_node = new JsonMemoryNode(id, Root);
			foreach (KeyValuePair<string, string> datum in m_data)
			{
				m_node.AddData(datum.Key, datum.Value);
			}
			save();
			return m_node;
		}

		public void SaveToNode(IJsonMemoryNode Node)
		{
			if (!base.isAwaken)
			{
				ManualAwake();
			}
			m_node = Node;
			foreach (KeyValuePair<string, string> datum in m_data)
			{
				m_node.AddData(datum.Key, datum.Value);
			}
			save();
		}

		private void save()
		{
			this.saving?.Invoke(this);
			foreach (Transform item in base.transform)
			{
				IMemoryNodeEvents componentNotNull;
				IMemoryNodeEvents memoryNodeEvents = (componentNotNull = item.GetComponentNotNull<NodeDeMemoriaBehaviour>());
				componentNotNull.Saving();
				IJsonMemoryNode child = ((NodeDeMemoriaBehaviour)memoryNodeEvents).Save();
				componentNotNull.Saved();
				m_node.AddChild(child);
			}
		}

		private void InyectData()
		{
			foreach (KeyValuePair<string, string> stringInyectore in m_stringInyectores)
			{
				if (m_data.ContainsKey(stringInyectore.Key))
				{
					m_data[stringInyectore.Key] = stringInyectore.Value;
				}
				else
				{
					m_data.Add(stringInyectore.Key, stringInyectore.Value);
				}
			}
			foreach (KeyValuePair<string, int> intInyectore in m_intInyectores)
			{
				if (m_data.ContainsKey(intInyectore.Key))
				{
					m_data[intInyectore.Key] = intInyectore.Value.ToString();
				}
				else
				{
					m_data.Add(intInyectore.Key, intInyectore.Value.ToString());
				}
			}
		}

		private void InyectDataInMaps()
		{
			foreach (MapaInyectorDeMemoriaString inyectore in m_inyectores)
			{
				if (inyectore == null)
				{
					Debug.LogWarning("mapa inyector es nullo", this);
					continue;
				}
				inyectore.OnLoad();
				foreach (KeyValuePair<string, string> datum in inyectore.data)
				{
					if (m_data.ContainsKey(datum.Key))
					{
						m_data[datum.Key] = datum.Value;
					}
					else
					{
						m_data.Add(datum.Key, datum.Value);
					}
				}
			}
		}

		IMemoryNode<string, IJsonMemoryNode> IMemoryNode<string, IJsonMemoryNode>.FindChild(string id)
		{
			return FindChild(id);
		}

		IMemoryNode<string, IJsonMemoryNode> IMemoryNode<string, IJsonMemoryNode>.FindChildNotNull(string id)
		{
			return FindChildNotNull(id);
		}

		T IMemoryNode<string, IJsonMemoryNode>.FindChild<T>(string id)
		{
			return FindChild(id) as T;
		}

		T IMemoryNode<string, IJsonMemoryNode>.FindChildNotNull<T>(string id)
		{
			return FindChildNotNull(id) as T;
		}

		void IMemoryNode<string, IJsonMemoryNode>.Load(IJsonMemoryNode loadData)
		{
			Load(loadData);
		}

		IJsonMemoryNode IMemoryNode<string, IJsonMemoryNode>.Save()
		{
			return Save();
		}

		void IDataContainer<string>.AddData(string id, string data, bool replace)
		{
			AddData(id, data, replace);
		}

		void IMemoryNode<string, IJsonMemoryNode>.AddChild(IMemoryNode<string, IJsonMemoryNode> child)
		{
			AddChild((NodeDeMemoriaBehaviour)child);
		}

		void IMemoryNodeEvents.Loading()
		{
			InyectExtraData();
		}

		void IMemoryNodeEvents.Loaded()
		{
		}

		void IMemoryNodeEvents.Saving()
		{
			InyectExtraData();
		}

		void IMemoryNodeEvents.Saved()
		{
		}

		IMemoryNodeReadOnly<string, IJsonMemoryNodeReadOnly> IMemoryNodeReadOnly<string, IJsonMemoryNodeReadOnly>.FindChildReadOnly(string id)
		{
			return FindChild(id);
		}

		T IMemoryNodeReadOnly<string, IJsonMemoryNodeReadOnly>.FindChildReadOnly<T>(string id)
		{
			return FindChild(id) as T;
		}

		string IDataContainerReadOnly<string>.FindData(string id)
		{
			return FindData(id);
		}

		public void DebugPrintDataInstanceID(string asdasd)
		{
			throw new NotImplementedException();
		}

		Transform IJsonMemoryNodeBehaviour.transform => base.transform;
	}
}
