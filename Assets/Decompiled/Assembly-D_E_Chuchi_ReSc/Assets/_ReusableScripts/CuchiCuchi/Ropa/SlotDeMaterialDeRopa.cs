using System;
using Assets._ReusableScripts.Materiales;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	[Serializable]
	public class SlotDeMaterialDeRopa : MaterialDataIDSlotPar
	{
		[SerializeField]
		[HideInInspector]
		private long m_materialID;

		[SerializeField]
		[ComboBox(typeof(ProveedorMaterialesDeRopaIDAttribute))]
		private string m_materialIDString;

		[HideInInspector]
		public DiffusionProfileSettings customDiffusionProfileSettings;

		[Obsolete("", true)]
		public override long materialID => m_materialID;

		public long materialID_OLD => m_materialID;

		public override string materialIDString => m_materialIDString;

		public SlotDeMaterialDeRopa()
		{
		}

		[Obsolete("", true)]
		public SlotDeMaterialDeRopa(long matID)
		{
			SetMaterialID(matID);
		}

		public SlotDeMaterialDeRopa(string matID)
		{
			m_materialIDString = matID;
		}

		public void SetMaterialID(string ID)
		{
			m_materialIDString = ID;
		}

		[Obsolete("", true)]
		public void Descomponer(out MapaDeRopa.RopaPreSetId ropaId, out MapaDeMaterialesParaRopa.MaterialParaRopaPreSetId materialID)
		{
			EnumIDAttribute.Descomponer(m_materialID, out var a, out var b);
			ropaId = (MapaDeRopa.RopaPreSetId)a;
			materialID = (MapaDeMaterialesParaRopa.MaterialParaRopaPreSetId)b;
		}

		[Obsolete("", true)]
		public void SetMaterialID(long matID)
		{
			m_materialID = matID;
		}

		public SlotDeMaterialDeRopa Clone()
		{
			return (SlotDeMaterialDeRopa)MemberwiseClone();
		}
	}
}
