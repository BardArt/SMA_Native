using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Plugins.Runtime.UI;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;
using UnityEngine;

namespace Assets.Productos.Juegos.Scripts.BeachGirl.UI.EditingModels.Modelos
{
	[Serializable]
	[Modelo]
	[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
	[HeightDinamico(dinamicoMethodTarget = "GetHeight")]
	[LabelDinamico(dinamicoMethodTarget = "GetTittle")]
	[Panel(tipo = TipoDePanel.nestedContainerConTitulo)]
	[IconPanelControl(listiner = "Remover", toolTip = "Take this off")]
	public class DesignerEditOutfitEditPrendaModel
	{
		[NonSerialized]
		[Ignore]
		public string title = "Item Name";

		[Ignore]
		public PiezaDeRopaBase prenda;

		[Modelo]
		public List<DesignerEditOutfitEditMaterialModel> materialesModels = new List<DesignerEditOutfitEditMaterialModel>();

		private static List<Material> m_tempMaterials = new List<Material>();

		public event Action<DesignerEditOutfitEditPrendaModel> takeOffClicked;

		public event Action<MaterialParaRopaData, DesignerEditOutfitEditMaterialModel, DesignerEditOutfitEditPrendaModel> materialChanged;

		public string GetTittle()
		{
			return title;
		}

		public int GetHeight()
		{
			return 50 + materialesModels.Count * 170 + 20;
		}

		public void LoadMaterials()
		{
			materialesModels.Clear();
			if (prenda == null)
			{
				Debug.LogException(new ArgumentNullException("prenda", "prenda null reference."));
				return;
			}
			MaterialesParaRopa instance = AsyncSingleton<MaterialesParaRopa>.instance;
			List<List<MaterialParaRopaData>> list = new List<List<MaterialParaRopaData>>();
			instance.LoadPosiblesMaterialesDePrenda(prenda.dataDeRopa.stringId, list);
			Material[] sharedMaterials = prenda.skinnedMeshRenderer.sharedMaterials;
			for (int i = 0; i < list.Count; i++)
			{
				List<MaterialParaRopaData> list2 = list[i];
				string[] materialesPosiblesDisplay = list2.Select((MaterialParaRopaData p) => p.nombreCompleto.GetLocalizedText()).ToArray();
				MaterialParaRopaData materialParaRopaData = null;
				if (prenda.materialesData.ContieneIndexReadOnly(i))
				{
					SlotDeMaterialDeRopa slotMat = prenda.materialesData[i];
					materialParaRopaData = list2.FirstOrDefault((MaterialParaRopaData d) => d.stringId == slotMat.materialIDString);
				}
				Color color = Color.white;
				if (((IReadOnlyCollection<Material>)(object)sharedMaterials).ContieneIndexReadOnly(i))
				{
					color = sharedMaterials[i].GetColor(PiezasDeRopaLoader._BaseColorID);
				}
				DesignerEditOutfitEditMaterialModel designerEditOutfitEditMaterialModel = new DesignerEditOutfitEditMaterialModel
				{
					materialIndex = i,
					materialsData = list2,
					materialesPosiblesDisplay = materialesPosiblesDisplay,
					material = ((materialParaRopaData != null) ? materialParaRopaData.nombreCompleto.GetLocalizedText() : "Not Found"),
					color = color
				};
				designerEditOutfitEditMaterialModel.materialChanged += MatModel_materialChanged;
				designerEditOutfitEditMaterialModel.colorChanged += MatModel_colorChanged;
				materialesModels.Add(designerEditOutfitEditMaterialModel);
			}
		}

		private void MatModel_colorChanged(Color arg1, DesignerEditOutfitEditMaterialModel arg2)
		{
			if (prenda == null)
			{
				Debug.LogException(new ArgumentNullException("prenda", "prenda null reference."));
			}
			else
			{
				prenda.ChangeMainColor(arg2.materialIndex, arg1);
			}
		}

		private void MatModel_materialChanged(MaterialParaRopaData arg1, DesignerEditOutfitEditMaterialModel arg2)
		{
			this.materialChanged?.Invoke(arg1, arg2, this);
		}

		public void Remover()
		{
			this.takeOffClicked?.Invoke(this);
		}
	}
}
