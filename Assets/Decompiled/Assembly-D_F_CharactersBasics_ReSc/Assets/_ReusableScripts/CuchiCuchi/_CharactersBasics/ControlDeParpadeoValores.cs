using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics
{
	[Serializable]
	public struct ControlDeParpadeoValores
	{
		public float blink;

		public float winkL;

		public float winkR;

		public float enlarge;

		public float squint;

		public void AddValoresClamp(ControlDeParpadeoValores otro)
		{
			blink = Mathf.Clamp(otro.blink + blink, 0f, 100f);
			winkL = Mathf.Clamp(otro.winkL + winkL, 0f, 100f);
			winkR = Mathf.Clamp(otro.winkR + winkR, 0f, 100f);
			enlarge = Mathf.Clamp(otro.enlarge + enlarge, 0f, 100f);
			squint = Mathf.Clamp(otro.squint + squint, 0f, 100f);
		}
	}
}
