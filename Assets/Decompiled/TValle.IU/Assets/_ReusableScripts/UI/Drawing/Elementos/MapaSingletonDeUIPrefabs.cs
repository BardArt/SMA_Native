using System;
using Assets.TValle.IU.Runtime.Drawing.Elementos;
using Assets.TValle.IU.Runtime.Drawing.Elementos.AutoRatingProfilesDeGrupos;
using Assets.TValle.IU.Runtime.Drawing.Elementos.InIc;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Elementos.Modales;
using InputIcons;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing.Elementos
{
	[CreateAssetMenu(fileName = "MapaSingletonDeUIPrefabs", menuName = "Objetos/UI/Mapa Singleton De UI Prefabs")]
	public sealed class MapaSingletonDeUIPrefabs : MapaSingleton<MapaSingletonDeUIPrefabs>
	{
		[Header("Controles")]
		public GameObject separador;

		public GameObject espacio;

		public BotonElement botonDePanel;

		public BotonElementConfirmable botonDePanelConfirmable;

		public TituloElement titulo;

		public SimpleLabelElement label;

		public LabelParElement labelPar;

		public LabelParElement labelConrtoLAbelLargoPar;

		public LabelParElement infoLabel;

		public LevelElementToolTip levelLabelLargo;

		public LevelElementToolTip levelInfo;

		public ReputacionInfo reputacionInfo;

		public ImagenFieldElement Imagen;

		public DeslizableElement deslizable;

		public DeslizableElementToolTip deslizableConToolTip;

		public DeslizableElementHelpButton deslizableHelpBoton;

		public DeslizableElementToolTip deslizableLabelCorto;

		public InputElementToolTip inputToolTip;

		public DesplegableElement desplegable;

		public DesplegableElementHelpButton desplegableHelpBoton;

		public DesplegableElementToolTip desplegableConToolTip;

		public DesplegableElementToolTip desplegableCompacto;

		public DesplegableElementToolTip desplegableLabelCorto;

		public BotonElementBase clickableLabelDescriptable;

		public BotonElementBase clickableLabel;

		public BotonElementBase clickableLabelConValor;

		public BotonElementBase clickableFavoritableLabel;

		public BotonElementBase clickableLabelDescriptableCompacto;

		public UIElemento toggle;

		public UIElemento colorToggle;

		public UIElemento analogueCalibration;

		public UIElemento pareonPanelButton;

		public UIElemento discordPanelButton;

		public UIElemento labelYDesciption;

		public UIElemento hairTroubleshooting;

		public SelectablePortrait selectablePortrait;

		public SelectablePosePortrait selectablePosePortrait;

		public SelectableOfficePortrait selectableOfficePortrait;

		public SelectableGesturePortrait selectableGesturePortrait;

		public SelectableMakeoverPortrait selectableMakeoverPortrait;

		public SelectableOutfitPortrait selectableOutfitPortrait;

		public SelectableProfilePortrait selectableProfilePortrait;

		public SelectableWorkingModelPortrait selectableWorkingModelPortrait;

		public SelectableFavoritableGenericPortrait selectableFavoritableGenericPortrait;

		public SelectableJobPortrait selectableJobPortrait;

		public GrupoProfileIndependiente profileIndependiente;

		public GamePlayObjectiveUIElemento gameplayObjective;

		[Header("Controles In Ic")]
		public InIcMultipleBindElement inIcMultiple;

		public InIcSingleBindElement inIcSingle;

		public InIcCombo1BindElement inIcCombo1;

		[Header("Panel Controles")]
		public BotonElement controlBoton;

		public BotonIconElementConToolTip controlBotonIconToolTip;

		[Header("Paneles")]
		public ScrollablePanel scrollablePanel;

		public ScrollablePanelConBuscadorYFavoritos scrollablePanelDeItemsConBuscador;

		public ScrollablePanelConBuscadorYFavoritos scrollablePanelDePortraitsConBuscador;

		public NestedContainer nestedContainer;

		public NestedContainerConTitulo nestedContainerConTitulo;

		public Panel1by1 panel1by1;

		public Panel1by3 panel1by3;

		public Panel1by3 panel1by3Detalles;

		public ScrollablePortraitPanel scrollablePortraitPanel;

		public ScrollablePosePortraitPanel scrollablePosePortraitPanel;

		public ScrollableGesturePortraitPanel scrollableGesturePortraitPanel;

		public ScrollableMakeoverPortraitPanel scrollableMakeoverPortraitPanel;

		public ScrollableOutfitsPortraitPanel scrollableOutfitPortraitPanel;

		public ScrollableProfilePortraitPanel scrollableProfilePortraitPanel;

		public ScrollableCurrentWorkingModelsPortraitPanel scrollableWorkingModelsPortraitsPanel;

		public ScrollableJobPortraitPanel scrollableJobPortraitPanel;

		public ScrollableOfficePortraitPanel scrollableOfficePortraitPanel;

		public ScrollablePanel objectivesPanel;

		public PrimaryColorToggles colorContainer;

		public AutoRatingProfilesEditor autoRatingProfilesEditor;

		public AutoRatingProfilesDeGruposPanel autoRatingProfilesDeGruposPanel;

		public ScrollablePanel thanksPanel;

		[Header("Panel Backgrounds")]
		public Sprite panelBackgroundsSelection;

		public Sprite panelBackgroundsWindow;

		protected override void OnJuegoLanzado()
		{
			if (reputacionInfo == null)
			{
				throw new ArgumentNullException("reputacionInfo", "reputacionInfo null reference.");
			}
			if (inIcMultiple == null)
			{
				throw new ArgumentNullException("inIcMultiple", "inIcMultiple null reference.");
			}
			if (inIcSingle == null)
			{
				throw new ArgumentNullException("inIcSingle", "inIcSingle null reference.");
			}
			if (inIcCombo1 == null)
			{
				throw new ArgumentNullException("inIcCombo1", "inIcCombo1 null reference.");
			}
			inIcMultiple.GetComponentInChildren<II_UIRebindMultipleBindingsBehaviour>().enabled = false;
			inIcSingle.GetComponentInChildren<II_UIRebindInputActionImageBehaviour>().enabled = false;
			inIcCombo1.GetComponentInChildren<InIcCombo1BindElement>().enabled = false;
			if (panelBackgroundsSelection == null)
			{
				throw new ArgumentNullException("panelBackgroundsSelection", "panelBackgroundsSelection null reference.");
			}
			if (panelBackgroundsWindow == null)
			{
				throw new ArgumentNullException("panelBackgroundsWindow", "panelBackgroundsWindow null reference.");
			}
			if (separador == null)
			{
				throw new ArgumentNullException("separador", "separador null reference.");
			}
			if (espacio == null)
			{
				throw new ArgumentNullException("espacio", "espacio null reference.");
			}
			if (botonDePanel == null)
			{
				throw new ArgumentNullException("botonDePanel", "botonDePanel null reference.");
			}
			if (botonDePanelConfirmable == null)
			{
				throw new ArgumentNullException("botonDePanelConfirmable", "botonDePanelConfirmable null reference.");
			}
			if (pareonPanelButton == null)
			{
				throw new ArgumentNullException("pareonPanelButton", "pareonPanelButton null reference.");
			}
			if (discordPanelButton == null)
			{
				throw new ArgumentNullException("discordPanelButton", "discordPanelButton null reference.");
			}
			if (labelYDesciption == null)
			{
				throw new ArgumentNullException("labelYDesciption", "labelYDesciption null reference.");
			}
			if (desplegable == null)
			{
				throw new ArgumentNullException("desplegable", "desplegable null reference.");
			}
			if (desplegableHelpBoton == null)
			{
				throw new ArgumentNullException("desplegableHelpBoton", "desplegableHelpBoton null reference.");
			}
			if (desplegableConToolTip == null)
			{
				throw new ArgumentNullException("desplegableConToolTip", "desplegableConToolTip null reference.");
			}
			if (desplegableCompacto == null)
			{
				throw new ArgumentNullException("desplegableCompacto", "desplegableCompacto null reference.");
			}
			if (desplegableLabelCorto == null)
			{
				throw new ArgumentNullException("desplegableLabelCorto", "desplegableLabelCorto null reference.");
			}
			if (deslizable == null)
			{
				throw new ArgumentNullException("deslizable", "deslizable null reference.");
			}
			if (deslizableConToolTip == null)
			{
				throw new ArgumentNullException("deslizableConToolTip", "deslizableConToolTip null reference.");
			}
			if (deslizableHelpBoton == null)
			{
				throw new ArgumentNullException("deslizableHelpBoton", "deslizableHelpBoton null reference.");
			}
			if (deslizableLabelCorto == null)
			{
				throw new ArgumentNullException("deslizableLabelCorto", "deslizableLabelCorto null reference.");
			}
			if (inputToolTip == null)
			{
				throw new ArgumentNullException("inputElementToolTip", "inputElementToolTip null reference.");
			}
			if (profileIndependiente == null)
			{
				throw new ArgumentNullException("profile", "profile null reference.");
			}
			if (titulo == null)
			{
				throw new ArgumentNullException("titulo", "titulo null reference.");
			}
			if (label == null)
			{
				throw new ArgumentNullException("label", "label null reference.");
			}
			if (labelPar == null)
			{
				throw new ArgumentNullException("labelPar", "labelPar null reference.");
			}
			if (labelConrtoLAbelLargoPar == null)
			{
				throw new ArgumentNullException("labelConrtoLAbelLargoPar", "labelConrtoLAbelLargoPar null reference.");
			}
			if (infoLabel == null)
			{
				throw new ArgumentNullException("infoLabel", "infoLabel null reference.");
			}
			if (levelLabelLargo == null)
			{
				throw new ArgumentNullException("levelLabelLargo", "levelLabelLargo null reference.");
			}
			if (levelInfo == null)
			{
				throw new ArgumentNullException("levelInfo", "levelInfo null reference.");
			}
			if (Imagen == null)
			{
				throw new ArgumentNullException("Imagen", "Imagen null reference.");
			}
			if (clickableLabelDescriptable == null)
			{
				throw new ArgumentNullException("clickableLabelDescriptable", "clickableLabelDescriptable null reference.");
			}
			if (clickableLabel == null)
			{
				throw new ArgumentNullException("clickableLabel", "clickableLabel null reference.");
			}
			if (clickableLabelConValor == null)
			{
				throw new ArgumentNullException("clickableLabelConValor", "clickableLabelConValor null reference.");
			}
			if (clickableFavoritableLabel == null)
			{
				throw new ArgumentNullException("clickableLabelFavoritable", "clickableLabelFavoritable null reference.");
			}
			if (clickableLabelDescriptableCompacto == null)
			{
				throw new ArgumentNullException("clickableLabelDescriptableCompacto", "clickableLabelDescriptableCompacto null reference.");
			}
			if (toggle == null)
			{
				throw new ArgumentNullException("toggle", "toggle null reference.");
			}
			if (colorToggle == null)
			{
				throw new ArgumentNullException("colorToggle", "colorToggle null reference.");
			}
			if (controlBoton == null)
			{
				throw new ArgumentNullException("controlBoton", "controlBoton null reference.");
			}
			if (controlBotonIconToolTip == null)
			{
				throw new ArgumentNullException("controlBotonIconToolTip", "controlBotonIconToolTip null reference.");
			}
			if (gameplayObjective == null)
			{
				throw new ArgumentNullException("gameplayObjective", "gameplayObjective null reference.");
			}
			if (analogueCalibration == null)
			{
				throw new ArgumentNullException("analogueCalibration", "analogueCalibration null reference.");
			}
			if (hairTroubleshooting == null)
			{
				throw new ArgumentNullException("hairTroubleshooting", "hairTroubleshooting null reference.");
			}
			if (scrollablePanel == null)
			{
				throw new ArgumentNullException("scrollablePanel", "scrollablePanel null reference.");
			}
			if (objectivesPanel == null)
			{
				throw new ArgumentNullException("objectivesPanel", "objectivesPanel null reference.");
			}
			if (scrollablePanelDeItemsConBuscador == null)
			{
				throw new ArgumentNullException("scrollablePanelDeItemsConBuscador", "scrollablePanelDeItemsConBuscador null reference.");
			}
			if (scrollablePanelDePortraitsConBuscador == null)
			{
				throw new ArgumentNullException("scrollablePanelDePortraitsConBuscador", "scrollablePanelDePortraitsConBuscador null reference.");
			}
			if (nestedContainer == null)
			{
				throw new ArgumentNullException("nestedContainer", "nestedContainer null reference.");
			}
			if (nestedContainerConTitulo == null)
			{
				throw new ArgumentNullException("nestedContainerConTitulo", "nestedContainerConTitulo null reference.");
			}
			if (panel1by1 == null)
			{
				throw new ArgumentNullException("panel1by1", "panel1by1 null reference.");
			}
			if (panel1by3 == null)
			{
				throw new ArgumentNullException("panel1by3", "panel1by3 null reference.");
			}
			if (panel1by3Detalles == null)
			{
				throw new ArgumentNullException("panel1by3Detalles", "panel1by3Detalles null reference.");
			}
			if (selectablePortrait == null)
			{
				throw new ArgumentNullException("selectablePortrait", "selectablePortrait null reference.");
			}
			if (selectablePosePortrait == null)
			{
				throw new ArgumentNullException("selectablePosePortrait", "selectablePosePortrait null reference.");
			}
			if (selectableOfficePortrait == null)
			{
				throw new ArgumentNullException("selectableOfficePortrait", "selectableOfficePortrait null reference.");
			}
			if (selectableGesturePortrait == null)
			{
				throw new ArgumentNullException("selectableGesturePortrait", "selectableGesturePortrait null reference.");
			}
			if (selectableMakeoverPortrait == null)
			{
				throw new ArgumentNullException("selectableMakeoverPortrait", "selectableMakeoverPortrait null reference.");
			}
			if (selectableOutfitPortrait == null)
			{
				throw new ArgumentNullException("selectableOutfitPortrait", "selectableOutfitPortrait null reference.");
			}
			if (scrollablePortraitPanel == null)
			{
				throw new ArgumentNullException("scrollablePortraitPanel", "scrollablePortraitPanel null reference.");
			}
			if (scrollablePosePortraitPanel == null)
			{
				throw new ArgumentNullException("scrollablePosePortraitPanel", "scrollablePosePortraitPanel null reference.");
			}
			if (scrollableGesturePortraitPanel == null)
			{
				throw new ArgumentNullException("scrollableGesturePortraitPanel", "scrollableGesturePortraitPanel null reference.");
			}
			if (scrollableMakeoverPortraitPanel == null)
			{
				throw new ArgumentNullException("scrollableMakeoverPortraitPanel", "scrollableMakeoverPortraitPanel null reference.");
			}
			if (scrollableOutfitPortraitPanel == null)
			{
				throw new ArgumentNullException("scrollableOutfitPortraitPanel", "scrollableOutfitPortraitPanel null reference.");
			}
			if (scrollableProfilePortraitPanel == null)
			{
				throw new ArgumentNullException("scrollableProfilePortraitPanel", "scrollableProfilePortraitPanel null reference.");
			}
			if (scrollableWorkingModelsPortraitsPanel == null)
			{
				throw new ArgumentNullException("scrollableWorkingModelsPortraitsPanel", "scrollableWorkingModelsPortraitsPanel null reference.");
			}
			if (scrollableJobPortraitPanel == null)
			{
				throw new ArgumentNullException("scrollableJobPortraitPanel", "scrollableJobPortraitPanel null reference.");
			}
			if (scrollableOfficePortraitPanel == null)
			{
				throw new ArgumentNullException("scrollableOfficePortraitPanel", "scrollableOfficePortraitPanel null reference.");
			}
			if (colorContainer == null)
			{
				throw new ArgumentNullException("colorContainer", "colorContainer null reference.");
			}
			if (autoRatingProfilesEditor == null)
			{
				throw new ArgumentNullException("autoRatingProfilesEditor", "autoRatingProfilesEditor null reference.");
			}
			if (selectableProfilePortrait == null)
			{
				throw new ArgumentNullException("selectableProfilePortrait", "selectableProfilePortrait null reference.");
			}
			if (selectableJobPortrait == null)
			{
				throw new ArgumentNullException("selectableJobPortrait", "selectableJobPortrait null reference.");
			}
			if (selectableFavoritableGenericPortrait == null)
			{
				throw new ArgumentNullException("selectableFavoritableGenericPortrait", "selectableFavoritableGenericPortrait null reference.");
			}
			if (selectableWorkingModelPortrait == null)
			{
				throw new ArgumentNullException("selectableWorkingModelPortrait", "selectableWorkingModelPortrait null reference.");
			}
			if (autoRatingProfilesDeGruposPanel == null)
			{
				throw new ArgumentNullException("autoRatingProfilesDeGruposPanel", "autoRatingProfilesDeGruposPanel null reference.");
			}
			if (thanksPanel == null)
			{
				throw new ArgumentNullException("thanksPanel", "thanksPanel null reference.");
			}
		}
	}
}
