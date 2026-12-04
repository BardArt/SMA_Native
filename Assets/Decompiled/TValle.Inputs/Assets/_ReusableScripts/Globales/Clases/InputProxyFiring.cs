using System;
using UnityEngine;

namespace Assets._ReusableScripts.Globales.Clases
{
	[Serializable]
	[Obsolete("", true)]
	public sealed class InputProxyFiring : InputProxyGrupo
	{
		private const string firePRe = "Fire";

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

		[ReadOnlyUI]
		[SerializeField]
		private int m_fireIndex = -1;

		[ReadOnlyUI]
		[SerializeField]
		private string m_fireId;

		[ReadOnlyUI]
		[SerializeField]
		private float m_wasHeldDownTime;

		public bool heldDown => IsHeldDown(m_fireIndex, m_fireId, emulatedHolded);

		public bool clickedUp => Released(m_fireIndex, m_fireId, emulatedClicked);

		public bool clickedDown => Pressed(m_fireIndex, m_fireId, emulatedClicked);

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

		public void InitIndex(int fireIndex)
		{
			m_fireIndex = fireIndex;
			m_fireId = "Fire" + (fireIndex + 1);
		}
	}
}
