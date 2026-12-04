using System;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;

namespace Assets._ReusableScripts.UI.Drawing
{
	[Serializable]
	public class LabelParData : IMultipleValorElemento<string, string, string, string>, IMultipleValorElemento<string, string, string>, IMultipleValorElemento<string, string>, IMultipleValorElemento<string>
	{
		public string label1 = "-----";

		public string label2 = "-----";

		public string descripcion1 = string.Empty;

		string IMultipleValorElemento<string>.item1 => label1;

		string IMultipleValorElemento<string, string>.item2 => label2;

		string IMultipleValorElemento<string, string, string>.item3 => descripcion1;

		string IMultipleValorElemento<string, string, string, string>.item4 => ":";

		public LabelParData()
		{
		}

		public LabelParData(string Label1, string Label2, string Descripcion1)
		{
			if (Label1 != null)
			{
				label1 = Label1;
			}
			if (Label2 != null)
			{
				label2 = Label2;
			}
			if (Descripcion1 != null)
			{
				descripcion1 = Descripcion1;
			}
		}
	}
}
