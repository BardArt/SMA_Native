using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Base.CustomMonoBehaviours.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Camaras;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Tools.Runtime.Moddding;
using Assets.TValle.Tools.Runtime.SMA.Jobs;
using Assets.TValle.Tools.Runtime.UI;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.Globales.Updater;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos
{
	public abstract class TValleSMAJob_Ext : TValleSMAJob
	{
		private JobWithClientDefaultMenuModel m_JobWithClientDefaultMenuModel_UIModel;

		private JobWithEmployerDefaultMenuModel m_JobWithEmployerDefaultMenuModel_UIModel;

		private JobWithEmployerModelGoneDefaultMenuModel m_JobWithEmployerModelGoneDefaultMenuModel_UIModel;

		protected GlobalUpdater.Corrutina m_Retirar;

		protected abstract string dispatchDialogueID { get; }

		protected void MainNonPlayerCharacterLookAtMainCharacter(float duration, float wHead, float wEyes, LookAtControllerV2.LookAtType headType, bool headConstantUpdate, LookAtControllerV2.LookAtType eyesType, bool eyesConstantUpdate, float velMod = 1f)
		{
			LookAtControllerV2 componentInChildren = base.mainNonPlayerCharacter.GetComponentInChildren<LookAtControllerV2>();
			if (!(componentInChildren == null))
			{
				MaleChar component = base.mainPlayerCharacter.GetComponent<MaleChar>();
				Transform cameraAtadaTransform = component.cameraAtadaTransform;
				if (cameraAtadaTransform == null)
				{
					cameraAtadaTransform = component.bones.eyeL.transform;
				}
				if (cameraAtadaTransform == null)
				{
					cameraAtadaTransform = component.bones.head.transform;
				}
				if (!(cameraAtadaTransform == null))
				{
					componentInChildren.Mirar(wHead, wEyes, cameraAtadaTransform, headType, headConstantUpdate, eyesType, eyesConstantUpdate, velMod, 100, duration, ControllerPrioridadConfig.prioridad);
				}
			}
		}

		protected void UI_showMenuKeyReleased(ISMAJobsUIManager obj)
		{
			if (!m_jobManager.UI.floatingMainMenuIsShowing)
			{
				m_jobManager.UI.DrawFloatingMainMenuPanel(GetUIMenuModel(), out var _, OnHided);
				if (m_jobManager.UI.floatingMainMenuIsShowing)
				{
					m_jobManager.UI.ShowCurrentJobSessionObjetives(show: true, force: false);
				}
			}
			else
			{
				m_jobManager.UI.CloseFloatingPanel();
				m_jobManager.UI.ShowCurrentJobSessionObjetives(show: false, force: false);
			}
		}

		private void OnHided()
		{
			m_jobManager.UI.ShowCurrentJobSessionObjetives(show: false, force: false);
		}

		protected abstract object GetUIMenuModel();

		protected object GetDefaultUIMenuModel_ForClients()
		{
			if (base.mainNonPlayerCharacter.gameObject.activeInHierarchy)
			{
				if (m_JobWithClientDefaultMenuModel_UIModel == null)
				{
					m_JobWithClientDefaultMenuModel_UIModel = new JobWithClientDefaultMenuModel();
					m_JobWithClientDefaultMenuModel_UIModel.onShowModelInfo += M_mainMenuModel_onShowModelInfo;
					m_JobWithClientDefaultMenuModel_UIModel.onShowClientInfo += M_mainMenuModel_onShowClientInfo;
					m_JobWithClientDefaultMenuModel_UIModel.onLeave += M_mainMenuModel_onLeave;
				}
				return m_JobWithClientDefaultMenuModel_UIModel;
			}
			throw new InvalidOperationException("si es job con cliente, la female no deberia retirarse, al menos en este job");
		}

		protected object GetDefaultUIModel_ForEmployers()
		{
			if (base.mainNonPlayerCharacter.gameObject.activeInHierarchy)
			{
				if (m_JobWithEmployerDefaultMenuModel_UIModel == null)
				{
					m_JobWithEmployerDefaultMenuModel_UIModel = new JobWithEmployerDefaultMenuModel();
					m_JobWithEmployerDefaultMenuModel_UIModel.onModelDismissed += M_mainMenuModel_onModelDismissed;
					m_JobWithEmployerDefaultMenuModel_UIModel.onShowEmployerInfo += M_mainMenuModel_onShowEmployerInfo;
					m_JobWithEmployerDefaultMenuModel_UIModel.onShowModelInfo += M_mainMenuModel_onShowModelInfo;
				}
				return m_JobWithEmployerDefaultMenuModel_UIModel;
			}
			if (m_JobWithEmployerModelGoneDefaultMenuModel_UIModel == null)
			{
				m_JobWithEmployerModelGoneDefaultMenuModel_UIModel = new JobWithEmployerModelGoneDefaultMenuModel();
				m_JobWithEmployerModelGoneDefaultMenuModel_UIModel.onShowEmployerInfo += M_mainMenuModel_onShowEmployerInfo;
				m_JobWithEmployerModelGoneDefaultMenuModel_UIModel.onEndSession += M_mainMenuModelGone_onEndSession;
			}
			return m_JobWithEmployerModelGoneDefaultMenuModel_UIModel;
		}

		private void M_mainMenuModel_onLeave(JobWithClientDefaultMenuModel obj)
		{
			m_jobManager.UI.CloseFloatingPanel();
			AsyncSingleton<JobsManager>.instance.AbortCurrentJob();
		}

		private void M_mainMenuModel_onShowClientInfo(JobWithClientDefaultMenuModel obj)
		{
			m_jobManager.UI.CloseFloatingPanel();
			m_jobManager.UI.ShowMainPlayerCharacterInfo();
		}

		private void M_mainMenuModel_onShowModelInfo(JobWithClientDefaultMenuModel obj)
		{
			m_jobManager.UI.CloseFloatingPanel();
			m_jobManager.UI.ShowMainNonPlayerCharacterInfo();
		}

		private void M_mainMenuModel_onShowModelInfo()
		{
			m_jobManager.UI.CloseFloatingPanel();
			m_jobManager.UI.ShowMainNonPlayerCharacterInfo();
		}

		private void M_mainMenuModel_onShowEmployerInfo()
		{
			m_jobManager.UI.CloseFloatingPanel();
			m_jobManager.UI.ShowMainPlayerCharacterInfo();
		}

		private void M_mainMenuModel_onModelDismissed()
		{
			string conversationID = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID(dispatchDialogueID);
			if (!DialogueManager.IsConversationActive && !string.IsNullOrWhiteSpace(conversationID))
			{
				ActividadesManager instance = Singleton<ActividadesManager>.instance;
				IAnimatorCharacter componentEnRoot = m_jobManager.current.mainNonPlayerCharacter.GetComponentEnRoot<IAnimatorCharacter>();
				if (componentEnRoot != null && instance.current.mainNonPlayerCharacter.TrySerConversarzado(instance.current.mainPlayerCharacter, conversationID))
				{
					m_jobManager.UI.CloseFloatingPanel();
					Singleton<CurrentMainChar>.instance.camara.Ver(componentEnRoot.bones.head.posicionFinal);
					m_jobManager.current.mainPlayerCharacter.GetComponentInChildren<CharacterRotationMode>()?.ForzarBodyRotationPor(2f);
				}
			}
		}

		private void M_mainMenuModelGone_onEndSession()
		{
			m_jobManager.UI.CloseFloatingPanel();
			AsyncSingleton<JobsManager>.instance.AbortCurrentJob();
		}

		protected void ResetInputs()
		{
			Singleton<ActividadesManager>.instance.SetUIInputsActive(active: true);
			AsyncSingleton<JobsManager>.instance.SetMainPlayerCharacterInputsActive(value: true);
		}

		protected abstract IEnumerator RetirarRutine();

		protected void OnEndedRutine(MonoBehaviour owner, ManualCorrutina ended, Exception error)
		{
			ResetInputs();
			if (error != null)
			{
				RetirarPorError();
			}
		}

		protected void RetirarPorError()
		{
			StopAllStates();
			m_Retirar = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.updateActor, this, RetirarRutine());
		}

		protected virtual void StopAllGamePlayStates()
		{
		}

		protected virtual void StopAllStates()
		{
			StopAllGamePlayStates();
			if (m_Retirar?.alive == true)
			{
				m_Retirar.Stop();
			}
			m_Retirar = null;
		}

		protected void TeleportToGOTO(ICharacter navigator, string gotoID, bool turnedAround)
		{
			GoToScenaManager.GoTo goTo = Singleton<GoToScenaManager>.instance.Obtener(gotoID);
			if (goTo == null)
			{
				throw new NullReferenceException("goto is null");
			}
			Singleton<GoToScenaManager>.instance.Apply(navigator, turnedAround, goTo);
		}

		protected IEnumerator NavToGOTORutineSlow(ICharacter navigator, string gotoID, bool OnlyStrafe, Func<bool> customInOn = null, float cornerDistanceMod = 1f, Action termino = null, bool checkAltura = true)
		{
			float t = Mathf.InverseLerp(0.777f, 1.2f, navigator.escala);
			t = Mathf.Lerp(0.9f, 0.5f, t);
			yield return NavToGOTORutine(navigator, gotoID, OnlyStrafe, customInOn, t, cornerDistanceMod, termino, checkAltura);
		}

		protected IEnumerator NavToGOTORutine(ICharacter navigator, string gotoID, bool OnlyStrafe, Func<bool> customInOn = null, float maxMagnitude = 1f, float cornerDistanceMod = 1f, Action termino = null, bool checkAltura = true)
		{
			GoToScenaManager.GoTo GoTo = Singleton<GoToScenaManager>.instance.Obtener(gotoID);
			ICharacterNavegable femNavegable = navigator.GetComponentEnRoot<ICharacterNavegable>();
			if (femNavegable == null)
			{
				throw new NullReferenceException("ICharacterNavegable is null");
			}
			Transform animatorRootMotionTransform = navigator.animatorRootMotionTransform;
			if (animatorRootMotionTransform == null)
			{
				throw new NullReferenceException("root animator is null");
			}
			float presitionMod = Mathf.Lerp(cornerDistanceMod, 1f, 0.5f);
			while (!Singleton<GoToScenaManager>.instance.IsOn(gotoID, animatorRootMotionTransform.position, animatorRootMotionTransform.rotation, false, 0.4f * presitionMod, 45f * presitionMod, !checkAltura) || (customInOn != null && !customInOn()))
			{
				yield return null;
				Singleton<GoToScenaManager>.instance.NavTo(femNavegable, isTurnedAround: false, GoTo, maxMagnitude, cornerDistanceMod, OnlyStrafe);
				while (femNavegable.isGoingToNavite || femNavegable.isNavigating)
				{
					yield return null;
				}
				maxMagnitude *= 0.9f;
				OnlyStrafe = true;
			}
			termino?.Invoke();
		}

		protected ISMAJobObjective CreateObjective(int lvl, string ID, bool checkAfterCompleted, ObjectiveCheckerHandler checkDelegate, ObjectiveCheckFrequency checkFrequency, IReadOnlyList<ISMAJobObjective> subObjectives = null)
		{
			InGameObjectiveText inGameObjectiveText = ((lvl < 0) ? m_map.GetObjectiveText(ID, m_jobManager.gameLanguage) : m_map.GetObjectiveText(lvl, ID, m_jobManager.gameLanguage));
			if (inGameObjectiveText == null)
			{
				Debug.LogError("can load objective text: " + ID, this);
				return null;
			}
			return m_jobManager.objectives.CreateObjective(ID, inGameObjectiveText.desc, checkAfterCompleted, checkDelegate, checkFrequency, subObjectives, inGameObjectiveText.tips);
		}

		protected ISMAJobObjective CreatePercentageObjective(int lvl, string ID, bool checkAfterCompleted, ObjectiveCheckerHandler_RecalculateWeight checkDelegate, ObjectiveCheckFrequency checkFrequency, IReadOnlyList<ISMAJobObjective> subObjectives = null, PercentageObjectiveProgressWeightChandedHandler callback = null)
		{
			InGameObjectiveText inGameObjectiveText = ((lvl < 0) ? m_map.GetObjectiveText(ID, m_jobManager.gameLanguage) : m_map.GetObjectiveText(lvl, ID, m_jobManager.gameLanguage));
			if (inGameObjectiveText == null)
			{
				Debug.LogError("can load objective text: " + ID, this);
				return null;
			}
			return m_jobManager.objectives.CreatePercentageObjective(ID, inGameObjectiveText.desc, checkAfterCompleted, checkDelegate, checkFrequency, subObjectives, inGameObjectiveText.tips, callback);
		}

		protected ISMAJobObjective CreateFlagsObjective(int lvl, string ID, bool checkAfterCompleted, IReadOnlyList<string> Flags, ObjectiveCheckerHandler_IsFlagSet checkDelegate, ObjectiveCheckFrequency checkFrequency, IReadOnlyList<ISMAJobObjective> subObjectives = null, ObjectiveFlagsChandedHandler callback = null)
		{
			InGameObjectiveText inGameObjectiveText = ((lvl < 0) ? m_map.GetObjectiveText(ID, m_jobManager.gameLanguage) : m_map.GetObjectiveText(lvl, ID, m_jobManager.gameLanguage));
			if (inGameObjectiveText == null)
			{
				Debug.LogError("can load objective text: " + ID, this);
				return null;
			}
			return m_jobManager.objectives.CreateFlagsObjective(ID, inGameObjectiveText.desc, checkAfterCompleted, Flags, checkDelegate, checkFrequency, subObjectives, inGameObjectiveText.tips, callback);
		}

		protected ISMAJobObjective CreateUniqueActionsCountObjective(int lvl, string ID, bool checkAfterCompleted, int Capacity, ObjectiveCheckerHandler_GetLastUniqueAction checkDelegate, ObjectiveCheckFrequency checkFrequency, IReadOnlyList<ISMAJobObjective> subObjectives = null, ObjectiveCountChandedHandler callback = null)
		{
			InGameObjectiveText inGameObjectiveText = ((lvl < 0) ? m_map.GetObjectiveText(ID, m_jobManager.gameLanguage) : m_map.GetObjectiveText(lvl, ID, m_jobManager.gameLanguage));
			if (inGameObjectiveText == null)
			{
				Debug.LogError("can load objective text: " + ID, this);
				return null;
			}
			return m_jobManager.objectives.CreateUniqueActionsCountObjective(ID, inGameObjectiveText.desc, checkAfterCompleted, Capacity, checkDelegate, checkFrequency, subObjectives, inGameObjectiveText.tips, callback);
		}

		protected ISMAJobObjective CreateCountOfSingleActionObjective(int lvl, string ID, bool checkAfterCompleted, int Capacity, ObjectiveCheckerHandler_CurrentCount checkDelegate, ObjectiveCheckFrequency checkFrequency, IReadOnlyList<ISMAJobObjective> subObjectives = null, ObjectiveCountChandedHandler callback = null)
		{
			InGameObjectiveText inGameObjectiveText = ((lvl < 0) ? m_map.GetObjectiveText(ID, m_jobManager.gameLanguage) : m_map.GetObjectiveText(lvl, ID, m_jobManager.gameLanguage));
			if (inGameObjectiveText == null)
			{
				Debug.LogError("can load objective text: " + ID, this);
				return null;
			}
			return m_jobManager.objectives.CreateCountOfSingleActionObjective(ID, inGameObjectiveText.desc, checkAfterCompleted, Capacity, checkDelegate, checkFrequency, subObjectives, inGameObjectiveText.tips, callback);
		}

		protected IEnumerator ResetMainCamera(string gotoName)
		{
			GoToScenaManager.GoTo maleGOTO = Singleton<GoToScenaManager>.instance.Obtener(gotoName);
			if (maleGOTO == null)
			{
				throw new ArgumentNullException("maleGOTO", "maleGOTO null reference.");
			}
			yield return CheckMainCamera();
			InstantiatedSingleton<MainCameraRig>.instance.transform.SetPositionAndRotation(maleGOTO.transform.position, maleGOTO.transform.rotation);
			InstantiatedSingleton<MainCameraRig>.instance.transform.position = InstantiatedSingleton<MainCameraRig>.instance.transform.position + new Vector3(0f, 2f, 0f);
		}
	}
}
