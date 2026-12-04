using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing
{
	[Serializable]
	public class LabelData2 : IMultipleValorElemento<string, string, string, Color?>, IMultipleValorElemento<string, string, string>, IMultipleValorElemento<string, string>, IMultipleValorElemento<string>
	{
		public string ID;

		public string label;

		public string description;

		public Color? color;

		public string item1 => ID;

		public string item2 => label;

		public string item3 => description;

		public Color? item4 => color;

		public LabelData2()
		{
		}

		public LabelData2(string id, string Label, string Description, Color? Color)
		{
			ID = id;
			label = Label;
			description = Description;
			color = Color;
		}
	}
}
