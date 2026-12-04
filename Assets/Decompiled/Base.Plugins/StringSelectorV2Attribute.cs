using System;
using UnityEngine;

public class StringSelectorV2Attribute : PropertyAttribute
{
	public static bool flagClearCache;

	private Type m_proveedorType;

	public Type proveedorType => m_proveedorType;

	public StringSelectorV2Attribute(Type ProveedorType)
	{
		m_proveedorType = ProveedorType;
	}
}
