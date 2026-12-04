using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Inputs.Runtime.Globales;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using InputIcons;
using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.InIc
{
	public class InIcMultipleBindElement : UIElemento, IUIElementoConLabel, IUIElemento, IUIElementoConValorSoloEscritura, IUIElementoConDescripcionSimple
	{
		public TextMeshProUGUI label;

		public II_UIRebindMultipleBindingsBehaviour rebind;

		public SMAInputSytem.Inputs accion;

		public SimpleTooltip tooltip;

		string IUIElementoConDescripcionSimple.descripcion
		{
			get
			{
				return tooltip.infoLeft;
			}
			set
			{
				tooltip.infoLeft = value;
			}
		}

		float IUIElementoConDescripcionSimple.widthMod
		{
			get
			{
				return tooltip.widthMod;
			}
			set
			{
				tooltip.widthMod = value;
			}
		}

		TextMeshProUGUI IUIElementoConLabel.label => label;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (label == null)
			{
				throw new ArgumentNullException("label", "label null reference.");
			}
			if (rebind == null)
			{
				throw new ArgumentNullException("rebind", "rebind null reference.");
			}
			if (tooltip == null)
			{
				throw new ArgumentNullException("tooltip", "tooltip null reference.");
			}
		}

		public void Bind(string modeloName, Type modeloType, object initialValue, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			SetValor(initialValue, silenced: true);
		}

		public void SetValor(object valor, bool silenced)
		{
			accion = SMAInputSytem.Inputs.None;
			try
			{
				if (valor != null)
				{
					if (base.modelType.IsEnum && base.modelType == typeof(SMAInputSytem.Inputs))
					{
						accion = (SMAInputSytem.Inputs)Enum.ToObject(typeof(SMAInputSytem.Inputs), valor);
					}
					else if (valor is IMultipleValorElemento<SMAInputSytem.Inputs> multipleValorElemento)
					{
						accion = (SMAInputSytem.Inputs)Enum.ToObject(typeof(SMAInputSytem.Inputs), multipleValorElemento.item1);
						SetValorBindingToRebind(accion, rebind, valor);
					}
				}
			}
			finally
			{
				rebind.rebindData.actionDisplayName = string.Concat(string.Concat(label.text.Take(11)), "...");
				rebind.rebindData.actionReference = Singleton<SMAInputSytem>.instance.GetReferenceDeMapa(accion);
				if (!rebind.isActiveAndEnabled)
				{
					rebind.gameObject.SetActive(value: true);
					rebind.enabled = true;
				}
				else
				{
					rebind.UpdateAllBindingDisplays();
				}
			}
		}

		public static void SetValorBindingToRebind(SMAInputSytem.Inputs accion, II_UIRebindMultipleBindingsBehaviour rebind, object valor)
		{
			if (valor is IMultipleValorElemento<SMAInputSytem.Inputs, IList<II_BindingToRebind>> multipleValorElemento)
			{
				IList<II_BindingToRebind> item = multipleValorElemento.item2;
				rebind.rebindData.keyboardBindings.Clear();
				{
					foreach (II_BindingToRebind item3 in item)
					{
						rebind.rebindData.keyboardBindings.Add(II_BindingToRebind.Clone(item3));
					}
					return;
				}
			}
			if (valor is IMultipleValorElemento<SMAInputSytem.Inputs, II_BindingToRebind> { item2: var item2 })
			{
				rebind.rebindData.keyboardBindings.Clear();
				rebind.rebindData.keyboardBindings.Add(II_BindingToRebind.Clone(item2));
			}
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
