using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing
{
	[Serializable]
	public class LevelParData : IMultipleValorElemento<int, float, string[]>, IMultipleValorElemento<int, float>, IMultipleValorElemento<int>, IMultipleValorElemento<int, float, string[], Color[]>
	{
		public int maxLevel = 1;

		public float level;

		public string[] infoPerLevel = Array.Empty<string>();

		public Color[] colorPerLevel = Array.Empty<Color>();

		int IMultipleValorElemento<int>.item1 => maxLevel;

		float IMultipleValorElemento<int, float>.item2 => level;

		string[] IMultipleValorElemento<int, float, string[]>.item3 => infoPerLevel;

		Color[] IMultipleValorElemento<int, float, string[], Color[]>.item4 => colorPerLevel;

		public LevelParData()
		{
		}

		public LevelParData(int MaxLevel, float Level)
		{
			maxLevel = MaxLevel;
			level = Level;
		}

		public LevelParData(int MaxLevel, float Level, string[] InfoPerLevel)
		{
			maxLevel = MaxLevel;
			level = Level;
			infoPerLevel = InfoPerLevel;
		}

		public LevelParData(int MaxLevel, float Level, Color[] ColorPerLevel)
		{
			maxLevel = MaxLevel;
			level = Level;
			colorPerLevel = ColorPerLevel;
		}

		public LevelParData(int MaxLevel, float Level, string[] InfoPerLevel, Color[] ColorPerLevel)
		{
			maxLevel = MaxLevel;
			level = Level;
			infoPerLevel = InfoPerLevel;
			colorPerLevel = ColorPerLevel;
		}
	}
}
