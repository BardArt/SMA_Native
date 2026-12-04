using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.Runtime.Guias;
using Assets._ReusableScripts.CuchiCuchi.Interactables;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Ropa
{
	public sealed class ControlladorDeGuiasDeInteraccionDeRopa : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		private GameObject m_DrawOnTopVolumes;

		[SerializeField]
		private ModificableDeBool m_DrawOnTopOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		private GuiasParaInteracionesDeRopaHelper m_GuiasParaInteracionesDeRopaHelper;

		public GuiaVisualInteractable.Config config = new GuiaVisualInteractable.Config();

		public GameObject guiaPrefab;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeVagAnus_R;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeVagAnus_L;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeLegs_R;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeLegs_L;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeAss_R;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeAss_L;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeAssSide_R;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeAssSide_L;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeNipples_R;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeNipples_L;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeShoulders_R;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeShoulders_L;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeAssHalf1L;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeAssHalf1R;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeAssHalf2L;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeAssHalf2R;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable PullDownAssHalf1L;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable PullDownAssHalf1R;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable PullDownAssHalf2L;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable PullDownAssHalf2R;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeCrotchF;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable PullDownAssL;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable PullDownAssR;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeTorzoHalf1F;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeTorzoHalf2F;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeTorzoHalf1B;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeTorzoHalf2B;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeChestHalf1L;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeChestHalf1R;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeChestHalf2L;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeChestHalf2R;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeHipsHalf1L;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeHipsHalf1R;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeHipsHalf2L;

		[ReadOnlyUI]
		public GuiaDeRopaInteractable ExposeHipsHalf2R;

		private GuiaDeRopaInteractable[] m_guias;

		private Dictionary<int, GuiaDeRopaInteractable> m_dic;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public IReadOnlyList<GuiaDeRopaInteractable> guias => m_guias;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_DrawOnTopVolumes == null)
			{
				throw new ArgumentNullException("m_DrawOnTopVolumes", "m_DrawOnTopVolumes null reference.");
			}
			m_GuiasParaInteracionesDeRopaHelper = this.GetComponentEnRoot<GuiasParaInteracionesDeRopaHelper>();
			if (m_GuiasParaInteracionesDeRopaHelper == null)
			{
				throw new ArgumentNullException("m_GuiasParaInteracionesDeRopaHelper", "m_GuiasParaInteracionesDeRopaHelper null reference.");
			}
			if (guiaPrefab == null)
			{
				throw new ArgumentNullException("guiaPrefab", "guiaPrefab null reference.");
			}
			ExposeVagAnus_R = base.transform.FindChildNotNull("ExposeVagAnus_R").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeVagAnus_L = base.transform.FindChildNotNull("ExposeVagAnus_L").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeLegs_R = base.transform.FindChildNotNull("ExposeLegs_R").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeLegs_L = base.transform.FindChildNotNull("ExposeLegs_L").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeAss_R = base.transform.FindChildNotNull("ExposeAss_R").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeAss_L = base.transform.FindChildNotNull("ExposeAss_L").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeAssSide_R = base.transform.FindChildNotNull("ExposeAssSide_R").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeAssSide_L = base.transform.FindChildNotNull("ExposeAssSide_L").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeNipples_R = base.transform.FindChildNotNull("ExposeNipples_R").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeNipples_L = base.transform.FindChildNotNull("ExposeNipples_L").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeShoulders_R = base.transform.FindChildNotNull("ExposeShoulders_R").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeShoulders_L = base.transform.FindChildNotNull("ExposeShoulders_L").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeAssHalf1L = base.transform.FindChildNotNull("ExposeAssHalf1L").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeAssHalf1R = base.transform.FindChildNotNull("ExposeAssHalf1R").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeAssHalf2L = base.transform.FindChildNotNull("ExposeAssHalf2L").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeAssHalf2R = base.transform.FindChildNotNull("ExposeAssHalf2R").GetComponentNotNull<GuiaDeRopaInteractable>();
			PullDownAssHalf1L = base.transform.FindChildNotNull("PullDownAssHalf1L").GetComponentNotNull<GuiaDeRopaInteractable>();
			PullDownAssHalf1R = base.transform.FindChildNotNull("PullDownAssHalf1R").GetComponentNotNull<GuiaDeRopaInteractable>();
			PullDownAssHalf2L = base.transform.FindChildNotNull("PullDownAssHalf2L").GetComponentNotNull<GuiaDeRopaInteractable>();
			PullDownAssHalf2R = base.transform.FindChildNotNull("PullDownAssHalf2R").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeCrotchF = base.transform.FindChildNotNull("ExposeCrotchF").GetComponentNotNull<GuiaDeRopaInteractable>();
			PullDownAssL = base.transform.FindChildNotNull("PullDownAssL").GetComponentNotNull<GuiaDeRopaInteractable>();
			PullDownAssR = base.transform.FindChildNotNull("PullDownAssR").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeTorzoHalf1F = base.transform.FindChildNotNull("ExposeTorzoHalf1F").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeTorzoHalf2F = base.transform.FindChildNotNull("ExposeTorzoHalf2F").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeTorzoHalf1B = base.transform.FindChildNotNull("ExposeTorzoHalf1B").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeTorzoHalf2B = base.transform.FindChildNotNull("ExposeTorzoHalf2B").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeChestHalf1L = base.transform.FindChildNotNull("ExposeChestHalf1L").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeChestHalf1R = base.transform.FindChildNotNull("ExposeChestHalf1R").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeChestHalf2L = base.transform.FindChildNotNull("ExposeChestHalf2L").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeChestHalf2R = base.transform.FindChildNotNull("ExposeChestHalf2R").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeHipsHalf1L = base.transform.FindChildNotNull("ExposeHipsHalf1L").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeHipsHalf1R = base.transform.FindChildNotNull("ExposeHipsHalf1R").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeHipsHalf2L = base.transform.FindChildNotNull("ExposeHipsHalf2L").GetComponentNotNull<GuiaDeRopaInteractable>();
			ExposeHipsHalf2R = base.transform.FindChildNotNull("ExposeHipsHalf2R").GetComponentNotNull<GuiaDeRopaInteractable>();
			Renderer component = guiaPrefab.GetComponent<Renderer>();
			ExposeVagAnus_R.Init(MapaDeRopa.Interaciones.exposeVagAnusR, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeVagAnus_R), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeVagAnus_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeVagAnus_001_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeVagAnus_001_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeVagAnus_R);
			ExposeVagAnus_L.Init(MapaDeRopa.Interaciones.exposeVagAnusL, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeVagAnus_L), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeVagAnus_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeVagAnus_001_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeVagAnus_001_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeVagAnus_L);
			ExposeLegs_R.Init(MapaDeRopa.Interaciones.exposeLegR, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeLegs_R), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeLegs_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeLegs_001_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_R);
			ExposeLegs_L.Init(MapaDeRopa.Interaciones.exposeLegL, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeLegs_L), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeLegs_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeLegs_001_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_L);
			ExposeAss_R.Init(MapaDeRopa.Interaciones.exposeAssR, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeAss_R), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_001_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_002_R);
			ExposeAss_L.Init(MapaDeRopa.Interaciones.exposeAssL, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeAss_L), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_001_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_002_L);
			ExposeAssSide_R.Init(MapaDeRopa.Interaciones.exposeAssSideR, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeAssSide_R), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAssSide_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAssSide_001_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAssSide_002_R);
			ExposeAssSide_L.Init(MapaDeRopa.Interaciones.exposeAssSideL, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeAssSide_L), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAssSide_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAssSide_001_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAssSide_002_L);
			ExposeNipples_R.Init(MapaDeRopa.Interaciones.exposeNipplesR, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeNipples_R), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeNipples_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeNipples_001_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeNipples_002_R);
			ExposeNipples_L.Init(MapaDeRopa.Interaciones.exposeNipplesL, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeNipples_L), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeNipples_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeNipples_001_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeNipples_002_L);
			ExposeShoulders_R.Init(MapaDeRopa.Interaciones.exposeShouldersR, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeShoulders_R), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeShoulders_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeShoulders_001_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeShoulders_002_R);
			ExposeShoulders_L.Init(MapaDeRopa.Interaciones.exposeShouldersL, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeShoulders_L), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeShoulders_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeShoulders_001_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeShoulders_002_L);
			ExposeAssHalf1L.Init(MapaDeRopa.Interaciones.exposeAssHalf1L, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeAssHalf1L), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_001_L);
			ExposeAssHalf1R.Init(MapaDeRopa.Interaciones.exposeAssHalf1R, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeAssHalf1R), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_001_R);
			ExposeAssHalf2L.Init(MapaDeRopa.Interaciones.exposeAssHalf2L, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeAssHalf2L), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_001_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_002_L);
			ExposeAssHalf2R.Init(MapaDeRopa.Interaciones.exposeAssHalf2R, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeAssHalf2R), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_001_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_002_R);
			PullDownAssHalf1L.Init(MapaDeRopa.Interaciones.pullDownAssHalf1L, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(PullDownAssHalf1L), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_002_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_001_L);
			PullDownAssHalf1R.Init(MapaDeRopa.Interaciones.pullDownAssHalf1R, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(PullDownAssHalf1R), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_002_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_001_R);
			PullDownAssHalf2L.Init(MapaDeRopa.Interaciones.pullDownAssHalf2L, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(PullDownAssHalf2L), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_001_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_L);
			PullDownAssHalf2R.Init(MapaDeRopa.Interaciones.pullDownAssHalf2R, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(PullDownAssHalf2R), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_001_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_R);
			ExposeCrotchF.Init(MapaDeRopa.Interaciones.exposeCrotchF, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeCrotchF), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeCrotch_F, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeCrotch_001_F);
			PullDownAssL.Init(MapaDeRopa.Interaciones.pullDownAssL, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(PullDownAssL), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_002_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_001_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_L);
			PullDownAssR.Init(MapaDeRopa.Interaciones.pullDownAssR, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(PullDownAssR), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_002_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_001_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeAss_R);
			ExposeTorzoHalf1F.Init(MapaDeRopa.Interaciones.exposeTorzoHalf1F, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeTorzoHalf1F), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeTorzo_F, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeTorzo_001_F);
			ExposeTorzoHalf2F.Init(MapaDeRopa.Interaciones.exposeTorzoHalf2F, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeTorzoHalf2F), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeTorzo_001_F, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeTorzo_002_F);
			ExposeTorzoHalf1B.Init(MapaDeRopa.Interaciones.exposeTorzoHalf1B, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeTorzoHalf1B), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeTorzo_B, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeTorzo_001_B);
			ExposeTorzoHalf2B.Init(MapaDeRopa.Interaciones.exposeTorzoHalf2B, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeTorzoHalf2B), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeTorzo_001_B, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeTorzo_002_B);
			ExposeChestHalf1L.Init(MapaDeRopa.Interaciones.exposeChestLateralHalf1L, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeChestHalf1L), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeChestLateral_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeChestLateral_001_L);
			ExposeChestHalf2L.Init(MapaDeRopa.Interaciones.exposeChestLateralHalf2L, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeChestHalf2L), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeChestLateral_001_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeChestLateral_002_L);
			ExposeChestHalf1R.Init(MapaDeRopa.Interaciones.exposeChestLateralHalf1R, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeChestHalf1R), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeChestLateral_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeChestLateral_001_R);
			ExposeChestHalf2R.Init(MapaDeRopa.Interaciones.exposeChestLateralHalf2R, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeChestHalf2R), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeChestLateral_001_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeChestLateral_002_R);
			ExposeHipsHalf1L.Init(MapaDeRopa.Interaciones.exposeHipsHalf1L, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeHipsHalf1L), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeHips_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeHips_001_L);
			ExposeHipsHalf2L.Init(MapaDeRopa.Interaciones.exposeHipsHalf2L, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeHipsHalf2L), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeHips_001_L, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeHips_002_L);
			ExposeHipsHalf1R.Init(MapaDeRopa.Interaciones.exposeHipsHalf1R, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeHipsHalf1R), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeHips_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeHips_001_R);
			ExposeHipsHalf2R.Init(MapaDeRopa.Interaciones.exposeHipsHalf2R, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(ExposeHipsHalf2R), m_GuiasParaInteracionesDeRopaHelper.guias.ExposeHips_001_R, m_GuiasParaInteracionesDeRopaHelper.guias.ExposeHips_002_R);
			List<GuiaDeRopaInteractable> source = new List<GuiaDeRopaInteractable>
			{
				ExposeVagAnus_R, ExposeVagAnus_L, ExposeLegs_R, ExposeLegs_L, ExposeAss_R, ExposeAss_L, ExposeAssSide_R, ExposeAssSide_L, ExposeNipples_R, ExposeNipples_L,
				ExposeShoulders_R, ExposeShoulders_L, ExposeAssHalf1L, ExposeAssHalf1R, ExposeAssHalf2L, ExposeAssHalf2R, PullDownAssHalf1L, PullDownAssHalf1R, PullDownAssHalf2L, PullDownAssHalf2R,
				ExposeCrotchF, PullDownAssL, PullDownAssR, ExposeTorzoHalf1F, ExposeTorzoHalf2F, ExposeTorzoHalf1B, ExposeTorzoHalf2B, ExposeChestHalf1L, ExposeChestHalf1R, ExposeChestHalf2L,
				ExposeChestHalf2R, ExposeHipsHalf1L, ExposeHipsHalf1R, ExposeHipsHalf2L, ExposeHipsHalf2R
			};
			m_guias = source.Distinct().ToArray();
			m_guias.ForEach(delegate(GuiaDeRopaInteractable g)
			{
				g.gameObject.AddComponent<EstimulosDeGuiaDeRopaInteractable>();
			});
			m_dic = m_guias.ToDictionary((GuiaDeRopaInteractable guia) => (int)guia.interaccion);
		}

		public GuiaDeRopaInteractable ObtenerGuia(MapaDeRopa.Interaciones interaccion)
		{
			if (!m_dic.TryGetValue((int)interaccion, out var value))
			{
				return null;
			}
			return value;
		}

		public override void OnUpdateEvent1()
		{
			bool activeSelf = m_DrawOnTopVolumes.activeSelf;
			bool flag = m_DrawOnTopOR.Or(valor: false);
			if (activeSelf != flag)
			{
				m_DrawOnTopVolumes.SetActive(flag);
			}
		}
	}
}
