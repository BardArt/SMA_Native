using System;
using System.Collections;
using Assets.TValle.Tools.Runtime.Characters.Scenes;

namespace Assets.TValle.Tools.Runtime.SMA.Jobs
{
	public interface ISMAJobsUIManager
	{
		bool floatingMainMenuIsShowing { get; }

		event Action<ISMAJobsUIManager> showMenuKeyReleased;

		void DrawFloatingMainMenuPanel(object model, out object previousModel, Action onHidden = null);

		void DrawMainMenuPanelOnMainCanvas(object model, out object previousModel);

		void CloseFloatingPanel();

		void CloseMainCanvasPanel();

		void ShowMainPlayerCharacterInfo();

		void ShowMainNonPlayerCharacterInfo();

		void ShowCurrentJobSessionObjetives(bool show, bool force);

		IEnumerator ShowDefaultEndSessionPanel(bool aborted, float income, float activityExpGain, float activityExpTotal, float modelingExpGain, float modelingExpTotal, float managerExpGain, float managerExpTotal, float modelFatigueGain, float modelFatigueTotal, SceneCharacterFromToBuffAndDebuff BuffAndDebuffOnFrom, SceneCharacterFromToBuffAndDebuff BuffAndDebuffOnTo);
	}
}
