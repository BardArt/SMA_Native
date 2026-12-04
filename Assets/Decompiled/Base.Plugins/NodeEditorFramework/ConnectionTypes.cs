using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace NodeEditorFramework
{
	public static class ConnectionTypes
	{
		private static Dictionary<string, TypeData> types;

		private static Type NullType => typeof(ConnectionTypes);

		public static Type GetType(string typeName, bool createIfNotDeclared)
		{
			TypeData typeData = GetTypeData(typeName, createIfNotDeclared);
			if (typeData == null)
			{
				return NullType;
			}
			return typeData.Type;
		}

		public static TypeData GetTypeData(string typeName, bool createIfNotDeclared)
		{
			if (types == null || types.Count == 0)
			{
				NodeEditor.ReInit(GUIFunction: false);
			}
			if (!types.TryGetValue(typeName, out var value))
			{
				if (createIfNotDeclared)
				{
					Type type = Type.GetType(typeName);
					if (type == null)
					{
						value = types.First().Value;
						Debug.LogError("No TypeData defined for: " + typeName + " and type could not be found either!");
					}
					else
					{
						value = new TypeData(type);
						types.Add(typeName, value);
					}
				}
				else
				{
					value = types.First().Value;
					Debug.LogError("No TypeData defined for: " + typeName + "!");
				}
			}
			return value;
		}

		public static TypeData GetTypeData(Type type, bool createIfNotDeclared)
		{
			if (types == null || types.Count == 0)
			{
				NodeEditor.ReInit(GUIFunction: false);
			}
			TypeData typeData = types.Values.First((TypeData tData) => tData.Type == type);
			if (typeData == null)
			{
				if (createIfNotDeclared)
				{
					typeData = new TypeData(type);
					types.Add(type.FullName, typeData);
				}
				else
				{
					typeData = types.First().Value;
					Debug.LogError("No TypeData defined for: " + type.FullName + "!");
				}
			}
			return typeData;
		}

		internal static void FetchTypes()
		{
			types = new Dictionary<string, TypeData> { 
			{
				"None",
				new TypeData()
			} };
			foreach (Assembly item in from assembly in AppDomain.CurrentDomain.GetAssemblies()
				where assembly.FullName.Contains("Assembly")
				select assembly)
			{
				foreach (Type item2 in new List<Type>(from T in item.GetTypes()
					where T.IsClass && !T.IsAbstract && T.GetInterface(typeof(IConnectionTypeDeclaration).FullName) != null
					select T))
				{
					if (!(item.CreateInstance(item2.FullName) is IConnectionTypeDeclaration connectionTypeDeclaration))
					{
						throw new UnityException("Error with Type Declaration " + item2.FullName);
					}
					types.Add(connectionTypeDeclaration.Identifier, new TypeData(connectionTypeDeclaration));
				}
			}
		}
	}
}
