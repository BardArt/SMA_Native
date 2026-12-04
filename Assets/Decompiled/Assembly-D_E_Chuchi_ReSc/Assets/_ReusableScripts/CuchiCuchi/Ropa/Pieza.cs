using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	[Serializable]
	public class Pieza
	{
		[HideInInspector]
		[SerializeField]
		private int ropaID;

		[ComboBox(typeof(ProveedorPiezasDeRopaIDAttribute))]
		public string ropaIDString;

		public List<SlotDeMaterialDeRopa> materiales = new List<SlotDeMaterialDeRopa>();

		public int ropaID_OLD => ropaID;

		public Pieza Clone()
		{
			Pieza obj = (Pieza)MemberwiseClone();
			obj.materiales = materiales.Select((SlotDeMaterialDeRopa d) => d.Clone()).ToList();
			return obj;
		}
	}
}
