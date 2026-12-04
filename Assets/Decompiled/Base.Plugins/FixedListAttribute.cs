using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

public class FixedListAttribute : PropertyAttribute
{
	private Type m_contenerdor;

	private string m_stringSelectorPropiedadName;

	private string m_namesField;

	private string m_dataField;

	public string namesField => m_namesField;

	public string dataField => m_dataField;

	public string rutaCompleta => m_contenerdor.FullName + "." + m_stringSelectorPropiedadName;

	public FixedListAttribute(Type contenerdor, string propiedadConItems, string namesField, string dataField)
	{
		if (string.IsNullOrEmpty(propiedadConItems))
		{
			throw new ArgumentNullException("  staticPropertyName", "  staticPropertyName null reference.");
		}
		if (contenerdor == null)
		{
			throw new ArgumentNullException("contenerdor", "contenerdor null reference.");
		}
		m_contenerdor = contenerdor;
		m_stringSelectorPropiedadName = propiedadConItems;
		m_namesField = namesField;
		m_dataField = dataField;
	}

	public IList ObtenerLista()
	{
		if (string.IsNullOrEmpty(m_stringSelectorPropiedadName))
		{
			throw new ArgumentNullException("m_stringSelectorPropiedadName", "m_stringSelectorPropiedadName null reference.");
		}
		if (m_contenerdor == null)
		{
			throw new ArgumentNullException("contenerdor", "contenerdor null reference.");
		}
		PropertyInfo property = m_contenerdor.GetProperty(m_stringSelectorPropiedadName, BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
		if (property == null)
		{
			throw new ArgumentNullException("propiedad", "propiedad de nombre: " + m_stringSelectorPropiedadName + " de Tipo: " + m_contenerdor.Name + " null reference.");
		}
		object value;
		try
		{
			value = property.GetValue(null, null);
		}
		catch (Exception ex)
		{
			throw ex;
		}
		if (value == null)
		{
			throw new ArgumentNullException("valorDeLaPropiedad", "valorDeLaPropiedad de nombre: " + m_stringSelectorPropiedadName + " de Tipo: " + m_contenerdor.Name + " null reference.");
		}
		if (!(value is IList result))
		{
			throw new ArgumentNullException("lista", "Propiedad: " + m_stringSelectorPropiedadName + " de Tipo: " + m_contenerdor.Name + " no es de tipo lista.");
		}
		return result;
	}

	public bool TryObtenerLista(out IList lista, out string error)
	{
		try
		{
			lista = ObtenerLista();
			error = null;
			return true;
		}
		catch (Exception ex)
		{
			lista = null;
			error = ex.Message;
			return false;
		}
	}
}
