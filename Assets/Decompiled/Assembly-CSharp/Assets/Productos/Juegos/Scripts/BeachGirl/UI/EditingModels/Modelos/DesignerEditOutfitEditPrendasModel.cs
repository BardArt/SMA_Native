using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;
using UnityEngine;

namespace Assets.Productos.Juegos.Scripts.BeachGirl.UI.EditingModels.Modelos
{
	[Serializable]
	[Modelo]
	[FontProConfigUI(alignment = TextAlignmentOptions.Midline)]
	[Panel(tipo = TipoDePanel.nestedContainerConTitulo, width = 450)]
	[Label("Wearing")]
	public class DesignerEditOutfitEditPrendasModel
	{
		[Ignore]
		public List<PiezaDeRopaBase> currentPrendasPuestasDeTipo;

		[Modelo]
		public List<DesignerEditOutfitEditPrendaModel> currentPrendasPuestasDeTipoModels;

		public event Action<DesignerEditOutfitEditPrendaModel, DesignerEditOutfitEditPrendasModel> takeOffClicked;

		public event Action<MaterialParaRopaData, DesignerEditOutfitEditMaterialModel, DesignerEditOutfitEditPrendaModel, DesignerEditOutfitEditPrendasModel> materialChanged;

		public void LoadElements(MapaDeRopa.TipoDePrenda tipo)
		{
			IRopaManager ropa = GetManager();
			if (ropa != null)
			{
				currentPrendasPuestasDeTipo = ropa.piezasPuestas.Where((PiezaDeRopaBase r) => r.dataDeRopa.tipoDePrenda == tipo).ToList();
				currentPrendasPuestasDeTipo.ForEach(delegate(PiezaDeRopaBase r)
				{
					ropa.OcultarPieza(r.dataDeRopa.stringId, ocultar: false, null);
				});
				currentPrendasPuestasDeTipoModels = currentPrendasPuestasDeTipo.Select((PiezaDeRopaBase p) => new DesignerEditOutfitEditPrendaModel
				{
					title = p.dataDeRopa.nombreCompleto.GetLocalizedText(),
					prenda = p
				}).ToList();
				currentPrendasPuestasDeTipoModels.ForEach(delegate(DesignerEditOutfitEditPrendaModel m)
				{
					m.takeOffClicked += M_takeOffClicked;
				});
				currentPrendasPuestasDeTipoModels.ForEach(delegate(DesignerEditOutfitEditPrendaModel m)
				{
					m.materialChanged += M_materialChanged;
				});
				currentPrendasPuestasDeTipoModels.ForEach(delegate(DesignerEditOutfitEditPrendaModel m)
				{
					m.LoadMaterials();
				});
			}
		}

		private void M_materialChanged(MaterialParaRopaData arg1, DesignerEditOutfitEditMaterialModel arg2, DesignerEditOutfitEditPrendaModel arg3)
		{
			this.materialChanged?.Invoke(arg1, arg2, arg3, this);
		}

		private void M_takeOffClicked(DesignerEditOutfitEditPrendaModel obj)
		{
			IRopaManager manager = GetManager();
			if (manager != null)
			{
				manager.RemovePieza(obj.prenda.dataDeRopa.stringId, destroy: true, null);
				this.takeOffClicked?.Invoke(obj, this);
			}
		}

		private IRopaManager GetManager()
		{
			TargetChar current = CurrentMainCharacter<CurrentTargetChar, TargetChar>.current;
			if (current == null)
			{
				Debug.LogError("No se pudo obtener el personaje target");
				return null;
			}
			IRopaManager ropaManager = current.character?.GetComponentInChildren<IRopaManager>();
			if (ropaManager == null)
			{
				Debug.LogError("No se pudo obtener RopaManager de personaje " + current.character?.nombreCompleto, current);
				return null;
			}
			return ropaManager;
		}
	}
}
