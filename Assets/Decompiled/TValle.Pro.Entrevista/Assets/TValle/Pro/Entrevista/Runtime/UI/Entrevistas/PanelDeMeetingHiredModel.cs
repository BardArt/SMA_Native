using System;
using Assets.Productos.Juegos.Reception.Scripts.TimepoEventosDeJuego;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Abstracts;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Tiempo;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas
{
	public class PanelDeMeetingHiredModel : PanelBaseDualModel<MeetingHiredModelModelo, MeetingHiredModelModeloGoneModelo>
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationDespedir;

		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationDespachar;

		[SerializeField]
		private PanelModelAssignmentsLoader m_PanelModelAssignmentsLoader;

		[Space]
		[SerializeField]
		private bool m_resting;

		private ModificadorDeBool m_showObjectives;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (string.IsNullOrWhiteSpace(m_conversationDespedir))
			{
				throw new ArgumentNullException("m_conversationDespedir", "m_conversationDespedir null reference.");
			}
			if (string.IsNullOrWhiteSpace(m_conversationDespachar))
			{
				throw new ArgumentNullException("m_conversationDespachar", "m_conversationDespachar null reference.");
			}
			if (m_PanelModelAssignmentsLoader == null)
			{
				throw new ArgumentNullException("m_PanelModelAssignmentsLoader", "m_PanelModelAssignmentsLoader null reference.");
			}
			m_a.onTalentDeployment += M_model_onTalentDeployment;
			m_a.onDispatchHerClicked += M_model_onDispatchHerClicked;
			m_a.onStartFiring += M_model_onStartFiring;
			m_a.onShowModelInfo += MainModel_onShowModelInfo;
			m_a.onShowPlayerInfo += MainModel_onShowPlayerInfo;
			m_b.onRest += DoRest;
			MeetingHiredModelModeloGoneModelo b = m_b;
			b.isLastWorkSchedule = (Func<bool>)Delegate.Combine(b.isLastWorkSchedule, new Func<bool>(IsLastWorkSchedule));
			m_b.onShowPlayerInfo += MainModel_onShowPlayerInfo;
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

		protected override object ObtenerModeloAUsar(bool esParaDibujar)
		{
			if (m_resting)
			{
				return null;
			}
			EntrevistaConFemaleCharacter entrevistaConFemaleCharacter = (EntrevistaConFemaleCharacter)Actividad.running;
			switch (entrevistaConFemaleCharacter.femalePresencia)
			{
			case EntrevistaConFemaleCharacter.FemalePresencia.presente:
				return m_a;
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorUserInteresado:
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorUserNoInteresado:
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorSiMismaDolor:
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorSiMismaRabia:
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorSiMismaDecepcion:
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorSiMismaArousal:
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaAOtraAgencia:
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorSiMismaMiedo:
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorUser:
				return m_b;
			default:
				throw new ArgumentOutOfRangeException(entrevistaConFemaleCharacter.femalePresencia.ToString());
			}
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

		private void DoRest()
		{
			ActualizarValoresDeModelo();
			m_resting = true;
			Hide();
			Type loaderType = GetLoaderDeNivelDeOficina.Empty(MemoriaDeSMAGamePlay.GetCurrentOfficeLvl());
			Singleton<ActividadesManager>.instance.StartActividad("ComenzarATrabajar", loaderType);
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

		private void M_model_onStartFiring(MeetingHiredModelModelo obj)
		{
			if (DialogueManager.IsConversationActive || string.IsNullOrWhiteSpace(m_conversationDespedir))
			{
				return;
			}
			ActividadConMaleAndFemaleCharacter mana = (ActividadConMaleAndFemaleCharacter)Actividad.running;
			if (mana != null && mana.currentFemaleCharacterConversador.puedeConversar)
			{
				MemoriaDeSMAModelosFemeninas.GetModeSalaryAndCommission(GlobalSingletonV2<MemoriaJson>.instance, mana.currentFemaleCharacter.ID_UnicoString, out var salary, out var _);
				DateTime now = Singleton<TiempoDeJuego>.instance.now;
				DateTime dateTime = now.Next(DayOfWeek.Friday);
				DateTime dateTime2 = now.Last(DayOfWeek.Monday);
				int num = (int)Math.Ceiling((now - dateTime2).TotalDays);
				int num2 = (int)Math.Ceiling((dateTime - now).TotalDays);
				float num3 = salary / 5f;
				float num4 = (float)num * num3;
				float num5 = (float)num * 0.5f * (float)num2;
				ConfirmacionMiembros dialog = Singleton<ModalWindow>.instance.MostrarBigConfirmacion();
				dialog.SetPreguntaText("Model: " + mana.currentFemaleCharacter.nombreCompleto + "\r\nDays Worked: " + num + " days\r\nDaily Salary: $" + num3 + "\r\nTotal Salary Earned: $" + num4 + "\r\nContract Length: " + 6 + " days\r\nRemaining Days: " + num2 + " days\r\n\r\nEarly Termination Penalty: $" + num5 + "\r\n(This amount will be deducted immediately.)\r\n\r\n⚠\ufe0f Are you sure you want to terminate this model’s contract?\r\nThis action is permanent and will remove her from your staff list.");
				dialog.noMostrarOtraVezToggle.interactable = false;
				dialog.cancelar.onClick.AddListener(delegate
				{
					Singleton<ModalWindow>.instance.Clear(dialog);
				});
				dialog.aceptar.onClick.AddListener(delegate
				{
					Singleton<ModalWindow>.instance.Clear(dialog);
					mana.currentFemaleCharacter.TrySerConversarzado(MainChar.current, m_conversationDespedir);
					Hide();
					Singleton<CurrentMainChar>.instance.camara.Ver(mana.currentFemaleCharacter.bones.head.posicionFinal);
					MainChar.current.GetComponentInChildren<CharacterRotationMode>()?.ForzarBodyRotationPor(2f);
				});
			}
		}

		private void M_model_onDispatchHerClicked(MeetingHiredModelModelo obj)
		{
			if (!DialogueManager.IsConversationActive && !string.IsNullOrWhiteSpace(m_conversationDespachar))
			{
				ActividadConMaleAndFemaleCharacter actividadConMaleAndFemaleCharacter = (ActividadConMaleAndFemaleCharacter)Actividad.running;
				if (actividadConMaleAndFemaleCharacter != null && actividadConMaleAndFemaleCharacter.currentFemaleCharacterConversador.puedeConversar)
				{
					actividadConMaleAndFemaleCharacter.currentFemaleCharacter.TrySerConversarzado(MainChar.current, m_conversationDespachar);
					Hide();
					Singleton<CurrentMainChar>.instance.camara.Ver(actividadConMaleAndFemaleCharacter.currentFemaleCharacter.bones.head.posicionFinal);
					MainChar.current.GetComponentInChildren<CharacterRotationMode>()?.ForzarBodyRotationPor(2f);
				}
			}
		}

		private void M_model_onTalentDeployment()
		{
			if (!DialogueManager.IsConversationActive && m_PanelModelAssignmentsLoader != null && !m_PanelModelAssignmentsLoader.isShowing)
			{
				Hide();
				m_PanelModelAssignmentsLoader.CrearYDibujar();
			}
		}

		private void MainModel_onShowModelInfo()
		{
			if (!DialogueManager.IsConversationActive)
			{
				EntrevistaConFemaleCharacter entrevistaConFemaleCharacter = (EntrevistaConFemaleCharacter)Actividad.running;
				if (entrevistaConFemaleCharacter?.currentFemaleCharacter != null && !Singleton<PanelCharacterCompleteInfoGetter>.instance.isShowing)
				{
					Hide();
					Singleton<PanelCharacterCompleteInfoGetter>.instance.CrearYDibujar(entrevistaConFemaleCharacter.currentFemaleCharacter);
				}
			}
		}

		private void MainModel_onShowPlayerInfo()
		{
			if (!DialogueManager.IsConversationActive)
			{
				EntrevistaConFemaleCharacter entrevistaConFemaleCharacter = (EntrevistaConFemaleCharacter)Actividad.running;
				if (entrevistaConFemaleCharacter?.currentMaleCharacter != null && !Singleton<PanelCharacterCompleteInfoGetter>.instance.isShowing)
				{
					Hide();
					Singleton<PanelCharacterCompleteInfoGetter>.instance.CrearYDibujar(entrevistaConFemaleCharacter.currentMaleCharacter);
				}
			}
		}
	}
}
