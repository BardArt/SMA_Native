using System;
using UnityEngine;

public class FixedListV2Attribute : PropertyAttribute
{
	private Type m_proveedorType;

	private string m_namesField;

	private string m_dataField;

	public string namesField => m_namesField;

	public string dataField => m_dataField;

	public Type proveedorType => m_proveedorType;

	public FixedListV2Attribute(Type ProveedorType, string namesField, string dataField)
	{
		m_proveedorType = ProveedorType;
		m_namesField = namesField;
		m_dataField = dataField;
	}
}
