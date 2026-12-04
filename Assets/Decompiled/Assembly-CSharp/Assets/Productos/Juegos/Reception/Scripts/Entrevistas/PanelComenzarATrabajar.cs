using System;
using Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos;
using Assets.Productos.Juegos.Reception.Scripts.TimepoEventosDeJuego;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.IU.Runtime.Modales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders;
using Assets.TValle.Pro.Entrevista.Runtime.Economia;
using Assets.TValle.Pro.Entrevista.Runtime.General.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.General.UI;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas;
using Assets.TValle.Pro.Entrevista.Tiempo.Runtime.Genetica;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Tiempo;
using Assets._ReusableScripts.UI;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Modales.Globales;
using PixelCrushers.DialogueSystem;
using TValleCustomClases;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas
{
	public class PanelComenzarATrabajar : PanelBaseDualModel<EntrevistaComenzarSinConvocatoria, EntrevistaComenzarConConvocatoria>
	{
		[SerializeField]
		private PanelInfoOwnAgencia m_agencyInfoPanel;

		[SerializeField]
		private PanelModelAssignmentsLoader m_PanelModelAssignments;

		[SerializeField]
		private PanelComenzarCampaing m_comenzarCampaingPanel;

		[SerializeField]
		private PanelInfoCampaing m_infoCampaingPanel;

		private CoolDown m_saveCoolDown = new CoolDown();

		public bool forceNingunaHeroina;

		[Space]
		[SerializeField]
		private bool m_resting;

		private ModificadorDeBool m_showObjectives;

		protected override object ObtenerModeloAUsar(bool esParaDibujar)
		{
			if (m_resting)
			{
				return null;
			}
			if (!Singleton<PiscinaDeCampaingActual>.IsInScene)
			{
				return null;
			}
			SMAGameplayController instance = Singleton<SMAGameplayController>.instance;
			bool flag = instance.CampaingExiste();
			bool existenModelosContratadas = MemoriaDeSMAModelosFemeninas.HiredNPCCount(GlobalSingletonV2<MemoriaJson>.instance) > 0;
			object obj = (flag ? ((IModeloConContratadas)m_b) : ((IModeloConContratadas)m_a));
			if (esParaDibujar)
			{
				if (obj is IModeloConContratadas)
				{
					((IModeloConContratadas)obj).existenModelosContratadas = existenModelosContratadas;
				}
				if (flag)
				{
					int modelsCountInCurrentCampaing = instance.GetModelsCountInCurrentCampaing();
					int interviwedModelsCountInCurrentCampaing = instance.GetInterviwedModelsCountInCurrentCampaing();
					int currentIndexDePhasesDeCampaing = instance.GetCurrentIndexDePhasesDeCampaing();
					int cantidadMaximaDeNextPhasesDeCampaing = instance.GetCantidadMaximaDeNextPhasesDeCampaing();
					bool flag2 = interviwedModelsCountInCurrentCampaing < modelsCountInCurrentCampaing;
					bool flag3 = cantidadMaximaDeNextPhasesDeCampaing - currentIndexDePhasesDeCampaing > 0;
					if (!flag2)
					{
						if (flag3)
						{
							Singleton<MainCanvas>.instance.MostrartMsg("Phase Ended", "Please go to campaign info and click go next phase.", 10f, waitInFront: true);
						}
						else
						{
							Singleton<MainCanvas>.instance.MostrartMsg("Campaign Ended", "Please end the campaign and start a new one if you want to.", 10f, waitInFront: true);
						}
					}
					if (obj is IModeloConConvocatoria)
					{
						((IModeloConConvocatoria)obj).existenModelosPorEntrevistar = flag2;
					}
				}
			}
			return obj;
		}

		public override bool CanShow()
		{
			if (!m_resting)
			{
				return base.CanShow();
			}
			return false;
		}

		protected override void OnShowed()
		{
			base.OnShowed();
			m_showObjectives.valor.valor = true;
			Singleton<InputHintsCollection>.instance.Show("Office");
		}

		protected override void OnHided()
		{
			base.OnHided();
			m_showObjectives.valor.valor = false;
			Singleton<InputHintsCollection>.instance.Hide("Office");
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_agencyInfoPanel == null)
			{
				throw new ArgumentNullException("m_agencyInfoPanel", "m_agencyInfoPanel null reference.");
			}
			if (m_PanelModelAssignments == null)
			{
				throw new ArgumentNullException("m_PanelModelAssignments", "m_PanelModelAssignments null reference.");
			}
			if (m_comenzarCampaingPanel == null)
			{
				throw new ArgumentNullException("m_comenzarCampaingPanel", "m_comenzarCampaingPanel null reference.");
			}
			if (m_infoCampaingPanel == null)
			{
				throw new ArgumentNullException("m_infoCampaingPanel", "m_infoCampaingPanel null reference.");
			}
			m_b.onCancelarConvocatoria += CancelCampaign;
			m_b.onShowCampaignInfo += ShowCampaignInfo;
			m_b.onStartWorking += StartWorking;
			EntrevistaComenzarSinConvocatoria a = m_a;
			a.isLastWorkSchedule = (Func<bool>)Delegate.Combine(a.isLastWorkSchedule, new Func<bool>(IsLastWorkSchedule));
			EntrevistaComenzarConConvocatoria b = m_b;
			b.isLastWorkSchedule = (Func<bool>)Delegate.Combine(b.isLastWorkSchedule, new Func<bool>(IsLastWorkSchedule));
			m_a.onStartRecruitment += StartReclutamiento;
			m_a.onRest += DoRest;
			m_b.onRest += DoRest;
			m_a.onSaving += DoSave;
			m_b.onSaving += DoSave;
			m_a.onCheckAgencyInfo += ShowAgencyInfo;
			m_b.onCheckAgencyInfo += ShowAgencyInfo;
			m_a.onCheckModelAssignments += ShowModelAssignments;
			m_b.onCheckModelAssignments += ShowModelAssignments;
			m_a.onDisplayHired += ShowHired;
			m_b.onDisplayHired += ShowHired;
			m_a.onShowMyInfo += ShowMyInfo;
			m_b.onShowMyInfo += ShowMyInfo;
			m_a.onImport += Import;
			m_b.onImport += Import;
			m_showObjectives = Singleton<GameplayObjectives>.instance.showPanel.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_showObjectives?.TryRemoverDeOwner();
			if (Singleton<InputHintsCollection>.IsInScene)
			{
				Singleton<InputHintsCollection>.instance.Hide("Office");
			}
		}

		private void StartWorking()
		{
			if (!DialogueManager.IsConversationActive)
			{
				CurrentWorkingModelsPortraitsDialog diag = Singleton<ModalWindow>.instance.MostrarCurrentModelsInCampaingPortraitsDialog();
				diag.GetComponentNotNull<CurrentModelsInCampaingPortraitsGetter>();
				diag.panelDePortraits.portraitsModel.staring += delegate
				{
					Singleton<ModalWindow>.instance.Clear(diag);
				};
				diag.panelDePortraits.portraitsModel.canceling += delegate
				{
					Singleton<ModalWindow>.instance.Clear(diag);
				};
				diag.panelDePortraits.portraitsModel.onPortraitClicked += delegate(string npcID)
				{
					Singleton<ModalWindow>.instance.Clear(diag);
					PlayerPrefs.SetInt("SelectedModelToInterviewMode", 0);
					PlayerPrefs.SetString("SelectedModelToInterview", npcID);
					Type loaderType = GetLoaderDeNivelDeOficina.Interviewing(MemoriaDeSMAGamePlay.GetCurrentOfficeLvl());
					Singleton<ActividadesManager>.instance.StartActividad("Entrevista&Calificacion", loaderType);
				};
			}
		}

		private void Import()
		{
			if (DialogueManager.IsConversationActive)
			{
				return;
			}
			CurrentWorkingModelsPortraitsDialog diag = Singleton<ModalWindow>.instance.MostrarCurrentModelsInCampaingPortraitsDialog();
			diag.GetComponentNotNull<CurrentModelsOnDiskNotInMemoryPortraitsGetter>();
			diag.panelDePortraits.portraitsModel.staring += delegate
			{
				Singleton<ModalWindow>.instance.Clear(diag);
			};
			diag.panelDePortraits.portraitsModel.canceling += delegate
			{
				Singleton<ModalWindow>.instance.Clear(diag);
			};
			diag.panelDePortraits.portraitsModel.onPortraitClicked += delegate(string npcNombre)
			{
				CharacterWallet characterWallet = CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character?.GetComponentEnRoot<CharacterWallet>();
				if ((characterWallet?.Current("fiat")).GetValueOrDefault() < 200f)
				{
					Singleton<MainCanvas>.instance.MostrartMsg("", "Insufficient Funds", 1f, waitInFront: false);
				}
				else
				{
					characterWallet?.Change("fiat", -200f, "Hospitality Costs");
					Hide();
					Singleton<ModalWindow>.instance.Clear(diag);
					PlayerPrefs.SetInt("SelectedModelToInterviewMode", 1);
					PlayerPrefs.SetString("SelectedModelToInterview", npcNombre);
					Type loaderType = GetLoaderDeNivelDeOficina.Interviewing(MemoriaDeSMAGamePlay.GetCurrentOfficeLvl());
					Singleton<ActividadesManager>.instance.StartActividad("Entrevista&Calificacion", loaderType);
				}
			};
		}

		private void StartReclutamiento()
		{
			if (!DialogueManager.IsConversationActive && m_comenzarCampaingPanel != null && !m_comenzarCampaingPanel.isShowing)
			{
				Clear();
				m_comenzarCampaingPanel.CrearYDibujar();
			}
		}

		private void ShowCampaignInfo()
		{
			if (!DialogueManager.IsConversationActive && m_infoCampaingPanel != null && !m_infoCampaingPanel.isShowing)
			{
				Clear();
				m_infoCampaingPanel.CrearYDibujar();
			}
		}

		private void CancelCampaign()
		{
			Clear();
			Singleton<SMAGameplayController>.instance.EndCampaing();
		}

		private void ShowMyInfo()
		{
			if (!DialogueManager.IsConversationActive)
			{
				MaleChar maleChar = CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character as MaleChar;
				if (maleChar != null && !Singleton<PanelCharacterCompleteInfoGetter>.instance.isShowing)
				{
					Hide();
					Singleton<PanelCharacterCompleteInfoGetter>.instance.CrearYDibujar(maleChar);
				}
			}
		}

		private bool IsLastWorkSchedule()
		{
			if (!Singleton<HorariosNormalesDeEntrevistas>.IsInScene)
			{
				throw new InvalidOperationException("Se necesita singleton " + typeof(HorariosNormalesDeEntrevistas).Name);
			}
			EventoDiarioHorario eventoDiarioHorario = Singleton<HorariosNormalesDeEntrevistas>.instance.ObtenerCurrentEntrevistaEvento();
			if (eventoDiarioHorario == null)
			{
				throw new InvalidOperationException("Solo se puede usar el panel del pc en un evento de entrevista");
			}
			TimeOfDay timeOfDay = eventoDiarioHorario.StartDateTime.GetTimeOfDay();
			return timeOfDay switch
			{
				TimeOfDay.morning => false, 
				TimeOfDay.afternoon => true, 
				_ => throw new ArgumentOutOfRangeException(timeOfDay.ToString()), 
			};
		}

		private void DoSave()
		{
			if (!m_saveCoolDown.isOn)
			{
				GlobalSingletonV2<MemoriaJson>.instance.SaveToDiskDefaultFile();
				m_saveCoolDown.ApplyNext(1f);
				TemporalInfoDialog temporalInfoDialog = Singleton<ModalWindow>.instance.MostrarTemporalInfoDialog();
				temporalInfoDialog.duration = 0.5f;
				temporalInfoDialog.info.text = "Saved...";
			}
		}

		private void DoRest()
		{
			ActualizarValoresDeModelo();
			m_resting = true;
			Hide();
			Type loaderType = GetLoaderDeNivelDeOficina.Empty(MemoriaDeSMAGamePlay.GetCurrentOfficeLvl());
			Singleton<ActividadesManager>.instance.StartActividad("ComenzarATrabajar", loaderType);
		}

		private void ShowAgencyInfo()
		{
			if (!DialogueManager.IsConversationActive && m_agencyInfoPanel != null && !m_agencyInfoPanel.isShowing)
			{
				Hide();
				m_agencyInfoPanel.CrearYDibujar();
			}
		}

		private void ShowModelAssignments()
		{
			if (!DialogueManager.IsConversationActive && m_PanelModelAssignments != null && !m_PanelModelAssignments.isShowing)
			{
				Hide();
				m_PanelModelAssignments.CrearYDibujar();
			}
		}

		private void ShowHired()
		{
			if (!DialogueManager.IsConversationActive)
			{
				CurrentWorkingModelsPortraitsDialog diag = Singleton<ModalWindow>.instance.MostrarCurrentWorkingModelsPortraitsDialog();
				diag.GetComponentNotNull<CurrentWorkingModelsPortraitsGetter>();
				diag.panelDePortraits.portraitsModel.staring += delegate
				{
					Singleton<ModalWindow>.instance.Clear(diag);
				};
				diag.panelDePortraits.portraitsModel.canceling += delegate
				{
					Singleton<ModalWindow>.instance.Clear(diag);
				};
				diag.panelDePortraits.portraitsModel.onPortraitClicked += delegate(string npcID)
				{
					Hide();
					Singleton<ModalWindow>.instance.Clear(diag);
					PlayerPrefs.SetString("SelectedModelToMeet", npcID);
					Type loaderType = GetLoaderDeNivelDeOficina.Meeting(MemoriaDeSMAGamePlay.GetCurrentOfficeLvl());
					Singleton<ActividadesManager>.instance.StartActividad("MeetingInOffice", loaderType);
				};
			}
		}
	}
}
