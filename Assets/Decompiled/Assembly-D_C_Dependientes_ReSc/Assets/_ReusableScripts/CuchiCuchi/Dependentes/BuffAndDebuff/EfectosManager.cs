using System;
using System.Collections.Generic;
using System.Reflection;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff
{
	[ProveedorEfectosIds("ids")]
	public sealed class EfectosManager : Singleton<EfectosManager>
	{
		[SerializeReference]
		private List<Efecto> m_efectos = new List<Efecto>();

		private Dictionary<string, Efecto> m_dicDeEfectos = new Dictionary<string, Efecto>();

		public static ICollection<string> ids => Singleton<EfectosManager>.instance.m_dicDeEfectos.Keys;

		protected override void InitData(bool esEditorTime)
		{
			base.InitData(esEditorTime);
			m_dicDeEfectos.Clear();
			for (int i = 0; i < m_efectos.Count; i++)
			{
				Efecto efecto = m_efectos[i];
				m_dicDeEfectos.Add(efecto.id, efecto);
			}
		}

		public Efecto GetEfecto(string id)
		{
			if (m_dicDeEfectos.TryGetValue(id, out var value))
			{
				return value;
			}
			Debug.LogError("No se encontro instancia para efeto: " + id);
			return null;
		}

		public void ReCacheEfectos()
		{
			if (!Application.isEditor)
			{
				Debug.LogWarning("No es recomendable llamar esta funcion en build", this);
			}
			m_efectos.Clear();
			Type[] allDerivedTypes = GetAllDerivedTypes(AppDomain.CurrentDomain, typeof(Efecto));
			for (int i = 0; i < allDerivedTypes.Length; i++)
			{
				object obj = Activator.CreateInstance(allDerivedTypes[i]);
				m_efectos.Add((Efecto)obj);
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
