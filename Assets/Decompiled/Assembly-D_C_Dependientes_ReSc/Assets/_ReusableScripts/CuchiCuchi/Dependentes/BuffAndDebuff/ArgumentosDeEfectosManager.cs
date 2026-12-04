using System;
using System.Collections.Generic;
using System.Reflection;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff
{
	[ProveedorArgumentoDeEfectosIds("ids")]
	public sealed class ArgumentosDeEfectosManager : Singleton<ArgumentosDeEfectosManager>
	{
		[SerializeField]
		private List<SerializableType> m_argumentosTipos = new List<SerializableType>();

		private Dictionary<string, SerializableType> m_dicDeEfectos = new Dictionary<string, SerializableType>();

		public static ICollection<string> ids => Singleton<ArgumentosDeEfectosManager>.instance.m_dicDeEfectos.Keys;

		protected override void InitData(bool esEditorTime)
		{
			base.InitData(esEditorTime);
			m_dicDeEfectos.Clear();
			for (int i = 0; i < m_argumentosTipos.Count; i++)
			{
				SerializableType serializableType = m_argumentosTipos[i];
				m_dicDeEfectos.Add(serializableType.type.Name, serializableType);
			}
		}

		public Type GetArgumentoType(string id)
		{
			if (m_dicDeEfectos.TryGetValue(id, out var value))
			{
				return value.type;
			}
			Debug.LogError("No se encontro typo para argumento: " + id);
			return null;
		}

		public bool TryInstantiateArg<T>(string id, out T instance) where T : class
		{
			instance = null;
			Type argumentoType = GetArgumentoType(id);
			if (argumentoType == null)
			{
				return false;
			}
			instance = Activator.CreateInstance(argumentoType) as T;
			return instance != null;
		}

		public void ReCacheEfectos()
		{
			if (!Application.isEditor)
			{
				Debug.LogWarning("No es recomendable llamar esta funcion en build", this);
			}
			m_argumentosTipos.Clear();
			Type[] allDerivedTypes = GetAllDerivedTypes(AppDomain.CurrentDomain, typeof(ArgumentoDeEfecto));
			foreach (Type type in allDerivedTypes)
			{
				m_argumentosTipos.Add(type);
			}
			StringSelectorV2Attribute.flagClearCache = true;
		}

		private static Type[] GetAllDerivedTypes(AppDomain aAppDomain, Type aType)
		{
			List<Type> list = new List<Type>();
			Assembly[] assemblies = aAppDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				Type[] types = assemblies[i].GetTypes();
				foreach (Type type in types)
				{
					if (!type.IsAbstract && type.IsSubclassOf(aType))
					{
						list.Add(type);
					}
				}
			}
			return list.ToArray();
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
			ReCacheEfectos();
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				text = "Refresh Cache De Efectos",
				playTimeVisible = false
			};
		}
	}
}
