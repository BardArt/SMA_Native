using System;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Guias
{
	public class GuiasParaTongueHelper : CustomMonobehaviour
	{
		[Serializable]
		public class Guias
		{
			public Transform middle;

			public Transform middle001;

			public Transform middle002;

			public Transform l;

			public Transform r;

			public Transform l001;

			public Transform r001;

			public Transform l002;

			public Transform r002;
		}

		public Transform tongue01;

		public Transform tongue02;

		public Transform tongue03;

		public Guias guias = new Guias();
	}
}
