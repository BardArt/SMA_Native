using System;
using UnityEngine;

namespace Assets.Base.Plugins.Runtime
{
	public static class ItemQualityEXT
	{
		public static ItemQuality DesPolarize(this int polar)
		{
			return (ItemQuality)(polar + 7);
		}

		public static float Promediar(this ItemQuality itemQuality1, ItemQuality itemQuality2)
		{
			float num = (float)itemQuality1;
			float num2 = (float)itemQuality2;
			return (num + num2) / 2f;
		}

		public static float Promediar(this ItemQuality itemQuality1, ItemQuality itemQuality2, ItemQuality itemQuality3)
		{
			float num = (float)itemQuality1;
			float num2 = (float)itemQuality2;
			float num3 = (float)itemQuality3;
			return (num + num2 + num3) / 3f;
		}

		public static float Promediar(this ItemQuality itemQuality1, ItemQuality itemQuality2, ItemQuality itemQuality3, ItemQuality itemQuality4)
		{
			float num = (float)itemQuality1;
			float num2 = (float)itemQuality2;
			float num3 = (float)itemQuality3;
			float num4 = (float)itemQuality4;
			return (num + num2 + num3 + num4) / 4f;
		}

		public static float Promediar(this ItemQuality itemQuality1, ItemQuality itemQuality2, ItemQuality itemQuality3, ItemQuality itemQuality4, ItemQuality itemQuality5)
		{
			float num = (float)itemQuality1;
			float num2 = (float)itemQuality2;
			float num3 = (float)itemQuality3;
			float num4 = (float)itemQuality4;
			float num5 = (float)itemQuality5;
			return (num + num2 + num3 + num4 + num5) / 5f;
		}

		public static float Promediar(this ItemQuality itemQuality1, ItemQuality itemQuality2, ItemQuality itemQuality3, ItemQuality itemQuality4, ItemQuality itemQuality5, ItemQuality itemQuality6)
		{
			float num = (float)itemQuality1;
			float num2 = (float)itemQuality2;
			float num3 = (float)itemQuality3;
			float num4 = (float)itemQuality4;
			float num5 = (float)itemQuality5;
			float num6 = (float)itemQuality6;
			return (num + num2 + num3 + num4 + num5 + num6) / 6f;
		}

		public static float Promediar(this ItemQuality itemQuality1, params ItemQuality[] others)
		{
			float num = (float)itemQuality1;
			for (int i = 0; i < others.Length; i++)
			{
				num += (float)others[i];
			}
			return num / (float)(others.Length + 1);
		}

		public static ItemQuality Combinar(this ItemQuality itemQuality1, ItemQuality itemQuality2)
		{
			float num = (float)itemQuality1;
			float num2 = (float)itemQuality2;
			return (ItemQuality)Mathf.RoundToInt((num + num2) / 2f);
		}

		public static ItemQuality Combinar(this ItemQuality itemQuality1, ItemQuality itemQuality2, ItemQuality itemQuality3)
		{
			float num = (float)itemQuality1;
			float num2 = (float)itemQuality2;
			float num3 = (float)itemQuality3;
			return (ItemQuality)Mathf.RoundToInt((num + num2 + num3) / 3f);
		}

		public static ItemQuality Combinar(this ItemQuality itemQuality1, ItemQuality itemQuality2, ItemQuality itemQuality3, ItemQuality itemQuality4)
		{
			float num = (float)itemQuality1;
			float num2 = (float)itemQuality2;
			float num3 = (float)itemQuality3;
			float num4 = (float)itemQuality4;
			return (ItemQuality)Mathf.RoundToInt((num + num2 + num3 + num4) / 4f);
		}

		public static ItemQuality Combinar(this ItemQuality itemQuality1, ItemQuality itemQuality2, ItemQuality itemQuality3, ItemQuality itemQuality4, ItemQuality itemQuality5)
		{
			float num = (float)itemQuality1;
			float num2 = (float)itemQuality2;
			float num3 = (float)itemQuality3;
			float num4 = (float)itemQuality4;
			float num5 = (float)itemQuality5;
			return (ItemQuality)Mathf.RoundToInt((num + num2 + num3 + num4 + num5) / 5f);
		}

		public static ItemQuality Combinar(this ItemQuality itemQuality1, ItemQuality itemQuality2, ItemQuality itemQuality3, ItemQuality itemQuality4, ItemQuality itemQuality5, ItemQuality itemQuality6)
		{
			float num = (float)itemQuality1;
			float num2 = (float)itemQuality2;
			float num3 = (float)itemQuality3;
			float num4 = (float)itemQuality4;
			float num5 = (float)itemQuality5;
			float num6 = (float)itemQuality6;
			return (ItemQuality)Mathf.RoundToInt((num + num2 + num3 + num4 + num5 + num6) / 6f);
		}

		public static ItemQuality Combinar(this ItemQuality itemQuality1, params ItemQuality[] others)
		{
			float num = (float)itemQuality1;
			for (int i = 0; i < others.Length; i++)
			{
				num += (float)others[i];
			}
			return (ItemQuality)Mathf.RoundToInt(num / (float)(others.Length + 1));
		}

		public static Color GetColorParaFondoNegro(this ItemQuality itemQuality)
		{
			return Color.Lerp(itemQuality.GetColor(), Color.white, 0.333f);
		}

		public static Color GetColor(this ItemQuality itemQuality)
		{
			switch (itemQuality)
			{
			case ItemQuality.Doomed:
				return new Color(0.18f, 0.31f, 0.31f);
			case ItemQuality.Cursed:
				return new Color(0.38f, 0f, 0f);
			case ItemQuality.Haunted:
				return new Color(0.2f, 0f, 0.4f);
			case ItemQuality.Brittle:
				return Color.Lerp(Color.black, Color.grey, 0.666f);
			case ItemQuality.Defective:
				return new Color(0.4f, 0.13f, 0.13f);
			case ItemQuality.None:
			case ItemQuality.Poor:
				return Color.grey;
			case ItemQuality.Common:
				return Color.white;
			case ItemQuality.Uncommon:
				return new Color(0.12f, 1f, 0f);
			case ItemQuality.Rare:
				return new Color(0f, 0.44f, 0.87f);
			case ItemQuality.Epic:
				return new Color(0.64f, 0.21f, 0.93f);
			case ItemQuality.Legendary:
				return new Color(1f, 0.5f, 0f);
			case ItemQuality.Artifact:
				return new Color(0.9f, 0.8f, 0.5f);
			case ItemQuality.Relic:
				return new Color(1f, 0.753f, 0.796f);
			default:
				throw new ArgumentOutOfRangeException(itemQuality.ToString());
			}
		}
	}
}
