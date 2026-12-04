using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets._ReusableScripts.Globales.Clases
{
	[Serializable]
	public sealed class InputProxyFiringV2 : InputProxyGrupoV2
	{
		public bool emulatedHolded;

		public bool emulatedClicked;

		public bool emulatedDoubleClicked;

		[NonSerialized]
		public bool lastHeldDownState;

		public float dobleClickTime = 0.35f;

		[NonSerialized]
		public float lastClickTime = float.MaxValue;

		[NonSerialized]
		public bool waitingClick;

		private InputAction m_fireAction;

		[ReadOnlyUI]
		[SerializeField]
		private float m_wasHeldDownTime;

		public bool heldDown
		{
			get
			{
				if (!emulatedHolded)
				{
					return m_fireAction.IsPressed();
				}
				return true;
			}
		}

		public bool clickedUp
		{
			get
			{
				if (!emulatedClicked)
				{
					return m_fireAction.WasReleasedThisFrame();
				}
				return true;
			}
		}

		public bool clickedDown
		{
			get
			{
				if (!emulatedClicked)
				{
					return m_fireAction.WasPressedThisFrame();
				}
				return true;
			}
		}

		public float wasHeldDownTime
		{
			get
			{
				return m_wasHeldDownTime;
			}
			set
			{
				m_wasHeldDownTime = value;
			}
		}

		public bool wasHeldDown => m_wasHeldDownTime > 0.15f;

		public bool doubleClicked
		{
			get
			{
				if (emulatedDoubleClicked)
				{
					return true;
				}
				if (!clickedUp)
				{
					return false;
				}
				if (lastClickTime == Time.time)
				{
					return false;
				}
				return Time.time - lastClickTime <= dobleClickTime;
			}
		}

		public void InitIndex(InputAction fireAction)
		{
			if (fireAction == null)
			{
				throw new ArgumentNullException("fireAction", "fireAction null reference.");
			}
			m_fireAction = fireAction;
		}
	}
}
