using System;
using UnityEngine;

[Serializable]
public class SerializableType
{
	[SerializeField]
	private string m_assemblyQualifiedName;

	[NonSerialized]
	private Type m_type;

	public string assemblyQualifiedName => m_assemblyQualifiedName;

	public Type type
	{
		get
		{
			bool flag = string.IsNullOrEmpty(m_assemblyQualifiedName);
			if (flag || m_assemblyQualifiedName == "(None)")
			{
				m_type = null;
			}
			else if (m_type == null && !flag)
			{
				m_type = Type.GetType(m_assemblyQualifiedName);
			}
			return m_type;
		}
		set
		{
			m_type = value;
			m_assemblyQualifiedName = GetClassRef(value);
		}
	}

	public static string GetClassRef(Type type)
	{
		if (type != null)
		{
			return type.AssemblyQualifiedName;
		}
		return null;
	}

	public SerializableType()
	{
	}

	public SerializableType(string assemblyQualifiedClassName)
	{
		type = ((!string.IsNullOrEmpty(assemblyQualifiedClassName)) ? Type.GetType(assemblyQualifiedClassName) : null);
		if (type == null)
		{
			throw new ArgumentNullException("type", "type null reference.");
		}
	}

	public SerializableType(Type Type)
	{
		type = Type;
	}

	public static implicit operator Type(SerializableType typeReference)
	{
		return typeReference.type;
	}

	public static implicit operator SerializableType(Type type)
	{
		return new SerializableType(type);
	}

	public override string ToString()
	{
		if (!(type != null))
		{
			return "(None)";
		}
		return type.FullName;
	}
}
