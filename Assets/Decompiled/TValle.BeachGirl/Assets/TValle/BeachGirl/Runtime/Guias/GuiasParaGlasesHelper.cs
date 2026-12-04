using System;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Guias
{
	public class GuiasParaGlasesHelper : CustomMonobehaviour
	{
		[Serializable]
		public class Guias
		{
			public Transform front1;

			public Transform front2;

			public Transform front3;

			public Transform noseL;

			public Transform noseR;

			public Transform temporalL;

			public Transform temporalR;

			public Transform orejaL;

			public Transform orejaR;
		}

		public Transform head;

		public Guias guias = new Guias();

		[ReadOnlyUI]
		[SerializeField]
		private float m_distanciaTemporalPorDefecto;

		public float distanciaTemporalPorDefecto => m_distanciaTemporalPorDefecto;
	}
}
