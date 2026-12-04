using System;

public abstract class StringSelectorProveedorAttribute : Attribute
{
	private string m_staticFieldName;

	public string staticFieldName => m_staticFieldName;

	public StringSelectorProveedorAttribute(string StaticFieldName)
	{
		m_staticFieldName = StaticFieldName;
	}
}
