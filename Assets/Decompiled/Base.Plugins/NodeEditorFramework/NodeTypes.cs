using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace NodeEditorFramework
{
	public static class NodeTypes
	{
		public static Dictionary<Node, NodeData> nodes;

		public static void FetchNodes()
		{
			nodes = new Dictionary<Node, NodeData>();
			List<Assembly> list = (from assembly in AppDomain.CurrentDomain.GetAssemblies()
				where assembly.FullName.Contains("Assembly")
				select assembly).ToList();
			if (!list.Contains(Assembly.GetExecutingAssembly()))
			{
				list.Add(Assembly.GetExecutingAssembly());
			}
			foreach (Assembly item in list)
			{
				foreach (Type item2 in from T in item.GetTypes()
					where T.IsClass && !T.IsAbstract && T.IsSubclassOf(typeof(Node))
					select T)
				{
					object[] customAttributes = item2.GetCustomAttributes(typeof(NodeAttribute), inherit: false);
					if (customAttributes != null && customAttributes.Length != 0)
					{
						NodeAttribute nodeAttribute = customAttributes[0] as NodeAttribute;
						if (nodeAttribute == null || !nodeAttribute.hide)
						{
							Node node = ScriptableObject.CreateInstance(item2) as Node;
							node = node.Create(Vector2.zero);
							nodes.Add(node, new NodeData((nodeAttribute == null) ? node.name : nodeAttribute.contextText));
						}
					}
				}
			}
		}

		public static NodeData getNodeData(Node node)
		{
			return nodes[getDefaultNode(node.GetID)];
		}

		public static Node getDefaultNode(string nodeID)
		{
			return nodes.Keys.Single((Node node) => node.GetID == nodeID);
		}

		public static T getDefaultNode<T>() where T : Node
		{
			return nodes.Keys.Single((Node node) => node.GetType() == typeof(T)) as T;
		}
	}
}
