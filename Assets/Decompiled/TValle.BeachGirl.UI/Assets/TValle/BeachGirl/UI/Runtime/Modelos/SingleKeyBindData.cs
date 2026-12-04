using System;
using Assets.TValle.Inputs.Runtime.Globales;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using InputIcons;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	public class SingleKeyBindData : IMultipleValorElemento<SMAInputSytem.Inputs, II_BindingToRebind>, IMultipleValorElemento<SMAInputSytem.Inputs>
	{
		public SMAInputSytem.Inputs accion;

		public II_BindingToRebind bindingToRebind;

		public SMAInputSytem.Inputs item1 => accion;

		public II_BindingToRebind item2 => bindingToRebind;

		public SingleKeyBindData()
		{
		}

		public SingleKeyBindData(SMAInputSytem.Inputs Accion, II_BindingToRebind BindingToRebind)
		{
			accion = Accion;
			bindingToRebind = BindingToRebind;
		}
	}
}
