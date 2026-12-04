using System.Collections;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime;
using Assets.Productos.Juegos.Scripts.BeachGirl.UI.EditingModels.Modelos;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Reflecciones;
using UnityEngine;

namespace Assets.Productos.Juegos.Scripts.BeachGirl.UI.EditingModels
{
	public class PanelDesigner : PanelBaseQuadModel<DesignerOptionsModel, DesignerEditApparenceModel, DesignerEditOutfitModel, DesignerEditOutfitTypeModel>
	{
		[ReadOnlyUI]
		[SerializeField]
		private bool m_isEditingApparence;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_isEditingCloting;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_isEditingClotingType;

		[ReadOnlyUI]
		[SerializeField]
		private MapaDeRopa.TipoDePrenda m_editingClotingType;

		private GlobalUpdater.Corrutina m_CheckShowingCorutine;

		private GlobalUpdater.Corrutina m_CheckEditingApparenceCorutine;

		private GlobalUpdater.Corrutina m_CheckNakedCorutine;

		[SerializeReference]
		private ModificadorDeBool m_camerasEnabled;

		protected override object ObtenerModeloAUsar(bool esParaDibujar)
		{
			if (m_isEditingApparence)
			{
				return m_b;
			}
			if (m_isEditingCloting)
			{
				return m_c;
			}
			if (m_isEditingClotingType)
			{
				return m_d;
			}
			return m_a;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_camerasEnabled = Singleton<PlayerInputProxy>.instance.activoModificableActionAND.ObtenerModificadorNotNull(this);
			m_CheckShowingCorutine = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, CheckShowingRutine());
			m_CheckEditingApparenceCorutine = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, CheckEditingApparenceRutine());
			m_CheckNakedCorutine = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, this, CheckNakedRutine());
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			GlobalUpdater.instancia.StopCorrutina(m_CheckShowingCorutine);
			m_CheckShowingCorutine = null;
			GlobalUpdater.instancia.StopCorrutina(m_CheckEditingApparenceCorutine);
			m_CheckEditingApparenceCorutine = null;
			GlobalUpdater.instancia.StopCorrutina(m_CheckNakedCorutine);
			m_CheckNakedCorutine = null;
			m_camerasEnabled?.TryRemoverDeOwner();
			m_camerasEnabled = null;
		}

		private IEnumerator CheckShowingRutine()
		{
			ManualCorrutina.TValleWaitForSeconds w = new ManualCorrutina.TValleWaitForSeconds(1f);
			while (true)
			{
				m_camerasEnabled.valor.valor = !base.isShowing;
				yield return w;
			}
		}

		private IEnumerator CheckEditingApparenceRutine()
		{
			ManualCorrutina.TValleWaitForSeconds w = new ManualCorrutina.TValleWaitForSeconds(4f);
			while (true)
			{
				yield return w;
				Character character = CurrentMainCharacter<CurrentTargetChar, TargetChar>.current?.character;
				if (!(character == null))
				{
					IRopaManager componentEnRoot = character.GetComponentEnRoot<IRopaManager>();
					if (m_isEditingApparence)
					{
						componentEnRoot?.ToggleTodo(ocultar: true);
					}
					else
					{
						componentEnRoot?.ToggleTodo(ocultar: false);
					}
				}
			}
		}

		private IEnumerator CheckNakedRutine()
		{
			ManualCorrutina.TValleWaitForSeconds w = new ManualCorrutina.TValleWaitForSeconds(3f);
			while (true)
			{
				yield return w;
				Character character = CurrentMainCharacter<CurrentTargetChar, TargetChar>.current?.character;
				if (character == null)
				{
					continue;
				}
				IRopaManager componentEnRoot = character.GetComponentEnRoot<IRopaManager>();
				if (componentEnRoot == null)
				{
					continue;
				}
				bool flag = componentEnRoot.CantidadPiezasCubriendo(RopaCubre.pezones, ignorarOcultas: true) == 0;
				bool flag2 = componentEnRoot.CantidadPiezasCubriendo(RopaCubre.vaginaHole, ignorarOcultas: true) == 0;
				bool flag3 = componentEnRoot.CantidadPiezasCubriendo(RopaCubre.ano, ignorarOcultas: true) == 0;
				IInteraccionesDeCharacterFemenino componentEnRoot2 = character.GetComponentEnRoot<IInteraccionesDeCharacterFemenino>();
				if (componentEnRoot2 != null)
				{
					componentEnRoot2.TryObtenerSiEsValida(InteraccionSegundariaName.taparColaConManoDerecha.GetInteractionID(), out var interaccionDeCharacter);
					componentEnRoot2.TryObtenerSiEsValida(InteraccionSegundariaName.taparVagConManoIzquierda.GetInteractionID(), out var interaccionDeCharacter2);
					componentEnRoot2.TryObtenerSiEsValida(InteraccionSegundariaName.taparSenosConManoDerecha.GetInteractionID(), out var interaccionDeCharacter3);
					if (flag2)
					{
						if (interaccionDeCharacter2?.instancia?.ejecutandose != true)
						{
							interaccionDeCharacter2?.instancia?.Ejecutar(int.MaxValue, -1f, ControllerPrioridadConfig.prioridad, 1f, 0.5f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
						}
					}
					else
					{
						interaccionDeCharacter2?.instancia?.Detener();
					}
					if (!flag3 && flag)
					{
						if (interaccionDeCharacter3?.instancia?.ejecutandose != true)
						{
							interaccionDeCharacter3?.instancia?.Ejecutar(int.MaxValue, -1f, ControllerPrioridadConfig.prioridad, 1f, 0.5f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
						}
					}
					else
					{
						interaccionDeCharacter3?.instancia?.Detener();
					}
					if (flag3)
					{
						if (interaccionDeCharacter?.instancia?.ejecutandose != true)
						{
							interaccionDeCharacter?.instancia?.Ejecutar(int.MaxValue, -1f, ControllerPrioridadConfig.prioridad, 1f, 0.5f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
						}
					}
					else
					{
						interaccionDeCharacter?.instancia?.Detener();
					}
				}
				ControlladorDeGestosFacialesEmocionales componentEnRoot3 = character.GetComponentEnRoot<ControlladorDeGestosFacialesEmocionales>();
				if (componentEnRoot3 != null)
				{
					float num = 0f;
					if (flag)
					{
						num += 0.333f;
					}
					if (flag2)
					{
						num += 0.333f;
					}
					if (flag3)
					{
						num += 0.333f;
					}
					float weight = 1f - num;
					if (num > 0f)
					{
						RegistroDeFuncionesDeGestos.Cara.Sonrreir.Gestuar(componentEnRoot3, 0f, 3600f);
						RegistroDeFuncionesDeGestos.Cara.Lamentar.Gestuar(componentEnRoot3, num, 3600f);
					}
					else
					{
						RegistroDeFuncionesDeGestos.Cara.Sonrreir.Gestuar(componentEnRoot3, weight, 3600f);
						RegistroDeFuncionesDeGestos.Cara.Lamentar.Gestuar(componentEnRoot3, 0f, 3600f);
					}
				}
			}
		}

		protected override void OnBinded()
		{
			base.OnBinded();
			m_a.editApparenceClicked += M_model_editApparenceClicked;
			m_a.editOutfitClicked += M_a_editOutfitClicked;
			m_b.onDoneClicked += M_b_onDoneClicked;
			m_b.holdersModel.itemClicked += HoldersModel_itemClicked;
			m_c.onDoneClicked += M_c_onDoneClicked;
			m_c.editTipoClicked += M_c_editTipoClicked;
			m_d.goBackClicked += M_d_goBackClicked;
			m_d.existentesModel.itemClicked += ExistentesModel_itemClicked;
			m_d.puestasModel.takeOffClicked += PuestasModel_onTakeOffClicked;
			m_d.puestasModel.materialChanged += PuestasModel_materialChanged;
		}

		protected override void OnClearing()
		{
			base.OnClearing();
			m_a.editApparenceClicked -= M_model_editApparenceClicked;
			m_a.editOutfitClicked -= M_a_editOutfitClicked;
			m_b.onDoneClicked -= M_b_onDoneClicked;
			m_b.holdersModel.itemClicked -= HoldersModel_itemClicked;
			m_c.onDoneClicked -= M_c_onDoneClicked;
			m_c.editTipoClicked -= M_c_editTipoClicked;
			m_d.goBackClicked -= M_d_goBackClicked;
			m_d.existentesModel.itemClicked -= ExistentesModel_itemClicked;
			m_d.puestasModel.takeOffClicked -= PuestasModel_onTakeOffClicked;
			m_d.puestasModel.materialChanged -= PuestasModel_materialChanged;
		}

		private void M_model_editApparenceClicked(DesignerOptionsModel obj)
		{
			m_isEditingApparence = true;
			CrearYDibujar();
		}

		private void M_a_editOutfitClicked(DesignerOptionsModel obj)
		{
			m_isEditingCloting = true;
			CrearYDibujar();
		}

		private void M_b_onDoneClicked(DesignerEditApparenceModel obj)
		{
			m_isEditingApparence = false;
			CrearYDibujar();
		}

		private void HoldersModel_itemClicked(MultipleValorElemento<string, object> arg1, int arg2, HolderDeAlteradores arg3)
		{
			if (arg3 == null)
			{
				m_b.alteratorsModel.title = "Alterators";
				m_b.alteratorsModel.currentHolder = null;
				m_b.alteratorsModel.currentAlteradores = null;
				m_b.alteratorsModel.alteratorSlidersModels = null;
				return;
			}
			List<Alterador> list = new List<Alterador>();
			arg3.ObtenerAlteradores(list);
			m_b.alteratorsModel.title = arg1.item1;
			m_b.alteratorsModel.currentHolder = arg3;
			m_b.alteratorsModel.currentAlteradores = list;
			m_b.alteratorsModel.alteratorSlidersModels = new List<DesignerEditApparenceAlteratorModel>();
			for (int i = 0; i < list.Count; i++)
			{
				Alterador alterador = list[i];
				List<float> list2 = new List<float>();
				alterador.ExportarValores(list2);
				List<MultipleValorElemento<string, float>> list3 = new List<MultipleValorElemento<string, float>>(list2.Count);
				for (int j = 0; j < list2.Count; j++)
				{
					string labelDeValorIndex = alterador.GetLabelDeValorIndex(j);
					list3.Add(new MultipleValorElemento<string, float>(labelDeValorIndex, list2[j]));
				}
				string text = alterador.nombre;
				if (DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninos>.memberDeNombre.TryGetValue(text, out var value))
				{
					TextoLocalizadoAttribute currentLocalization = DibujadorDynamico.instance.GetCurrentLocalization<LabelLocalizadoAttribute>(value);
					if (currentLocalization != null && !string.IsNullOrWhiteSpace(currentLocalization.text))
					{
						text = currentLocalization.text.GetLocalizedText();
					}
				}
				m_b.alteratorsModel.alteratorSlidersModels.Add(new DesignerEditApparenceAlteratorModel
				{
					currentAlterador = alterador,
					valores = list2,
					sliders = list3,
					title = text
				});
			}
			ReDrawAlteratorsPanel();
		}

		private void M_c_editTipoClicked(DesignerEditOutfitModel arg1, MapaDeRopa.TipoDePrenda arg2)
		{
			m_isEditingCloting = false;
			m_isEditingClotingType = true;
			m_editingClotingType = arg2;
			m_d.tipo = m_editingClotingType;
			CrearYDibujar();
		}

		private void M_c_onDoneClicked(DesignerEditOutfitModel obj)
		{
			m_isEditingCloting = false;
			CrearYDibujar();
		}

		private void ExistentesModel_itemClicked(string piezaID)
		{
			IRopaManager manager = GetManager();
			if (manager != null && Singleton<GeneradorDeConjuntosDeRopaAleatoriosFemeninos>.IsInScene && !manager.piezasPuestasPorId.ContainsKey(piezaID))
			{
				List<MaterialParaRopaData> materialsData = null;
				GeneradorDeConjuntosDeRopaAleatoriosFemeninos.ObtenerMaterialesParaPrenda(piezaID, out var _, ref materialsData, ItemQuality.Common, 20f);
				Pieza piezaPrefab = GeneradorDeConjuntosDeRopaAleatoriosFemeninos.GenerarPiezaDeRopa(piezaID, materialsData);
				DisableRaycaster(5f);
				StartCoroutine(manager.AddPiezaAsync<PiezaDeRopaBase>(piezaPrefab, delegate
				{
					EnableRaycaster();
					m_d.puestasModel.LoadElements(m_editingClotingType);
					ReDrawWaeringPanel();
				}, showLoadingScreen: false));
			}
		}

		private void M_d_goBackClicked(DesignerEditOutfitTypeModel obj)
		{
			m_isEditingCloting = true;
			m_isEditingClotingType = false;
			CrearYDibujar();
		}

		private void PuestasModel_onTakeOffClicked(DesignerEditOutfitEditPrendaModel arg1, DesignerEditOutfitEditPrendasModel arg2)
		{
			arg2.LoadElements(m_editingClotingType);
			ReDrawWaeringPanel();
		}

		private void PuestasModel_materialChanged(MaterialParaRopaData arg1, DesignerEditOutfitEditMaterialModel arg2, DesignerEditOutfitEditPrendaModel arg3, DesignerEditOutfitEditPrendasModel arg4)
		{
			IRopaManager manager = GetManager();
			if (manager != null && Singleton<GeneradorDeConjuntosDeRopaAleatoriosFemeninos>.IsInScene)
			{
				DisableRaycaster(5f);
				StartCoroutine(manager.UpdateMaterialAsync(arg3.prenda.dataDeRopa.stringId, arg1.stringId, arg2.materialIndex, arg2.color, delegate
				{
					EnableRaycaster();
				}));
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

		private void ReDrawWaeringPanel()
		{
			IUIPanel panelDeSubModelo = null;
			string text = "puestasModel";
			if (base.UIPanel.elementoPorModelo.TryGetValue(text, out var value))
			{
				panelDeSubModelo = value as IUIPanel;
			}
			ReDrawSubModelo(m_d.puestasModel, text, ref panelDeSubModelo, base.UIPanel, base.UIPanel.GetParentPara(1));
		}

		private void ReDrawAlteratorsPanel()
		{
			IUIPanel panelDeSubModelo = null;
			string text = "alteratorsModel";
			if (base.UIPanel.elementoPorModelo.TryGetValue(text, out var value))
			{
				panelDeSubModelo = value as IUIPanel;
			}
			SaveScrollValue("holdersModel");
			ReDrawSubModelo(m_b.alteratorsModel, text, ref panelDeSubModelo, base.UIPanel, base.UIPanel.GetParentPara(1));
			LoadScrollValue("holdersModel", 1);
			LoadScrollValue("holdersModel", 2);
			LoadScrollValue("holdersModel", 3);
		}
	}
}
