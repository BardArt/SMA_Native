using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	public class ValoresFlotantesMateriales
	{
		public static void LoadDefaultAlpha(Material mat, int fieldID, BaseFlotanteSingleLayer valor, Component instance)
		{
			if (!(mat == null))
			{
				if (!mat.HasProperty(fieldID))
				{
					Debug.LogWarning("Material: " + mat.name + ". no contiene fieldID: " + fieldID, instance);
				}
				else
				{
					valor.InitBase(mat.GetColor(fieldID).a);
				}
			}
		}

		public static void LoadDefaultColor(Material mat, int fieldID, ValorDeColorHSV valor, Component instance)
		{
			if (!(mat == null))
			{
				if (!mat.HasProperty(fieldID))
				{
					Debug.LogWarning("Material: " + mat.name + ". no contiene fieldID: " + fieldID, instance);
					return;
				}
				Color color = mat.GetColor(fieldID);
				valor.InitBase(color);
			}
		}

		public static void LoadDefaultFloat(Material mat, int fieldID, ValorFlotante valor, Component instance)
		{
			if (!(mat == null))
			{
				if (!mat.HasProperty(fieldID))
				{
					Debug.LogWarning("Material: " + mat.name + ". no contiene fieldID: " + fieldID, instance);
					return;
				}
				float val = mat.GetFloat(fieldID);
				valor.InitBase(val);
			}
		}

		public static void LoadDefaultTexxScale(Material mat, int fieldID, ValorFlotanteDoble valor, Component instance)
		{
			if (!(mat == null))
			{
				if (!mat.HasProperty(fieldID))
				{
					Debug.LogWarning("Material: " + mat.name + ". no contiene fieldID: " + fieldID, instance);
					return;
				}
				Vector2 textureScale = mat.GetTextureScale(fieldID);
				valor.InitBase(textureScale.x);
				valor.InitBase2(textureScale.y);
			}
		}

		public static void Set(Material material, int fieldID, Color color, Component instance)
		{
			if (!(material == null))
			{
				if (!material.HasProperty(fieldID))
				{
					Debug.LogWarning("Material: " + material.name + ". no contiene fieldID: " + fieldID, instance);
				}
				else
				{
					material.SetColor(fieldID, color);
				}
			}
		}

		public static void SetTexxScale(Material material, int fieldID, Vector2 scale, Component instance)
		{
			if (!(material == null))
			{
				if (!material.HasProperty(fieldID))
				{
					Debug.LogWarning("Material: " + material.name + ". no contiene fieldID: " + fieldID, instance);
				}
				else
				{
					material.SetTextureScale(fieldID, scale);
				}
			}
		}

		public static void Set(Material material, int fieldID, float valor, Component instance)
		{
			if (!(material == null))
			{
				if (!material.HasProperty(fieldID))
				{
					Debug.LogWarning("Material: " + material.name + ". no contiene fieldID: " + fieldID, instance);
				}
				else
				{
					material.SetFloat(fieldID, valor);
				}
			}
		}

		public static void SetAlpha(Material material, int fieldID, float valor, Component instance)
		{
			if (!(material == null))
			{
				if (!material.HasProperty(fieldID))
				{
					Debug.LogWarning("Material: " + material.name + ". no contiene fieldID: " + fieldID, instance);
					return;
				}
				Color color = GetColor(material, fieldID, instance);
				color.a = valor;
				material.SetColor(fieldID, color);
			}
		}

		public static void Set(List<Material> materiales, int fieldID, Color color, Component instance)
		{
			for (int i = 0; i < materiales.Count; i++)
			{
				Set(materiales[i], fieldID, color, instance);
			}
		}

		public static void SetColorIgnoreAlpha(List<Material> materiales, int fieldID, Color color, Component instance)
		{
			for (int i = 0; i < materiales.Count; i++)
			{
				Material material = materiales[i];
				Color color2 = GetColor(material, fieldID, instance);
				Color color3 = color;
				color3.a = color2.a;
				Set(material, fieldID, color3, instance);
			}
		}

		public static void Set(List<Material> materiales, int fieldID, float valor, Component instance, Material ignorar = null)
		{
			for (int i = 0; i < materiales.Count; i++)
			{
				Material material = materiales[i];
				if (!(material == ignorar))
				{
					Set(material, fieldID, valor, instance);
				}
			}
		}

		public static Color GetPromedioColor(List<Material> materiales, int fieldID, Component instance)
		{
			Color color = default(Color);
			int num = 0;
			for (int i = 0; i < materiales.Count; i++)
			{
				Material material = materiales[i];
				if (!material.HasProperty(fieldID))
				{
					Debug.LogWarning("Material: " + material.name + ". no contiene fieldID: " + fieldID, instance);
					continue;
				}
				num++;
				color += material.GetColor(fieldID);
			}
			if (num == 0)
			{
				return Color.black;
			}
			return color / num;
		}

		public static float GetPromedioFloat(List<Material> materiales, int fieldID, Component instance, ICollection<Material> ignorar = null)
		{
			float num = 0f;
			int num2 = 0;
			for (int i = 0; i < materiales.Count; i++)
			{
				Material material = materiales[i];
				if (ignorar == null || !ignorar.Contains(material))
				{
					if (!material.HasProperty(fieldID))
					{
						Debug.LogWarning("Material: " + material.name + ". no contiene fieldID: " + fieldID, instance);
						continue;
					}
					num2++;
					num += material.GetFloat(fieldID);
				}
			}
			if (num2 == 0)
			{
				return 0f;
			}
			return num / (float)num2;
		}

		public static float GetFloat(Material materiales, int fieldID, Component instance)
		{
			float num = 0f;
			if (materiales == null)
			{
				return num;
			}
			if (!materiales.HasProperty(fieldID))
			{
				Debug.LogWarning("Material: " + materiales.name + ". no contiene fieldID: " + fieldID, instance);
			}
			return num + materiales.GetFloat(fieldID);
		}

		public static float GetFloatAlpha(Material materiales, int fieldID, Component instance)
		{
			if (!materiales.HasProperty(fieldID))
			{
				Debug.LogWarning("Material: " + materiales.name + ". no contiene fieldID: " + fieldID, instance);
			}
			return materiales.GetColor(fieldID).a;
		}

		public static Color GetColor(Material materiales, int fieldID, Component instance)
		{
			if (!materiales.HasProperty(fieldID))
			{
				Debug.LogWarning("Material: " + materiales.name + ". no contiene fieldID: " + fieldID, instance);
			}
			return materiales.GetColor(fieldID);
		}
	}
}
