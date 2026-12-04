using System;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Guias
{
	public class GuiasParaInteraccionesMaleHelper : CustomMonobehaviour
	{
		[Serializable]
		public class Guias
		{
			public Transform holdPenisPulgar;

			public Transform holdPenisIndice;

			public Transform holdPenisHand;
		}

		public Guias guias = new Guias();
	}
}
