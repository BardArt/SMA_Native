using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

public class StringSelectorAttribute : PropertyAttribute
{
	private Type m_contenerdor;

	private string m_stringSelectorPropiedadName;

	public readonly bool aplicarEnRunTime;

	public readonly string overridenLabel;

	public string rutaCompleta => m_contenerdor.FullName + "." + m_stringSelectorPropiedadName;

	public StringSelectorAttribute(Type contenerdor, string staticPropertyName, string overrideLabel)
	{
		if (overrideLabel == null)
		{
			throw new ArgumentNullException("overrideLabel", "overrideLabel null reference.");
		}
		if (string.IsNullOrEmpty(staticPropertyName))
		{
			throw new ArgumentNullException("  staticPropertyName", "  staticPropertyName null reference.");
		}
		if (contenerdor == null)
		{
			throw new ArgumentNullException("contenerdor", "contenerdor null reference.");
		}
		m_contenerdor = contenerdor;
		m_stringSelectorPropiedadName = staticPropertyName;
		overridenLabel = overrideLabel;
	}

	public StringSelectorAttribute(Type contenerdor, string staticPropertyName)
	{
		if (string.IsNullOrEmpty(staticPropertyName))
		{
			throw new ArgumentNullException("  staticPropertyName", "  staticPropertyName null reference.");
		}
		if (contenerdor == null)
		{
			throw new ArgumentNullException("contenerdor", "contenerdor null reference.");
		}
		m_contenerdor = contenerdor;
		m_stringSelectorPropiedadName = staticPropertyName;
	}

	public StringSelectorAttribute(Type contenerdor, string staticPropertyName, bool aplicarEnRunTime)
		: this(contenerdor, staticPropertyName)
	{
		this.aplicarEnRunTime = aplicarEnRunTime;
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
