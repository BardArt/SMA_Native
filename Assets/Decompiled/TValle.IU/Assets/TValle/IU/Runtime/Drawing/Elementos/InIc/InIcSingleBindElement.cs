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
	public class InIcSingleBindElement : UIElemento, IUIElementoConLabel, IUIElemento, IUIElementoConValorSoloEscritura, IUIElementoConDescripcionSimple
	{
		public TextMeshProUGUI label;

		public II_UIRebindInputActionImageBehaviour rebind;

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
					if (valor is IMultipleValorElemento<SMAInputSytem.Inputs> multipleValorElemento)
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
					rebind.UpdateBindingDisplay();
				}
			}
		}

		public static void SetValorBindingToRebind(SMAInputSytem.Inputs accion, II_UIRebindInputActionImageBehaviour rebind, object valor)
		{
			if (valor is IMultipleValorElemento<SMAInputSytem.Inputs, II_BindingToRebind> { item2: var item })
			{
				rebind.rebindData.bindingSearchStrategy = (item.useBindingIndex ? II_RebindData.BindingSearchStrategy.BindingIndex : II_RebindData.BindingSearchStrategy.BindingType);
				rebind.rebindData.compositeTypeGamepad = (rebind.rebindData.compositeTypeKeyboard = item.compositeType);
				rebind.rebindData.bindingTypeGamepad = (rebind.rebindData.bindingTypeKeyboard = item.bindingType);
				rebind.rebindData.bindingIDInAvailableListGamepad = (rebind.rebindData.bindingIDInAvailableListKeyboard = item.bindingIDInAvailableList);
				rebind.rebindData.bindingIndexKeyboard = item.keyboardBindingIndex;
				rebind.rebindData.bindingIndexGamepad = item.gamepadBindingIndex;
			}
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
