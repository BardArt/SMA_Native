using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	[RequireComponent(typeof(RectTransform))]
	public sealed class HidePanel : CustomUpdatedMonobehaviourBase, IActivable
	{
		private RectTransform m_RectTransform;

		public bool forceHidden;

		public bool hidden;

		private bool? m_Lasthidden;

		[HideInInspector]
		[Obsolete("", true)]
		public KeyCode toggleKey;

		[HideInInspector]
		[Obsolete("", true)]
		public List<KeyCode> showOnKeys = new List<KeyCode>();

		public override int updateEvent1Index => 0;

		bool IActivable.activado
		{
			get
			{
				return !forceHidden;
			}
			set
			{
				forceHidden = !value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_RectTransform = GetComponent<RectTransform>();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			ResetHidden();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			ResetHidden();
		}

		public void ResetHidden()
		{
			m_Lasthidden = null;
			hidden = false;
		}

		public override void OnUpdateEvent1()
		{
			if (!forceHidden)
			{
				SMAActions.DialogueSystemActions acciones = Singleton<GeneralInputProxy>.instance.dialogueSystem.acciones;
				if (acciones.TogglePanel.WasReleasedThisFrame())
				{
					hidden = !hidden;
				}
				if (acciones.FastForward.IsPressed() || acciones.FastForward.WasPressedThisFrame())
				{
					hidden = false;
				}
			}
			bool flag = forceHidden || hidden;
			if (!m_Lasthidden.HasValue || m_Lasthidden.Value != flag)
			{
				m_Lasthidden = flag;
				if (flag)
				{
					m_RectTransform.localScale = new Vector3(1f, 0f, 1f);
				}
				else
				{
					m_RectTransform.localScale = new Vector3(1f, 1f, 1f);
				}
			}
		}
	}
}
