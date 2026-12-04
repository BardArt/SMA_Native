using System;
using System.Linq;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.Memorias.JsonMemorias.Clases;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public class MemoriaJsonGenerica<TNode> : MemoriaJsonGenerica where TNode : JsonMemoryNode, new()
	{
		public MemoriaJsonGenerica()
		{
			m_memoria = JsonMemoryNode.ProducirRoot<TNode>("root", this);
		}
	}
	[Serializable]
	public class MemoriaJsonGenerica : IMemoria
	{
		[NonSerialized]
		protected JsonMemoryNode m_memoria;

		public IJsonMemoryNode root => m_memoria;

		public MemoriaJsonGenerica()
		{
			m_memoria = JsonMemoryNode.ProducirRoot("root", this);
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
	}
}
