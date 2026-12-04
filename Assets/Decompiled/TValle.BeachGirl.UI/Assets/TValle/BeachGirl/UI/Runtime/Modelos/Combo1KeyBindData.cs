using System;
using Assets.TValle.Inputs.Runtime.Globales;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using InputIcons;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	public class Combo1KeyBindData : IMultipleValorElemento<SMAInputSytem.Inputs, II_BindingToRebind, II_BindingToRebind>, IMultipleValorElemento<SMAInputSytem.Inputs, II_BindingToRebind>, IMultipleValorElemento<SMAInputSytem.Inputs>, IMultipleValorElemento<SMAInputSytem.Inputs, II_BindingToRebind, II_BindingToRebind, string>
	{
		public SMAInputSytem.Inputs accion;

		public II_BindingToRebind modBindingToRebind;

		public II_BindingToRebind bindingToRebind;

		public string modReBindName;

		public SMAInputSytem.Inputs item1 => accion;

		public II_BindingToRebind item2 => modBindingToRebind;

		public II_BindingToRebind item3 => bindingToRebind;

		public string item4 => modReBindName;

		public Combo1KeyBindData()
		{
		}

		public Combo1KeyBindData(SMAInputSytem.Inputs Accion, II_BindingToRebind ModBindingToRebind, II_BindingToRebind BindingToRebind, string ModReBindName = "Modifier")
		{
			accion = Accion;
			modBindingToRebind = ModBindingToRebind;
			bindingToRebind = BindingToRebind;
			modReBindName = ModReBindName;
		}
	}
}
