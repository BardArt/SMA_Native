using System;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.UI.Drawing.Elementos;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Interacciones.Donas
{
	public sealed class DonaDeInteraccionMultiSelect : DonaDeInteraccionBase<DonaDeInteraccionMultiSelect, ToggleElementSinDescripcion>
	{
		private static DonaDeInteraccionMultiSelect m_main;

		private UnityAction<IUIElementoConValor, DonaDeInteraccionBase> m_clickedCallbackCompletoDeAceptar;

		[SerializeField]
		[ReadOnlyUI]
		private BotonElementConValor m_aceptarBoton;

		public static DonaDeInteraccionMultiSelect main => m_main;

		protected override void AwakeUnityEvent()
		{
			m_main = this;
			base.AwakeUnityEvent();
		}

		public void DrawAceptar(Component user, BotonElementConValor template, Item configDeItem)
		{
			if (template == null)
			{
				throw new ArgumentNullException("template", "template null reference.");
			}
			if (user != base.currentUser)
			{
				throw new InvalidOperationException("Debe ser el mismo usuario");
			}
			template.gameObject.SetActive(value: false);
			Vector3 zero = Vector3.zero;
			BotonElementConValor botonElementConValor = UnityEngine.Object.Instantiate(template, centroDePuntos, worldPositionStays: false);
			botonElementConValor.transform.localPosition = zero;
			botonElementConValor.boton.enabled = true;
			if (configDeItem.grayOut)
			{
				Image[] components = botonElementConValor.GetComponents<Image>();
				for (int i = 0; i < components.Length; i++)
				{
					Color gray = Color.gray;
					gray.a = 0.333f;
					components[i].color = gray;
				}
			}
			botonElementConValor.gameObject.SetActive(value: true);
			IUIElementoConLabel iUIElementoConLabel = botonElementConValor;
			if (iUIElementoConLabel != null)
			{
				if (configDeItem.grayOut)
				{
					Color color = iUIElementoConLabel.label.color;
					color.a = 0.444f;
					iUIElementoConLabel.label.color = color;
				}
				iUIElementoConLabel.SetLocalizedText(configDeItem.text);
			}
			if (!string.IsNullOrEmpty(configDeItem.modelo) && configDeItem.modeloInstanceType != null)
			{
				botonElementConValor.Bind(configDeItem.modelo, configDeItem.modeloInstanceType, isListItem: false);
			}
			AddListenersToAcceptButtonInstance(botonElementConValor, configDeItem);
			m_clickedCallbackCompletoDeAceptar = configDeItem.clickedCallbackCompleto;
			m_aceptarBoton = botonElementConValor;
			UpdatePanelAndCursor();
		}

		public override void StopDrawing()
		{
			base.StopDrawing();
			if ((bool)m_aceptarBoton)
			{
				UnityEngine.Object.Destroy(m_aceptarBoton.gameObject);
			}
			m_aceptarBoton = null;
		}

		protected override void ApplyInitialStateToButtonInstance(ToggleElementSinDescripcion instance, Item config)
		{
			instance.toggle.enabled = !config.grayOut;
		}

		protected override void AddListenersToButtonInstance(ToggleElementSinDescripcion instance, Item config)
		{
			if (config.clickedCallback != null)
			{
				instance.onValueChanged.AddListener(delegate
				{
					config.clickedCallback();
				});
			}
			instance.onValueChanged.AddListener(OnClicked);
		}

		private void OnClicked(IUIElementoConValor elemento)
		{
			if (m_callBacksDeItemsDeDona.TryGetValue(elemento, out var value))
			{
				value?.Invoke(elemento, this);
			}
		}

		private void AddListenersToAcceptButtonInstance(BotonElementConValor instance, Item config)
		{
			if (config.clickedCallback != null)
			{
				instance.onClicked.AddListener(config.clickedCallback);
			}
			instance.onClickedElement.AddListener(OnClicked);
		}

		private void OnClicked(IUIBoton elemento)
		{
			m_clickedCallbackCompletoDeAceptar?.Invoke(elemento as IUIElementoConValor, this);
		}
	}
}
