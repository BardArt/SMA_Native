using System;
using UnityEngine;

namespace Assets._ReusableScripts.Materiales
{
	[Serializable]
	public abstract class MaterialDataIDSlotPar
	{
		public int materialSlot;

		public bool añadirUnaCopia;

		public Color color;

		[Obsolete("", true)]
		public abstract long materialID { get; }

		public abstract string materialIDString { get; }
	}
}
