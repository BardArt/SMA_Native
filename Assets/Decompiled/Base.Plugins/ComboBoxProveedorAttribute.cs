using System;

public abstract class ComboBoxProveedorAttribute : Attribute
{
	private string m_staticFieldNameDisplay;

	private string m_staticFieldNameID;

	public string staticFieldNameDisplay => m_staticFieldNameDisplay;

	public string staticFieldNameID => m_staticFieldNameID;

	public ComboBoxProveedorAttribute(string StaticFieldNameID, string StaticFieldNameDisplay)
	{
		m_staticFieldNameDisplay = StaticFieldNameDisplay;
		m_staticFieldNameID = StaticFieldNameID;
	}
}
