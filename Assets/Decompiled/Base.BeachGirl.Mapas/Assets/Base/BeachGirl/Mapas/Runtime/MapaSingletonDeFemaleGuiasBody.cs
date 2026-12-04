using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.BeachGirl.Mapas.Runtime
{
	[CreateAssetMenu(fileName = "MapaSingletonDeFemaleGuiasBody", menuName = "Objetos/Characters/Mapa Singleton De Female Guias para Body")]
	public class MapaSingletonDeFemaleGuiasBody : MapaSingletonDeFemaleGuiasBase<MapaSingletonDeFemaleGuiasBody>
	{
		[Serializable]
		public class GuiasSlaves : GuiasSlavesBase
		{
			[StringSelector(typeof(MapaSingletonDeFemaleGuiasBody), "fieldsEditor")]
			[SerializeField]
			private string m_master;

			[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
			[SerializeField]
			private List<string> m_slaves = new List<string>();

			public override string master => m_master;

			public override IReadOnlyList<string> slaves => m_slaves;
		}

		public string labioUp;

		public string labioDown;

		public string labioUp_R;

		public string labioUp_L;

		public string labioDown_R;

		public string labioDown_L;

		public string labionSide_R;

		public string labionSide_L;

		public string nariz_R;

		public string nariz_L;

		public string nariz_F;

		public string labioUp_Edge = "Labio_Up.Botton.Center";

		public string labioDown_Edge = "Labio_Down.Botton.Center";

		public string labioUp_R_Edge = "Labio_Up.Botton.R";

		public string labioUp_L_Edge = "Labio_Up.Botton.L";

		public string labioDown_R_Edge = "Labio_Down.Botton.R";

		public string labioDown_L_Edge = "Labio_Down.Botton.L";

		public string labionSide_R_Edge = "Labio.Botton.R";

		public string labionSide_L_Edge = "Labio.Botton.L";

		public string pezon_Punta_L = "Pezon_Punta_Guia.L";

		public string pezon_Punta_R = "Pezon_Punta_Guia.R";

		public string pezon_Lado_L = "Pezon_Lado_Guia.L";

		public string pezon_Lado_R = "Pezon_Lado_Guia.R";

		public string Gafas_Guia_Temporal_R = "Gafas_Guia_Temporal.R";

		public string Gafas_Guia_Temporal_L = "Gafas_Guia_Temporal.L";

		public string Gafas_Guia_Frente_002_Center = "Gafas_Guia_Frente.Center.002";

		public string Gafas_Guia_Frente_003_Center = "Gafas_Guia_Frente.Center.003";

		public string Gafas_Guia_Frente_001_Center = "Gafas_Guia_Frente.Center.001";

		public string Gafas_Guia_Temporal_001_R = "Gafas_Guia_Temporal.R.001";

		public string Gafas_Guia_Temporal_001_L = "Gafas_Guia_Temporal.L.001";

		public string Gafas_Guia_Nose_R = "Gafas_Guia_Nose.R";

		public string Gafas_Guia_Nose_L = "Gafas_Guia_Nose.L";

		public string ExposeVagAnus_R = "Guia_ExposeVagAnus.R";

		public string ExposeVagAnus_L = "Guia_ExposeVagAnus.L";

		public string ExposeVagAnus_001_R = "Guia_ExposeVagAnus.R.001";

		public string ExposeVagAnus_001_L = "Guia_ExposeVagAnus.L.001";

		public string ExposeLegs_R = "Guia_ExposeLegs.R";

		public string ExposeLegs_L = "Guia_ExposeLegs.L";

		public string ExposeLegs_001_R = "Guia_ExposeLegs.R.001";

		public string ExposeLegs_001_L = "Guia_ExposeLegs.L.001";

		public string ExposeAss_R = "Guia_ExposeAss.R";

		public string ExposeAss_L = "Guia_ExposeAss.L";

		public string ExposeAss_001_R = "Guia_ExposeAss.R.001";

		public string ExposeAss_001_L = "Guia_ExposeAss.L.001";

		public string ExposeAss_002_R = "Guia_ExposeAss.R.002";

		public string ExposeAss_002_L = "Guia_ExposeAss.L.002";

		public string ExposeAssSide_R = "Guia_ExposeAsssSide.R";

		public string ExposeAssSide_L = "Guia_ExposeAsssSide.L";

		public string ExposeAssSide_001_R = "Guia_ExposeAsssSide.R.001";

		public string ExposeAssSide_001_L = "Guia_ExposeAsssSide.L.001";

		public string ExposeAssSide_002_R = "Guia_ExposeAsssSide.R.002";

		public string ExposeAssSide_002_L = "Guia_ExposeAsssSide.L.002";

		public string ExposeNipples_R = "Guia_ExposeNipples.R";

		public string ExposeNipples_L = "Guia_ExposeNipples.L";

		public string ExposeNipples_001_R = "Guia_ExposeNipples.R.001";

		public string ExposeNipples_001_L = "Guia_ExposeNipples.L.001";

		public string ExposeNipples_002_R = "Guia_ExposeNipples.R.002";

		public string ExposeNipples_002_L = "Guia_ExposeNipples.L.002";

		public string ExposeShoulder_R = "Guia_ExposeShoulder.R";

		public string ExposeShoulder_L = "Guia_ExposeShoulder.L";

		public string ExposeShoulder_001_R = "Guia_ExposeShoulder.R.001";

		public string ExposeShoulder_001_L = "Guia_ExposeShoulder.L.001";

		public string ExposeShoulder_002_R = "Guia_ExposeShoulder.R.002";

		public string ExposeShoulder_002_L = "Guia_ExposeShoulder.L.002";

		public string ExposeCrotch_F = "Guia_ExposeCrotch.F";

		public string ExposeCrotch_001_F = "Guia_ExposeCrotch.F.001";

		public string ExposeChestLateral_L = "Guia_ExposeChestLateral.L";

		public string ExposeChestLateral_R = "Guia_ExposeChestLateral.R";

		public string ExposeChestLateral_001_L = "Guia_ExposeChestLateral.L.001";

		public string ExposeChestLateral_001_R = "Guia_ExposeChestLateral.R.001";

		public string ExposeChestLateral_002_L = "Guia_ExposeChestLateral.L.002";

		public string ExposeChestLateral_002_R = "Guia_ExposeChestLateral.R.002";

		public string ExposeTorzo_F = "Guia_ExposeTorzo.F";

		public string ExposeTorzo_001_F = "Guia_ExposeTorzo.F.001";

		public string ExposeTorzo_002_F = "Guia_ExposeTorzo.F.002";

		public string ExposeTorzo_B = "Guia_ExposeTorzo.B";

		public string ExposeTorzo_001_B = "Guia_ExposeTorzo.B.001";

		public string ExposeTorzo_002_B = "Guia_ExposeTorzo.B.002";

		public string ExposeHips_L = "Guia_ExposeHips.L";

		public string ExposeHips_R = "Guia_ExposeHips.R";

		public string ExposeHips_001_L = "Guia_ExposeHips.L.001";

		public string ExposeHips_001_R = "Guia_ExposeHips.R.001";

		public string ExposeHips_002_L = "Guia_ExposeHips.L.002";

		public string ExposeHips_002_R = "Guia_ExposeHips.R.002";

		[SerializeField]
		private List<GuiasSlaves> m_slavesBonesConMaestro = new List<GuiasSlaves>();

		public override IReadOnlyList<GuiasSlavesBase> slavesBonesConMaestro => m_slavesBonesConMaestro;

		protected override void OnJuegoLanzadoValoresUnicos()
		{
		}

		protected override void LoadValores(List<string> valores, List<string> fields)
		{
			valores.Add(labioUp);
			fields.Add("labioUp");
			valores.Add(labioDown);
			fields.Add("labioDown");
			valores.Add(labioUp_R);
			fields.Add("labioUp_R");
			valores.Add(labioUp_L);
			fields.Add("labioUp_L");
			valores.Add(labioDown_R);
			fields.Add("labioDown_R");
			valores.Add(labioDown_L);
			fields.Add("labioDown_L");
			valores.Add(labionSide_R);
			fields.Add("labionSide_R");
			valores.Add(labionSide_L);
			fields.Add("labionSide_L");
			valores.Add(labioUp_Edge);
			fields.Add("labioUp_Edge");
			valores.Add(labioDown_Edge);
			fields.Add("labioDown_Edge");
			valores.Add(labioUp_R_Edge);
			fields.Add("labioUp_R_Edge");
			valores.Add(labioUp_L_Edge);
			fields.Add("labioUp_L_Edge");
			valores.Add(labioDown_R_Edge);
			fields.Add("labioDown_R_Edge");
			valores.Add(labioDown_L_Edge);
			fields.Add("labioDown_L_Edge");
			valores.Add(labionSide_R_Edge);
			fields.Add("labionSide_R_Edge");
			valores.Add(labionSide_L_Edge);
			fields.Add("labionSide_L_Edge");
			valores.Add(nariz_R);
			fields.Add("nariz_R");
			valores.Add(nariz_L);
			fields.Add("nariz_L");
			valores.Add(nariz_F);
			fields.Add("nariz_F");
			valores.Add(pezon_Punta_L);
			fields.Add("pezon_Punta_L");
			valores.Add(pezon_Punta_R);
			fields.Add("pezon_Punta_R");
			valores.Add(pezon_Lado_L);
			fields.Add("pezon_Lado_L");
			valores.Add(pezon_Lado_R);
			fields.Add("pezon_Lado_R");
			valores.Add(Gafas_Guia_Temporal_R);
			fields.Add("Gafas_Guia_Temporal_R");
			valores.Add(Gafas_Guia_Temporal_L);
			fields.Add("Gafas_Guia_Temporal_L");
			valores.Add(Gafas_Guia_Frente_002_Center);
			fields.Add("Gafas_Guia_Frente_002_Center");
			valores.Add(Gafas_Guia_Frente_003_Center);
			fields.Add("Gafas_Guia_Frente_003_Center");
			valores.Add(Gafas_Guia_Frente_001_Center);
			fields.Add("Gafas_Guia_Frente_001_Center");
			valores.Add(Gafas_Guia_Temporal_001_R);
			fields.Add("Gafas_Guia_Temporal_001_R");
			valores.Add(Gafas_Guia_Temporal_001_L);
			fields.Add("Gafas_Guia_Temporal_001_L");
			valores.Add(Gafas_Guia_Nose_R);
			fields.Add("Gafas_Guia_Nose_R");
			valores.Add(Gafas_Guia_Nose_L);
			fields.Add("Gafas_Guia_Nose_L");
			valores.Add(ExposeVagAnus_R);
			fields.Add("ExposeVagAnus_R");
			valores.Add(ExposeVagAnus_L);
			fields.Add("ExposeVagAnus_L");
			valores.Add(ExposeVagAnus_001_R);
			fields.Add("ExposeVagAnus_001_R");
			valores.Add(ExposeVagAnus_001_L);
			fields.Add("ExposeVagAnus_001_L");
			valores.Add(ExposeLegs_R);
			fields.Add("ExposeLegs_R");
			valores.Add(ExposeLegs_L);
			fields.Add("ExposeLegs_L");
			valores.Add(ExposeLegs_001_R);
			fields.Add("ExposeLegs_001_R");
			valores.Add(ExposeLegs_001_L);
			fields.Add("ExposeLegs_001_L");
			valores.Add(ExposeAss_R);
			fields.Add("ExposeAss_R");
			valores.Add(ExposeAss_L);
			fields.Add("ExposeAss_L");
			valores.Add(ExposeAss_001_R);
			fields.Add("ExposeAss_001_R");
			valores.Add(ExposeAss_001_L);
			fields.Add("ExposeAss_001_L");
			valores.Add(ExposeAss_002_R);
			fields.Add("ExposeAss_002_R");
			valores.Add(ExposeAss_002_L);
			fields.Add("ExposeAss_002_L");
			valores.Add(ExposeAssSide_R);
			fields.Add("ExposeAssSide_R");
			valores.Add(ExposeAssSide_L);
			fields.Add("ExposeAssSide_L");
			valores.Add(ExposeAssSide_001_R);
			fields.Add("ExposeAssSide_001_R");
			valores.Add(ExposeAssSide_001_L);
			fields.Add("ExposeAssSide_001_L");
			valores.Add(ExposeAssSide_002_R);
			fields.Add("ExposeAssSide_002_R");
			valores.Add(ExposeAssSide_002_L);
			fields.Add("ExposeAssSide_002_L");
			valores.Add(ExposeNipples_R);
			fields.Add("ExposeNipples_R");
			valores.Add(ExposeNipples_L);
			fields.Add("ExposeNipples_L");
			valores.Add(ExposeNipples_001_R);
			fields.Add("ExposeNipples_001_R");
			valores.Add(ExposeNipples_001_L);
			fields.Add("ExposeNipples_001_L");
			valores.Add(ExposeNipples_002_R);
			fields.Add("ExposeNipples_002_R");
			valores.Add(ExposeNipples_002_L);
			fields.Add("ExposeNipples_002_L");
			valores.Add(ExposeShoulder_R);
			fields.Add("ExposeShoulder_R");
			valores.Add(ExposeShoulder_L);
			fields.Add("ExposeShoulder_L");
			valores.Add(ExposeShoulder_001_R);
			fields.Add("ExposeShoulder_001_R");
			valores.Add(ExposeShoulder_001_L);
			fields.Add("ExposeShoulder_001_L");
			valores.Add(ExposeShoulder_002_R);
			fields.Add("ExposeShoulder_002_R");
			valores.Add(ExposeShoulder_002_L);
			fields.Add("ExposeShoulder_002_L");
			valores.Add(ExposeCrotch_F);
			fields.Add("ExposeCrotch_F");
			valores.Add(ExposeCrotch_001_F);
			fields.Add("ExposeCrotch_001_F");
			valores.Add(ExposeChestLateral_L);
			fields.Add("ExposeChestLateral_L");
			valores.Add(ExposeChestLateral_R);
			fields.Add("ExposeChestLateral_R");
			valores.Add(ExposeChestLateral_001_L);
			fields.Add("ExposeChestLateral_001_L");
			valores.Add(ExposeChestLateral_001_R);
			fields.Add("ExposeChestLateral_001_R");
			valores.Add(ExposeChestLateral_002_L);
			fields.Add("ExposeChestLateral_002_L");
			valores.Add(ExposeChestLateral_002_R);
			fields.Add("ExposeChestLateral_002_R");
			valores.Add(ExposeTorzo_F);
			fields.Add("ExposeTorzo_F");
			valores.Add(ExposeTorzo_001_F);
			fields.Add("ExposeTorzo_001_F");
			valores.Add(ExposeTorzo_002_F);
			fields.Add("ExposeTorzo_002_F");
			valores.Add(ExposeTorzo_B);
			fields.Add("ExposeTorzo_B");
			valores.Add(ExposeTorzo_001_B);
			fields.Add("ExposeTorzo_001_B");
			valores.Add(ExposeTorzo_002_B);
			fields.Add("ExposeTorzo_002_B");
			valores.Add(ExposeHips_L);
			fields.Add("ExposeHips_L");
			valores.Add(ExposeHips_R);
			fields.Add("ExposeHips_R");
			valores.Add(ExposeHips_001_L);
			fields.Add("ExposeHips_001_L");
			valores.Add(ExposeHips_001_R);
			fields.Add("ExposeHips_001_R");
			valores.Add(ExposeHips_002_L);
			fields.Add("ExposeHips_002_L");
			valores.Add(ExposeHips_002_R);
			fields.Add("ExposeHips_002_R");
		}
	}
}
