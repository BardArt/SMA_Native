using System;
using System.Collections;
using Assets.Base.Plugins.Runtime.UI;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime;
using Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Paneles;
using Assets.TValle.IU.Runtime.Drawing.Paneles;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets.TValle.Tools.Runtime.SMA.Jobs;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Reflecciones;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos
{
	public class JobsUIManager : Singleton<JobsUIManager>, ISMAJobsUIManager
	{
		[SerializeField]
		private SingleModelPanel m_floatingPanel;

		[SerializeField]
		private SingleModelPanel m_mainCanvasPanel;

		[SerializeReference]
		private ModificadorDeBool m_showObjectives;

		public bool floatingMainMenuIsShowing => m_floatingPanel.isShowing;

		public event Action<ISMAJobsUIManager> showMenuKeyReleased;

		protected override void DoAwake()
		{
			base.DoAwake();
			if (m_floatingPanel == null)
			{
				throw new ArgumentNullException("m_floatingPanel", "m_floatingPanel null reference.");
			}
			if (m_mainCanvasPanel == null)
			{
				throw new ArgumentNullException("m_mainCanvasPanel", "m_mainCanvasPanel null reference.");
			}
		}

		private void Update()
		{
			if (Singleton<PlayerInputProxy>.instance.virtualesUI.tab && !DialogueManager.IsConversationActive)
			{
				this.showMenuKeyReleased?.Invoke(this);
			}
			if (m_showObjectives == null && Singleton<GameplayObjectives>.IsInScene)
			{
				m_showObjectives = Singleton<GameplayObjectives>.instance.showPanel.ObtenerModificadorNotNull(this);
			}
		}

		public void DrawFloatingMainMenuPanel(object model, out object previousModel, Action onHidden = null)
		{
			if (Singleton<PanelCharacterCompleteInfoGetter>.instance.isShowing || Singleton<CurriculumVitaePanelGetter>.instance.curriculumVitaePanel.isShowing || Singleton<MaleInfoPanelGetter>.instance.panel.isShowing)
			{
				previousModel = null;
				return;
			}
			if (m_floatingPanel.isBinded)
			{
				if (m_floatingPanel.CurrentModelObjectAndState(out var _) == model)
				{
					previousModel = null;
					return;
				}
				m_floatingPanel.Clear();
			}
			bool changed2;
			object obj = m_floatingPanel.CurrentModelObjectAndState(out changed2);
			if (obj != model)
			{
				previousModel = obj;
			}
			else
			{
				previousModel = null;
			}
			m_floatingPanel.SetModel(model);
			DibujadorDynamico.ExtraData extraData = new DibujadorDynamico.ExtraData();
			PanelAttribute panelAttribute = new PanelAttribute();
			panelAttribute.height = 650;
			extraData.overrides.AddTo(model, null, panelAttribute);
			extraData.overrides.AddTo(model, null, new UnTittleAttribute());
			extraData.overrides.AddTo(model, null, new CerrableAttribute
			{
				accion = CerrableAttribute.Accion.destruir
			});
			if (onHidden != null)
			{
				m_floatingPanel.onPanelHidden -= onHidden;
				m_floatingPanel.onPanelHidden += onHidden;
			}
			m_floatingPanel.CrearYDibujar(extraData);
		}

		public void DrawMainMenuPanelOnMainCanvas(object model, out object previousModel)
		{
			throw new NotImplementedException();
		}

		public void ShowMainNonPlayerCharacterInfo()
		{
			if (!DialogueManager.IsConversationActive)
			{
				FemaleChar component = AsyncSingleton<JobsManager>.instance.current.mainNonPlayerCharacter.GetComponent<FemaleChar>();
				if (component != null && !Singleton<PanelCharacterCompleteInfoGetter>.instance.isShowing)
				{
					Singleton<PanelCharacterCompleteInfoGetter>.instance.CrearYDibujar(component);
				}
			}
		}

		public void ShowMainPlayerCharacterInfo()
		{
			if (!DialogueManager.IsConversationActive)
			{
				MaleChar component = AsyncSingleton<JobsManager>.instance.current.mainPlayerCharacter.GetComponent<MaleChar>();
				if (component != null && !Singleton<PanelCharacterCompleteInfoGetter>.instance.isShowing)
				{
					Singleton<PanelCharacterCompleteInfoGetter>.instance.CrearYDibujar(component);
				}
			}
		}

		public void ShowCurrentJobSessionObjetives(bool show, bool force)
		{
			if (m_showObjectives != null)
			{
				m_showObjectives.valor.valor = show;
			}
			if (show)
			{
				Singleton<InputHintsCollection>.instance.Show("Office");
			}
			else
			{
				Singleton<InputHintsCollection>.instance.Hide("Office");
			}
			if (force && !show && Singleton<GameplayObjectives>.IsInScene)
			{
				Singleton<GameplayObjectives>.instance.ForceHide();
				Singleton<InputHintsCollection>.instance.Hide("Office");
			}
		}

		public void CloseFloatingPanel()
		{
			m_floatingPanel.Clear();
		}

		public void CloseMainCanvasPanel()
		{
			m_mainCanvasPanel.Clear();
		}

		public IEnumerator ShowDefaultEndSessionPanel(bool aborted, float income, float activityExpGain, float activityExpTotal, float modelingExpGain, float modelingExpTotal, float managerExpGain, float managerExpTotal, float modelFatigueGain, float modelFatigueTotal, SceneCharacterFromToBuffAndDebuff BuffAndDebuffOnFrom, SceneCharacterFromToBuffAndDebuff BuffAndDebuffOnTo)
		{
			Singleton<InputHintsCollection>.instance.Hide("Office");
			yield return Singleton<ActividadesManager>.instance.ShowDefaultEndSessionPanel(aborted, isActivity: true, income, activityExpGain, activityExpTotal, modelingExpGain, modelingExpTotal, managerExpGain, managerExpTotal, modelFatigueGain, modelFatigueTotal, BuffAndDebuffOnFrom, BuffAndDebuffOnTo);
		}
	}
}
