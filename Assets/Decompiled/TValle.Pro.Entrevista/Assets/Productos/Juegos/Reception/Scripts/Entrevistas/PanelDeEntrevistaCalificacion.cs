using System;
using System.Collections;
using Assets.Base.Genetica.Runtime.NPCs;
using Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles;
using Assets.Productos.Juegos.Reception.Scripts.Dependientes.Controlladores;
using Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos;
using Assets.Productos.Juegos.Reception.Scripts.TimepoEventosDeJuego;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime;
using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Paneles;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.UI;
using Assets.TValle.Pro.Entrevista.Runtime.General.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas;
using Assets.TValle.UI;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Abstracts;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Reflecciones;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas
{
	[RequireComponent(typeof(GenericFlotanteUserPanel))]
	public class PanelDeEntrevistaCalificacion : AplicableBehaviour, IPanelOfModel
	{
		[SerializeField]
		private PanelInfoOwnAgencia m_agencyInfoPanel;

		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationDespachar;

		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationContratar;

		[SerializeField]
		private OtrasAgenciasPanelDataLoader m_otrasAgenciasPanel;

		public bool resting;

		public bool calificando;

		public bool haSidoCalificado;

		public bool haSidoCalificadoPorPlayer;

		public bool tryContactada;

		public bool tryDespachada;

		public bool tryHired;

		public EstrevistaMainModelo mainModel = new EstrevistaMainModelo();

		public EstrevistaMainGoneModelo mainGoneModel = new EstrevistaMainGoneModelo();

		public EstrevistaMainGoneLateModelo mainGoneLateModel = new EstrevistaMainGoneLateModelo();

		public EstrevistaRatingModelo ratingModel = new EstrevistaRatingModelo();

		[NonSerialized]
		private object m_lastModel;

		[NonSerialized]
		private object m_lastDrawnModel;

		private AlwaysOnScreenGeneric m_AlwaysOnScreenGeneric;

		private Vector3 m_canvasDefaultPosition;

		public AlwaysOnScreenBase.Config calificandoConfig = new AlwaysOnScreenBase.Config();

		public AlwaysOnScreenBase.Config noCalificandoConfig = new AlwaysOnScreenBase.Config();

		private GenericFlotanteUserPanel m_userPanel;

		private ModificadorDeBool m_showObjectives;

		public bool isShowing => m_userPanel.isShowing;

		public bool isBinded => m_userPanel.isBinded;

		GenericUserPanelBase IPanelOfModel.genericUserPanel
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		private object CalcularModelObject()
		{
			if (resting)
			{
				return null;
			}
			if (calificando)
			{
				return ratingModel;
			}
			EntrevistaFemaleCharacterFromPoolOrMemOrDisk entrevistaFemaleCharacterFromPoolOrMemOrDisk = (EntrevistaFemaleCharacterFromPoolOrMemOrDisk)Actividad.running;
			EntrevistaConFemaleCharacter entrevistaConFemaleCharacter = (EntrevistaConFemaleCharacter)Actividad.running;
			switch (entrevistaConFemaleCharacter.femalePresencia)
			{
			case EntrevistaConFemaleCharacter.FemalePresencia.presente:
				mainModel.femaleCharacterCanBeRated = entrevistaFemaleCharacterFromPoolOrMemOrDisk.femaleCharacterCanBeRated;
				return mainModel;
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorUserInteresado:
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorUserNoInteresado:
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorSiMismaDolor:
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorSiMismaRabia:
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorSiMismaDecepcion:
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorSiMismaArousal:
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaAOtraAgencia:
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorSiMismaMiedo:
			case EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorUser:
				if (Singleton<HorariosNormalesDeEntrevistas>.instance.EsUltimaEntrevistaDelDia())
				{
					mainGoneLateModel.femaleCharacterCanBeRated = entrevistaFemaleCharacterFromPoolOrMemOrDisk.femaleCharacterCanBeRated;
					return mainGoneLateModel;
				}
				mainGoneModel.femaleCharacterCanBeRated = entrevistaFemaleCharacterFromPoolOrMemOrDisk.femaleCharacterCanBeRated;
				return mainGoneModel;
			default:
				throw new ArgumentOutOfRangeException(entrevistaConFemaleCharacter.femalePresencia.ToString());
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_agencyInfoPanel == null)
			{
				throw new ArgumentNullException("m_agencyInfoPanel", "m_agencyInfoPanel null reference.");
			}
			m_userPanel = GetComponent<GenericFlotanteUserPanel>();
			m_userPanel.disableCanvasOnHide = true;
			m_userPanel.enableCanvasOnShow = true;
			m_userPanel.hided += M_userPanel_hided;
			m_userPanel.showed += M_userPanel_showed;
			mainModel.onStartRating += MainModel_onStartRating;
			mainGoneModel.onStartRating += MainGoneModel_onStartRating;
			mainGoneLateModel.onStartRating += MainGoneLateModel_onStartRating;
			mainModel.onStartContacting += MainModel_onStartContacting;
			mainModel.onShowModelInfo += MainModel_onShowModelInfo;
			mainModel.onStartHiring += MainModel_onStartHiring;
			mainModel.onShowMyInfo += ShowMyInfo;
			mainModel.onDispatchHerClicked += MainModel_onDispatchHerClicked;
			ratingModel.onDoneClicked += OnCalificada;
			ratingModel.onConfirmarDone += OnConfirmarDone;
			ratingModel.onRedoAutoRating += OnRedoAutoRating;
			ratingModel.aparienciaFisica.onOverallChanging += AparienciaFisica_onOverallChanging;
			ratingModel.aparienciaFisica.onOverallChanged += AparienciaFisica_onOverallChanged;
			mainGoneModel.onShowMyInfo += ShowMyInfo;
			mainGoneLateModel.onShowMyInfo += ShowMyInfo;
			mainGoneModel.onResting += MainGoneModel_onResting;
			mainGoneLateModel.onGoingHome += MainGoneLateModel_onGoingHome;
			mainModel.confirmarDispatchHerDelegate = ConfirmarSinRaing;
			mainGoneModel.confirmarOnRestDelegate = ConfirmarSinRaing;
			mainGoneLateModel.confirmarGoHomeDelegate = ConfirmarSinRaing;
			m_AlwaysOnScreenGeneric = GetComponentInChildren<AlwaysOnScreenGeneric>(includeInactive: true);
			if (m_AlwaysOnScreenGeneric == null)
			{
				throw new ArgumentNullException("m_AlwaysOnScreenGeneric", "m_AlwaysOnScreenGeneric null reference.");
			}
			m_canvasDefaultPosition = m_AlwaysOnScreenGeneric.transform.position;
			mainModel.onCheckAgencyInfo += M_onCheckAgencyInfo;
			m_showObjectives = Singleton<GameplayObjectives>.instance.showPanel.ObtenerModificadorNotNull(this);
			SetYieldStart();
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

		private void M_onCheckAgencyInfo()
		{
			if (!DialogueManager.IsConversationActive && m_agencyInfoPanel != null && !m_agencyInfoPanel.isShowing)
			{
				Hide();
				m_agencyInfoPanel.CrearYDibujar();
			}
		}

		[Obsolete("ya no se necesita saber ningun grupo", true)]
		private string GetInfoTitleDelegate()
		{
			return "Group " + HorariosNormalesDeEntrevistasIDs.GetGrupoLetterFromEntrevistaID(((EntrevistaFemaleCharacterFromPoolOrMemOrDisk)Actividad.running).currentEvento.id);
		}

		[Obsolete("ya no se necesita saber ningun grupo", true)]
		private string GetInfoNombreDelegate()
		{
			EntrevistaConFemaleCharacter entrevistaConFemaleCharacter = (EntrevistaConFemaleCharacter)Actividad.running;
			return "Model Name: <B>" + entrevistaConFemaleCharacter.currentFemaleCharacter.nombreCompleto + "</B>";
		}

		[Obsolete("ya no se necesita saber ningun grupo", true)]
		private string GetInfoLevelDelegate()
		{
			EntrevistaFemaleCharacterFromPoolOrMemOrDisk entrevistaFemaleCharacterFromPoolOrMemOrDisk = (EntrevistaFemaleCharacterFromPoolOrMemOrDisk)Actividad.running;
			return "Model Level: <B>" + (entrevistaFemaleCharacterFromPoolOrMemOrDisk.currentFemaleCharacterLvl + 1) + "</B>";
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (Actividad.running == null)
			{
				yield return null;
			}
			((EntrevistaConFemaleCharacter)Actividad.running).femalePresenciaChanged += Inst_femalePresenciaChanged;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				((EntrevistaConFemaleCharacter)Actividad.running).femalePresenciaChanged += Inst_femalePresenciaChanged;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			EntrevistaConFemaleCharacter entrevistaConFemaleCharacter = Actividad.running as EntrevistaConFemaleCharacter;
			if (entrevistaConFemaleCharacter != null)
			{
				entrevistaConFemaleCharacter.femalePresenciaChanged -= Inst_femalePresenciaChanged;
			}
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

		private bool ConfirmarSinRaing()
		{
			if (!((EntrevistaFemaleCharacterFromPoolOrMemOrDisk)Actividad.running).femaleCharacterCanBeRated)
			{
				return false;
			}
			if (!haSidoCalificado)
			{
				TryAutoRatingAModelo();
			}
			return !haSidoCalificado;
		}

		private void AparienciaFisica_onOverallChanging(EstrevistaCalificacionAparienciaFisicaModelo obj)
		{
			ActualizarValoresDeModelo();
		}

		private void AparienciaFisica_onOverallChanged(EstrevistaCalificacionAparienciaFisicaModelo obj)
		{
			ActualizarValoresDePanel();
		}

		private void MainModel_onStartRating(EstrevistaMainModelo obj)
		{
			StartRating();
		}

		private void MainGoneModel_onStartRating(EstrevistaMainGoneModelo obj)
		{
			StartRating();
		}

		private void MainGoneLateModel_onStartRating(EstrevistaMainGoneLateModelo obj)
		{
			StartRating();
		}

		private void MainModel_onStartContacting(EstrevistaMainModelo obj)
		{
			if (!DialogueManager.IsConversationActive && ((EntrevistaConFemaleCharacter)Actividad.running)?.currentFemaleCharacter != null && m_otrasAgenciasPanel != null && !m_otrasAgenciasPanel.panel.isShowing)
			{
				Hide();
				tryContactada = true;
				m_otrasAgenciasPanel.panel.CrearYDibujar();
			}
		}

		private void MainModel_onShowModelInfo(EstrevistaMainModelo obj)
		{
			if (!DialogueManager.IsConversationActive)
			{
				EntrevistaConFemaleCharacter entrevistaConFemaleCharacter = (EntrevistaConFemaleCharacter)Actividad.running;
				if (entrevistaConFemaleCharacter?.currentFemaleCharacter != null && !Singleton<CurriculumVitaePanelGetter>.instance.curriculumVitaePanel.isShowing)
				{
					Hide();
					Singleton<CurriculumVitaePanelGetter>.instance.curriculumVitaePanel.SetTarget(entrevistaConFemaleCharacter?.currentFemaleCharacter);
					Singleton<CurriculumVitaePanelGetter>.instance.curriculumVitaePanel.CrearYDibujar();
				}
			}
		}

		private Texture2D GetPortrait()
		{
			return ((EntrevistaParaCalificarFemaleCharacterFromPool)Actividad.running).currentFemaleCharacter.GetComponentInChildren<SelfPortraitCamera>()?.TakeFemalePortrait();
		}

		private void MainModel_onStartHiring(EstrevistaMainModelo obj)
		{
			if (DialogueManager.IsConversationActive)
			{
				return;
			}
			EntrevistaConFemaleCharacter entrevistaConFemaleCharacter = (EntrevistaConFemaleCharacter)Actividad.running;
			if (!(entrevistaConFemaleCharacter?.currentFemaleCharacter != null))
			{
				return;
			}
			Hide();
			SMAGameplayController instance = Singleton<SMAGameplayController>.instance;
			FemaleChar currentFemaleCharacter = entrevistaConFemaleCharacter.currentFemaleCharacter;
			string npcID = currentFemaleCharacter.ID_Unico.ToString();
			if (instance.IsHired(npcID))
			{
				ConfirmacionMiembros dialog = Singleton<ModalWindow>.instance.MostrarConfirmacion();
				dialog.SetPreguntaText(currentFemaleCharacter.nombreCompleto + " is already hired.");
				dialog.noMostrarOtraVezToggle.interactable = false;
				dialog.cancelar.gameObject.SetActive(value: false);
				dialog.aceptar.onClick.AddListener(delegate
				{
					Singleton<ModalWindow>.instance.Clear(dialog);
				});
			}
			else if (!instance.CanBeHired(npcID, checkIfIsAlreadyHired: false))
			{
				ConfirmacionMiembros dialog2 = Singleton<ModalWindow>.instance.MostrarConfirmacion();
				dialog2.SetPreguntaText("You can't hire any more models right now.");
				dialog2.noMostrarOtraVezToggle.interactable = false;
				dialog2.cancelar.gameObject.SetActive(value: false);
				dialog2.aceptar.onClick.AddListener(delegate
				{
					Singleton<ModalWindow>.instance.Clear(dialog2);
				});
			}
			else if (!instance.HayVacantesDisponibles())
			{
				ConfirmacionMiembros dialog3 = Singleton<ModalWindow>.instance.MostrarConfirmacion();
				dialog3.SetPreguntaText("Improve your office if you want to employ additional models; all you can do currently is refer them to other agencies and get a commission if they are approved.");
				dialog3.noMostrarOtraVezToggle.interactable = false;
				dialog3.cancelar.gameObject.SetActive(value: false);
				dialog3.aceptar.onClick.AddListener(delegate
				{
					Singleton<ModalWindow>.instance.Clear(dialog3);
				});
			}
			else if (entrevistaConFemaleCharacter != null && entrevistaConFemaleCharacter.currentFemaleCharacterConversador.puedeConversar)
			{
				entrevistaConFemaleCharacter.currentFemaleCharacter.TrySerConversarzado(MainChar.current, m_conversationContratar);
				tryHired = true;
				Hide();
				Singleton<CurrentMainChar>.instance.camara.Ver(entrevistaConFemaleCharacter.currentFemaleCharacter.bones.head.posicionFinal);
				MainChar.current.GetComponentInChildren<CharacterRotationMode>()?.ForzarBodyRotationPor(2f);
			}
		}

		private void StartRating()
		{
			m_AlwaysOnScreenGeneric.enabled = true;
			m_AlwaysOnScreenGeneric.config = calificandoConfig;
			if (!haSidoCalificado)
			{
				TryAutoRatingAModelo();
			}
			ActualizarValoresDeModelo();
			calificando = true;
			CrearYDibujar();
		}

		private bool TryAutoRatingAModelo()
		{
			EntrevistaFemaleCharacterFromPoolOrMemOrDisk entrevistaFemaleCharacterFromPoolOrMemOrDisk = (EntrevistaFemaleCharacterFromPoolOrMemOrDisk)Actividad.running;
			if (Singleton<SimplifiedAutoRatings>.instance.AutoRatingSeAplica() && entrevistaFemaleCharacterFromPoolOrMemOrDisk.femaleCharacterCanBeRated)
			{
				ISujetoIdentificableNpc sujetoIdentificableNpc = entrevistaFemaleCharacterFromPoolOrMemOrDisk.currentPiscinaManager.Obtener(entrevistaFemaleCharacterFromPoolOrMemOrDisk.currentFemaleCharacter.ID_Unico);
				ratingModel.aparienciaFisica.SetScore(sujetoIdentificableNpc.aparienciaFisica.conjuntoPorNombre);
				ratingModel.personalidad.SetScore(sujetoIdentificableNpc.personalidad.conjuntoPorNombre);
				haSidoCalificado = true;
				ActualizarValoresDePanel();
				return true;
			}
			return false;
		}

		private void MainModel_onDispatchHerClicked(EstrevistaMainModelo obj)
		{
			if (!DialogueManager.IsConversationActive && !string.IsNullOrWhiteSpace(m_conversationDespachar))
			{
				EntrevistaFemaleCharacterFromPoolOrMemOrDisk entrevistaFemaleCharacterFromPoolOrMemOrDisk = (EntrevistaFemaleCharacterFromPoolOrMemOrDisk)Actividad.running;
				if (entrevistaFemaleCharacterFromPoolOrMemOrDisk != null && entrevistaFemaleCharacterFromPoolOrMemOrDisk.currentFemaleCharacterConversador.puedeConversar)
				{
					entrevistaFemaleCharacterFromPoolOrMemOrDisk.currentFemaleCharacter.TrySerConversarzado(MainChar.current, m_conversationDespachar);
					tryDespachada = true;
					Hide();
					Singleton<CurrentMainChar>.instance.camara.Ver(entrevistaFemaleCharacterFromPoolOrMemOrDisk.currentFemaleCharacter.bones.head.posicionFinal);
					MainChar.current.GetComponentInChildren<CharacterRotationMode>()?.ForzarBodyRotationPor(2f);
				}
			}
		}

		private void Inst_femalePresenciaChanged(EntrevistaConFemaleCharacter.FemalePresencia last, EntrevistaConFemaleCharacter.FemalePresencia current, EntrevistaConFemaleCharacter sender)
		{
			ActualizarValoresDeModelo();
			if (isShowing)
			{
				CrearYDibujar();
			}
			else if (isBinded)
			{
				Clear();
			}
		}

		private void OnRedoAutoRating(EstrevistaRatingModelo obj)
		{
			((EntrevistaFemaleCharacterFromPoolOrMemOrDisk)Actividad.running).currentFemaleCharacter.GetComponentEnRoot<ICharacterAutoRateable>()?.DoAutoRating();
			TryAutoRatingAModelo();
		}

		private void OnConfirmarDone(EstrevistaRatingModelo obj)
		{
			ActualizarValoresDeModelo();
		}

		private void OnCalificada(EstrevistaRatingModelo obj)
		{
			EntrevistaParaCalificarFemaleCharacterFromPool entrevistaParaCalificarFemaleCharacterFromPool = (EntrevistaParaCalificarFemaleCharacterFromPool)Actividad.running;
			ActualizarValoresDeModelo();
			obj.aparienciaFisica.GetScore(entrevistaParaCalificarFemaleCharacterFromPool.flagScoreAparienciaCurrentFemaleV2);
			obj.personalidad.GetScore(entrevistaParaCalificarFemaleCharacterFromPool.flagScorePersonalidadCurrentFemaleV2);
			haSidoCalificadoPorPlayer = (haSidoCalificado = true);
			calificando = false;
			CrearYDibujar();
		}

		private void MainGoneLateModel_onGoingHome(EstrevistaMainGoneLateModelo obj)
		{
			OnRest();
		}

		private void MainGoneModel_onResting(EstrevistaMainGoneModelo obj)
		{
			OnRest();
		}

		private void OnRest()
		{
			EntrevistaParaCalificarFemaleCharacterFromPool entrevistaParaCalificarFemaleCharacterFromPool = (EntrevistaParaCalificarFemaleCharacterFromPool)Actividad.running;
			if (entrevistaParaCalificarFemaleCharacterFromPool.currentFemaleCharacterAlteradoresApariencia.mapaDeValores != null)
			{
				entrevistaParaCalificarFemaleCharacterFromPool.currentFemaleCharacterAlteradoresApariencia.Save();
			}
			if (entrevistaParaCalificarFemaleCharacterFromPool.currentFemaleCharacterAlteradoresPersonalidad.mapaDeValores != null)
			{
				entrevistaParaCalificarFemaleCharacterFromPool.currentFemaleCharacterAlteradoresPersonalidad.Save();
			}
			if (entrevistaParaCalificarFemaleCharacterFromPool.femaleCharacterCanBeRated && !haSidoCalificado)
			{
				TryAutoRatingAModelo();
			}
			ActualizarValoresDeModelo();
			if (entrevistaParaCalificarFemaleCharacterFromPool.femaleCharacterCanBeRated)
			{
				ratingModel.aparienciaFisica.GetScore(entrevistaParaCalificarFemaleCharacterFromPool.flagScoreAparienciaCurrentFemaleV2);
				ratingModel.personalidad.GetScore(entrevistaParaCalificarFemaleCharacterFromPool.flagScorePersonalidadCurrentFemaleV2);
				entrevistaParaCalificarFemaleCharacterFromPool.CalificarCurrentFemale();
			}
			entrevistaParaCalificarFemaleCharacterFromPool.CurrentFemaleWasInterviewed();
			resting = true;
			Hide();
			Type loaderType = GetLoaderDeNivelDeOficina.Empty(MemoriaDeSMAGamePlay.GetCurrentOfficeLvl());
			Singleton<ActividadesManager>.instance.StartActividad("ComenzarATrabajar", loaderType);
		}

		public void CrearYDibujar(DibujadorDynamico.ExtraData extraData = null)
		{
			if (DialogueManager.IsConversationActive)
			{
				Clear();
				return;
			}
			if (!calificando)
			{
				m_AlwaysOnScreenGeneric.enabled = true;
				m_AlwaysOnScreenGeneric.config = noCalificandoConfig;
				m_AlwaysOnScreenGeneric.transform.position = m_canvasDefaultPosition;
			}
			if (isBinded)
			{
				Clear();
			}
			if (!resting)
			{
				m_lastDrawnModel = CalcularModelObject();
				m_userPanel.Bind(m_lastDrawnModel, m_lastDrawnModel, extraData);
			}
		}

		public void ActualizarValoresDeModelo()
		{
			if (m_userPanel.isBinded)
			{
				m_userPanel.ActualizarValoresDeModelo();
			}
		}

		public void ActualizarValoresDePanel()
		{
			if (m_userPanel.isBinded)
			{
				m_userPanel.ActualizarValoresDePanel();
			}
		}

		public void Clear()
		{
			m_userPanel.Clear();
		}

		public void Show()
		{
			m_userPanel.Show();
		}

		public void Hide()
		{
			m_userPanel.Hide();
		}

		private void M_userPanel_showed(GenericUserPanelBase obj)
		{
			m_showObjectives.valor.valor = true;
			Singleton<InputHintsCollection>.instance.Show("Office");
		}

		private void M_userPanel_hided(GenericUserPanelBase obj)
		{
			m_showObjectives.valor.valor = false;
			Singleton<InputHintsCollection>.instance.Hide("Office");
		}

		public bool CanShow()
		{
			return !resting;
		}

		public object CurrentModelObjectAndState(out bool changed)
		{
			object obj = CalcularModelObject();
			changed = m_lastModel != obj;
			m_lastModel = obj;
			return m_lastModel;
		}

		public object GetLastDrawModel()
		{
			return m_lastDrawnModel;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Dibujar",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			CrearYDibujar();
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Actualizar Valores De Modelo",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			ActualizarValoresDeModelo();
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Actualizar Valores De Panel",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
			ActualizarValoresDePanel();
		}
	}
}
