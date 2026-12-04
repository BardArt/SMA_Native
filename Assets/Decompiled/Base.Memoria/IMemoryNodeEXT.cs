using System;
using System.Globalization;
using Assets._ReusableScripts.Memorias;

public static class IMemoryNodeEXT
{
	public static IMemoryNode<TData, TToLoadData> FindChildNotNull<TData, TToLoadData>(this IMemoryNode<TData, TToLoadData> node, int id)
	{
		return node.FindChildNotNull(id.ToString(CultureInfo.InvariantCulture));
	}

	public static int GetNodeID<TData, TToLoadData>(this IMemoryNode<TData, TToLoadData> node)
	{
		return Convert.ToInt32(node.nodeID, CultureInfo.InvariantCulture);
	}
}
