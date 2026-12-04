using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.Base.BeachGirl.Mapas.Materiales.Runtime
{
	public static class TextureFieldMaterialLoader
	{
		private static List<int> m_TempFields = new List<int>();

		private static List<string> m_Tempmaterials = new List<string>();

		public static void LoadOnFemale(string rendererName, string materialName, Animator anim, Texture textura, int field, ICollection<string> ignorarMateriales = null)
		{
			try
			{
				m_TempFields.Add(field);
				m_Tempmaterials.Add(materialName);
				LoadOnFemale(rendererName, m_Tempmaterials, anim, textura, m_TempFields, ignorarMateriales);
			}
			finally
			{
				m_TempFields.Clear();
				m_Tempmaterials.Clear();
			}
		}

		public static void LoadOnFemale(string rendererName, IReadOnlyList<string> materialsNames, Animator anim, Texture textura, IList<int> fields, ICollection<string> ignorarMateriales = null)
		{
			if (anim == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			if (textura == null)
			{
				Debug.LogError("No se puede cargar una textura a material q es null", anim);
				return;
			}
			string aName = MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerValorDeField(rendererName);
			Transform transform = anim.transform.FindDeepChild(aName);
			if (transform == null)
			{
				return;
			}
			Renderer component = transform.GetComponent<Renderer>();
			if (component == null)
			{
				return;
			}
			for (int i = 0; i < materialsNames.Count; i++)
			{
				string text = materialsNames[i];
				if (ignorarMateriales != null && ignorarMateriales.Contains(text))
				{
					continue;
				}
				string matN = MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.ObtenerValorDeField(text);
				Material material = component.sharedMaterials.FirstOrDefault((Material m) => m.name.StartsWith(matN, StringComparison.Ordinal));
				if (material == null)
				{
					continue;
				}
				for (int num = 0; num < fields.Count; num++)
				{
					int nameID = fields[num];
					if (!material.HasProperty(nameID))
					{
						Debug.LogError("material: " + text + " no contiene field: " + nameID, anim);
					}
					else
					{
						material.SetTexture(nameID, textura);
					}
				}
			}
		}

		public static Renderer GetFemaleRenderer(string rendererName, Animator anim)
		{
			if (anim == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			string aName = MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerValorDeField(rendererName);
			Transform transform = anim.transform.FindDeepChild(aName);
			if (transform == null)
			{
				return null;
			}
			return transform.GetComponent<Renderer>();
		}

		public static Material GetFemaleMaterial(string rendererName, string materialsName, Animator anim)
		{
			if (anim == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			string aName = MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerValorDeField(rendererName);
			Transform transform = anim.transform.FindDeepChild(aName);
			if (transform == null)
			{
				return null;
			}
			Renderer component = transform.GetComponent<Renderer>();
			if (component == null)
			{
				return null;
			}
			string matN = MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.ObtenerValorDeField(materialsName);
			return component.sharedMaterials.FirstOrDefault((Material m) => m.name.StartsWith(matN, StringComparison.Ordinal));
		}
	}
}
