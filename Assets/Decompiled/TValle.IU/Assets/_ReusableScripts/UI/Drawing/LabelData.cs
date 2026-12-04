using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing
{
	[Serializable]
	public class LabelData : IMultipleValorElemento<string, string, Color?>, IMultipleValorElemento<string, string>, IMultipleValorElemento<string>
	{
		public string ID;

		public string label;

		public Color? color;

		public string item1 => ID;

		public string item2 => label;

		public Color? item3 => color;

		public LabelData()
		{
		}

		public LabelData(string id, string Label, Color? Color)
		{
			ID = id;
			label = Label;
			color = Color;
		}
	}
}
