using System;
using UnityEngine;

public class ComboBoxAttribute : PropertyAttribute
{
	private Type m_proveedorType;

	public Type proveedorType => m_proveedorType;

	public ComboBoxAttribute(Type ProveedorType)
	{
		m_proveedorType = ProveedorType;
	}
}
