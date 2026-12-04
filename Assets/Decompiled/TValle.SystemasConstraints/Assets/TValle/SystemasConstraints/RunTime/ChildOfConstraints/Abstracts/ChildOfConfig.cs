using System;
using UnityEngine;

namespace Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Abstracts
{
	[Serializable]
	public class ChildOfConfig
	{
		[Range(0f, 1f)]
		public float weight = 1f;

		public bool usarPosicion = true;

		public bool usarRotacion = true;

		public bool usarScala = true;

		public float weightPosicion = 1f;

		public float weightRotacion = 1f;

		public float weightScala = 1f;
	}
}
