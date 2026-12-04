using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.BeachGirl.UI.Runtime.Globales.Utilidades
{
	public class EnableStateOnMainPanelGameOptions : CustomMonobehaviour
	{
		private bool? lastState;

		public bool stateOnShowing;

		public bool stateOnHiding;

		public List<Behaviour> targets;

		private void Update()
		{
			bool flag = (Singleton<MainPanelGameOptions>.instance.isShowing ? stateOnShowing : stateOnHiding);
			if (lastState.HasValue && lastState == flag)
			{
				return;
			}
			lastState = flag;
			for (int i = 0; i < targets.Count; i++)
			{
				Behaviour behaviour = targets[i];
				if (behaviour != null && behaviour.enabled != flag)
				{
					behaviour.enabled = flag;
				}
			}
		}
	}
}
