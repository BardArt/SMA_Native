using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets._ReusableScripts.Memorias.JsonMemorias.Clases
{
	[Serializable]
	public class JsonMemoryNode : IJsonMemoryNode, IMemoryNode<string, string>, IMemoryNodeEvents, IDataContainer<string>, ISerializedDataContainer, IJsonMemoryNodeReadOnly, IMemoryNodeReadOnly<string, string>, IDataContainerReadOnly<string>
	{
		[NonSerialized]
		private IMemoria m_memory;

		[NonSerialized]
		private IJsonMemoryNode m_root;

		[NonSerialized]
		private bool m_isRoot;

		[SerializeField]
		private string m_id;

		[SerializeField]
		private StringKeyStringValueDictionary m_data = new StringKeyStringValueDictionary();

		[SerializeField]
		private List<JsonMemoryNode> m_children = new List<JsonMemoryNode>();

		public string id => m_id;

		public bool isRoot => m_isRoot;

		public IJsonMemoryNode root
		{
			get
			{
				if (!m_isRoot)
				{
					return m_root;
				}
				return this;
			}
		}

		public IMemoria memory
		{
			get
			{
				if (!m_isRoot)
				{
					return m_root.memory;
				}
				return m_memory;
			}
		}

		public IReadOnlyDictionary<string, string> data => m_data;

		public IReadOnlyList<JsonMemoryNode> children => m_children;

		IJsonMemoryNodeReadOnly IJsonMemoryNodeReadOnly.root => (IJsonMemoryNodeReadOnly)root;

		string IMemoryNodeReadOnly<string, string>.nodeID => m_id;

		IReadOnlyList<IMemoryNodeReadOnly<string, string>> IMemoryNodeReadOnly<string, string>.childrenReadOnly => m_children;

		IReadOnlyDictionary<string, string> IMemoryNodeReadOnly<string, string>.data => m_data;

		IReadOnlyList<IMemoryNode<string, string>> IMemoryNode<string, string>.children => m_children;

		IReadOnlyDictionary<string, string> IMemoryNode<string, string>.data => m_data;

		string IMemoryNode<string, string>.nodeID => m_id;

		public event Action<IMemoryNode<string, string>> loaded;

		public event Action<IMemoryNode<string, string>> saving;

		public static JsonMemoryNode ProducirRoot(string id, IMemoria mem)
		{
			if (mem == null)
			{
				throw new ArgumentNullException("mem", "mem null reference.");
			}
			return new JsonMemoryNode(id)
			{
				m_root = null,
				m_memory = mem,
				m_isRoot = true
			};
		}

		public static T ProducirRoot<T>(string id, IMemoria mem) where T : JsonMemoryNode, new()
		{
			if (id == null)
			{
				throw new ArgumentNullException("ID", "ID null reference.");
			}
			if (mem == null)
			{
				throw new ArgumentNullException("mem", "mem null reference.");
			}
			return new T
			{
				m_id = id,
				m_root = null,
				m_isRoot = true,
				m_memory = mem
			};
		}

		protected JsonMemoryNode()
		{
		}

		private JsonMemoryNode(string ID)
		{
			if (ID == null)
			{
				throw new ArgumentNullException("ID", "ID null reference.");
			}
			m_id = ID;
		}

		public JsonMemoryNode(string ID, IJsonMemoryNode Root)
			: this(ID)
		{
			if (Root == null)
			{
				throw new ArgumentNullException("Root", "Root null reference.");
			}
			if (Root.memory == null)
			{
				throw new ArgumentNullException("Root.memory", "Root.memory null reference.");
			}
			m_root = Root;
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
			m_children = new List<JsonMemoryNode>();
		}

		public JsonMemoryNode FindChild(string id)
		{
			for (int i = 0; i < m_children.Count; i++)
			{
				JsonMemoryNode jsonMemoryNode = m_children[i];
				if (jsonMemoryNode.m_id == id)
				{
					return jsonMemoryNode;
				}
			}
			return null;
		}

		public JsonMemoryNode FindChildNotNull(string id)
		{
			JsonMemoryNode jsonMemoryNode = FindChild(id);
			if (jsonMemoryNode != null)
			{
				return jsonMemoryNode;
			}
			jsonMemoryNode = new JsonMemoryNode(id, root);
			m_children.Add(jsonMemoryNode);
			return jsonMemoryNode;
		}

		public void AddChild(JsonMemoryNode child)
		{
			if (child != null)
			{
				if (child.id == null)
				{
					throw new ArgumentNullException("id", "id null reference.");
				}
				m_children.Add(child);
			}
		}

		public bool RemoverChild(IMemoryNode<string, string> child)
		{
			return m_children.Remove(child as JsonMemoryNode);
		}

		public bool RemoverChild(string id)
		{
			JsonMemoryNode jsonMemoryNode = m_children.FirstOrDefault((JsonMemoryNode c) => c.id == id);
			if (jsonMemoryNode != null)
			{
				return RemoverChild(jsonMemoryNode);
			}
			return false;
		}

		public void RemoverChildAll()
		{
			m_children.Clear();
		}

		public void RemoverDataAll()
		{
			m_data.Clear();
		}

		public string Save()
		{
			((IMemoryNodeEvents)this).Saving();
			string result = JsonUtility.ToJson(this);
			((IMemoryNodeEvents)this).Saved();
			return result;
		}

		IMemoryNodeReadOnly<string, string> IMemoryNodeReadOnly<string, string>.FindChildReadOnly(string id)
		{
			return FindChild(id);
		}

		T IMemoryNodeReadOnly<string, string>.FindChildReadOnly<T>(string id)
		{
			return FindChild(id) as T;
		}

		void IMemoryNode<string, string>.Load(string json)
		{
			m_data = new StringKeyStringValueDictionary();
			m_children = new List<JsonMemoryNode>();
			((IMemoryNodeEvents)this).Loading();
			JsonUtility.FromJsonOverwrite(json, this);
			foreach (JsonMemoryNode child in m_children)
			{
				child.SetRootAfterLoadFromJson(this);
			}
			((IMemoryNodeEvents)this).Loaded();
		}

		private void SetRootAfterLoadFromJson(JsonMemoryNode root)
		{
			m_root = root;
			foreach (JsonMemoryNode child in m_children)
			{
				child.SetRootAfterLoadFromJson(root);
			}
		}

		string IMemoryNode<string, string>.Save()
		{
			return Save();
		}

		IMemoryNode<string, string> IMemoryNode<string, string>.FindChild(string id)
		{
			return FindChild(id);
		}

		IMemoryNode<string, string> IMemoryNode<string, string>.FindChildNotNull(string id)
		{
			return FindChildNotNull(id);
		}

		T IMemoryNode<string, string>.FindChild<T>(string id)
		{
			return FindChild(id) as T;
		}

		T IMemoryNode<string, string>.FindChildNotNull<T>(string id)
		{
			return FindChildNotNull(id) as T;
		}

		void IDataContainer<string>.AddData(string id, string data, bool replace)
		{
			AddData(id, data, replace);
		}

		void IMemoryNode<string, string>.AddChild(IMemoryNode<string, string> child)
		{
			AddChild((JsonMemoryNode)child);
		}

		void IMemoryNodeEvents.Loading()
		{
			for (int i = 0; i < children.Count; i++)
			{
				((IMemoryNodeEvents)children[i]).Loading();
			}
		}

		void IMemoryNodeEvents.Loaded()
		{
			for (int i = 0; i < children.Count; i++)
			{
				((IMemoryNodeEvents)children[i]).Loaded();
			}
			this.loaded?.Invoke(this);
		}

		void IMemoryNodeEvents.Saving()
		{
			this.saving?.Invoke(this);
			for (int i = 0; i < children.Count; i++)
			{
				((IMemoryNodeEvents)children[i]).Saving();
			}
		}

		void IMemoryNodeEvents.Saved()
		{
			for (int i = 0; i < children.Count; i++)
			{
				((IMemoryNodeEvents)children[i]).Saved();
			}
		}

		public void DebugPrintDataInstanceID(string contexto)
		{
			int hashCode = RuntimeHelpers.GetHashCode(this);
			Debug.LogError($"{contexto} Node ID: {hashCode}");
		}
	}
}
