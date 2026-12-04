using System;
using UnityEngine;

namespace Assets.TValle.UI
{
	public class AlwaysOnScreenGeneric : AlwaysOnScreenBase
	{
		public Transform sorce;

		protected override Vector3 curretnSorcePosition => sorce.position;

		protected override void StartUnityEvent()
		{
			if (sorce == null)
			{
				throw new ArgumentNullException("sorce", "sorce null reference.");
			}
			base.StartUnityEvent();
		}
	}
}
