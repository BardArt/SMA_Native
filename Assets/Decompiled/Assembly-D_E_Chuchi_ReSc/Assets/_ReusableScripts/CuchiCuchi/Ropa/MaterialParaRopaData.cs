using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.Materiales;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	[Serializable]
	public class MaterialParaRopaData : MaterialData
	{
		[Obsolete("", true)]
		[HideInInspector]
		[EnumID(typeof(MapaDeRopa.RopaPreSetId), typeof(MapaDeMaterialesParaRopa.MaterialParaRopaPreSetId))]
		private long m_id;

		[Obsolete("ahora los materiales son compatibles con varias prendas", true)]
		[HideInInspector]
		public string paraPrendaID;

		[ComboBox(typeof(ProveedorPiezasDeRopaIDAttribute))]
		public List<string> paraPrendasID = new List<string>();

		public AssetReference diffusionProfile;

		[Tooltip("inclusivo")]
		public List<int> indexes = new List<int> { 0 };

		public bool puedeTenerCustomColor;

		[InspectorName("puedeTenerCustomAlpha")]
		public bool esTransparente;

		public ItemQuality itemQuality = ItemQuality.Common;

		[Range(0f, 100f)]
		public float chanceMaterial = 100f;

		[NonSerialized]
		[Obsolete]
		[Range(0.1f, 100f)]
		public float chancePrenda = 100f;

		[Obsolete("", true)]
		public override long id => m_id;

		[Obsolete]
		public float chance => chanceMaterial / 100f * (chancePrenda / 100f);

		[Obsolete("", true)]
		public bool EsParaRopaId(int ropaID)
		{
			return EnumIDAttribute.EsConpuestoDeA(m_id, ropaID);
		}

		public bool EsParaRopaId(string ropaID)
		{
			if (paraPrendasID.Count == 0 || string.IsNullOrWhiteSpace(ropaID))
			{
				return false;
			}
			return paraPrendasID.Contains(ropaID);
		}

		protected override void OnInitiatedID()
		{
			if (indexes == null)
			{
				indexes = new List<int>();
			}
			if (indexes.Count == 0)
			{
				indexes.Add(0);
			}
		}
	}
}
