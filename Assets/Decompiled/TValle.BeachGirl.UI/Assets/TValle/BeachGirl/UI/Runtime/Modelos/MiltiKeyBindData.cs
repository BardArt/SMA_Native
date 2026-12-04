using System;
using System.Collections.Generic;
using Assets.TValle.Inputs.Runtime.Globales;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using InputIcons;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	public class MiltiKeyBindData : IMultipleValorElemento<SMAInputSytem.Inputs, IList<II_BindingToRebind>>, IMultipleValorElemento<SMAInputSytem.Inputs>
	{
		public SMAInputSytem.Inputs accion;

		public II_BindingToRebind[] bindingToRebind;

		public SMAInputSytem.Inputs item1 => accion;

		public IList<II_BindingToRebind> item2 => bindingToRebind;

		public MiltiKeyBindData()
		{
		}

		public MiltiKeyBindData(SMAInputSytem.Inputs Accion, params II_BindingToRebind[] BindingToRebind)
		{
			accion = Accion;
			bindingToRebind = BindingToRebind;
		}
	}
}
