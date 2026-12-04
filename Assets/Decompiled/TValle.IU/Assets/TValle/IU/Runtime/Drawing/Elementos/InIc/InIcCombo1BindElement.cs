using System;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Inputs.Runtime.Globales;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using InputIcons;
using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.InIc
{
	public class InIcCombo1BindElement : UIElemento, IUIElementoConLabel, IUIElemento, IUIElementoConValorSoloEscritura, IUIElementoConDescripcionSimple
	{
		public TextMeshProUGUI label;

		public II_UIRebindInputActionImageBehaviour mod;

		public II_UIRebindInputActionImageBehaviour bind;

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
			if (mod == null)
			{
				throw new ArgumentNullException("mod", "mod null reference.");
			}
			if (bind == null)
			{
				throw new ArgumentNullException("bind", "bind null reference.");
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
					if (valor is IMultipleValorElemento<SMAInputSytem.Inputs> multipleValorElemento)
					{
						accion = (SMAInputSytem.Inputs)Enum.ToObject(typeof(SMAInputSytem.Inputs), multipleValorElemento.item1);
						SetValorBindingToRebind(accion, label, mod, bind, valor);
					}
				}
			}
			finally
			{
				bind.rebindData.actionDisplayName = string.Concat(string.Concat(label.text.Take(11)), "...");
				mod.rebindData.actionReference = Singleton<SMAInputSytem>.instance.GetReferenceDeMapa(accion);
				if (!mod.isActiveAndEnabled)
				{
					mod.gameObject.SetActive(value: true);
					mod.enabled = true;
				}
				else
				{
					mod.UpdateBindingDisplay();
				}
				bind.rebindData.actionReference = Singleton<SMAInputSytem>.instance.GetReferenceDeMapa(accion);
				if (!bind.isActiveAndEnabled)
				{
					bind.gameObject.SetActive(value: true);
					bind.enabled = true;
				}
				else
				{
					bind.UpdateBindingDisplay();
				}
			}
		}

		public static void SetValorBindingToRebind(SMAInputSytem.Inputs accion, TextMeshProUGUI label, II_UIRebindInputActionImageBehaviour mod, II_UIRebindInputActionImageBehaviour bind, object valor)
		{
			if (valor is IMultipleValorElemento<SMAInputSytem.Inputs, II_BindingToRebind, II_BindingToRebind> { item2: var item } multipleValorElemento)
			{
				mod.rebindData.bindingSearchStrategy = (item.useBindingIndex ? II_RebindData.BindingSearchStrategy.BindingIndex : II_RebindData.BindingSearchStrategy.BindingType);
				mod.rebindData.compositeTypeGamepad = (mod.rebindData.compositeTypeKeyboard = item.compositeType);
				mod.rebindData.bindingTypeGamepad = (mod.rebindData.bindingTypeKeyboard = item.bindingType);
				mod.rebindData.bindingIDInAvailableListGamepad = (mod.rebindData.bindingIDInAvailableListKeyboard = item.bindingIDInAvailableList);
				mod.rebindData.bindingIndexKeyboard = item.keyboardBindingIndex;
				mod.rebindData.bindingIndexGamepad = item.gamepadBindingIndex;
				II_BindingToRebind item2 = multipleValorElemento.item3;
				bind.rebindData.bindingSearchStrategy = (item2.useBindingIndex ? II_RebindData.BindingSearchStrategy.BindingIndex : II_RebindData.BindingSearchStrategy.BindingType);
				bind.rebindData.compositeTypeGamepad = (bind.rebindData.compositeTypeKeyboard = item2.compositeType);
				bind.rebindData.bindingTypeGamepad = (bind.rebindData.bindingTypeKeyboard = item2.bindingType);
				bind.rebindData.bindingIDInAvailableListGamepad = (bind.rebindData.bindingIDInAvailableListKeyboard = item2.bindingIDInAvailableList);
				bind.rebindData.bindingIndexKeyboard = item2.keyboardBindingIndex;
				bind.rebindData.bindingIndexGamepad = item2.gamepadBindingIndex;
				if (multipleValorElemento is IMultipleValorElemento<SMAInputSytem.Inputs, II_BindingToRebind, II_BindingToRebind, string> multipleValorElemento2)
				{
					mod.rebindData.actionDisplayName = string.Concat(string.Concat(label.text.Take(11)), "... ", multipleValorElemento2.item4);
				}
			}
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
