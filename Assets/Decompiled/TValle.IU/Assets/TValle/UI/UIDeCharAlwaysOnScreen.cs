using System;
using UnityEngine;

namespace Assets.TValle.UI
{
	[RequireComponent(typeof(Canvas))]
	public class UIDeCharAlwaysOnScreen : AlwaysOnScreenBase
	{
		private ICharacter m_char;

		protected override Vector3 curretnSorcePosition => m_char.worldHeadPosition;

		protected override void StartUnityEvent()
		{
			m_char = GetComponentInParent<ICharacter>();
			if (m_char == null)
			{
				throw new ArgumentNullException("m_char", "m_char null reference.");
			}
			base.StartUnityEvent();
		}
	}
}
