using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	public abstract class BotonElementBase : UIElemento, IUIElementoActivable, IUIElemento, IUIElementoRefreshable, IUIBoton
	{
		[SerializeField]
		protected Button m_boton;

		public OnClickedEvent onClicked = new OnClickedEvent();

		public OnClickedBotonEvent onClickedElement = new OnClickedBotonEvent();

		bool IUIElementoActivable.isActivated => m_boton?.interactable == true;

		bool IUIElementoActivable.activatedInitialState
		{
			set
			{
				if (base.isBinded)
				{
					throw new NotSupportedException();
				}
				if (m_boton != null)
				{
					m_boton.interactable = value;
				}
			}
		}

		OnClickedEvent IUIBoton.onClicked => onClicked;

		OnClickedBotonEvent IUIBoton.onClickedElement => onClickedElement;

		public IReadOnlyList<Func<bool>> canBeActivatedDelegates { get; set; }

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_boton == null)
			{
				throw new ArgumentNullException("m_boton", "m_boton null reference.");
			}
			m_boton.onClick.AddListener(OnElementoClicked);
		}

		public override void Bind(string modeloName, Type modeloType, bool isListItem)
		{
			base.Bind(modeloName, modeloType, isListItem);
			if (base.isBinded)
			{
				Refresh();
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_boton != null)
			{
				m_boton.onClick.RemoveListener(OnElementoClicked);
			}
		}

		protected void CallEvents()
		{
			onClicked?.Invoke();
			onClickedElement?.Invoke(this);
		}

		protected abstract void OnElementoClicked();

		public void Refresh()
		{
			if (canBeActivatedDelegates == null || canBeActivatedDelegates.Count <= 0)
			{
				return;
			}
			bool flag = true;
			for (int i = 0; i < canBeActivatedDelegates.Count; i++)
			{
				bool? flag2 = canBeActivatedDelegates[i]?.Invoke();
				if (flag2.HasValue)
				{
					flag = flag2.Value && flag;
				}
			}
			if (m_boton != null)
			{
				m_boton.interactable = flag;
			}
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
