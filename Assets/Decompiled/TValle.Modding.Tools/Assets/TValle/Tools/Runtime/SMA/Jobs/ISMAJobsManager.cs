using System;
using System.Collections;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets.TValle.Tools.Runtime.Clothing;
using Assets.TValle.Tools.Runtime.Memory;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.TValle.Tools.Runtime.SMA.Jobs
{
	public interface ISMAJobsManager
	{
		ISceneInteractions interactions { get; }

		ISMAJobsUIManager UI { get; }

		ISMAJobsObjectives objectives { get; }

		ISMAJobsOutfits outfits { get; }

		Language gameLanguage { get; }

		ISMAJob current { get; }

		IContextMemory GetMemory(ISMAJob job);

		IContextMemory GetMemory(string jobID);

		IContextMemory GetCharacterInMemory(ISMAJob job, SceneCharacter character);

		IContextMemory GetCharacterInMemory(string jobID, string characterID);

		void UpdateCharacterMemory(SceneCharacter character);

		bool TrySaveFemaleCharacterApparenceToMemory(SceneCharacter femaleCharacter);

		void AddAdditinalLogicToScene(Scene scene, float phoneAndCameraScreenEmissionModifier);

		IEnumerator CheckMainCamera();

		IEnumerator GenerateMaleCharacter(Vector3 feetPosition, Vector3 bodyForwardDirection, IMaleRandomGeneratorOverrider overrider, Action<SceneCharacter> result, Action<SceneCharacter> beforeAwake, string outfitID);

		IEnumerator LoadMaleCharacter(Guid id, Vector3 feetPosition, Vector3 bodyForwardDirection, Action<SceneCharacter> result, Action<SceneCharacter> beforeAwake, IMaleRandomGeneratorOverrider overriderIfGenerated = null);

		IEnumerator LoadFemaleCharacter(Guid id, Vector3 feetPosition, Vector3 bodyForwardDirection, Action<SceneCharacter> result, Action<SceneCharacter> onLoading = null);

		void DestroyCharacter(Guid id);

		void DeleteAndDestroyCharacter(Guid id);

		void SetMainPlayerCharacterInputsActive(bool value);

		void StartJob(string id, int Lvl, Guid male, Guid female, Action<Exception> OnStaredJobRutine = null);

		void EndCurrentJob(Action<Exception> OnEndedJobRutine = null);

		void AbortCurrentJob(Action<Exception> OnAbortedJobRutine = null);

		float AddExpToMainPlayerInCurrentJob(float levels);

		float AddExpToMainNonPlayerInCurrentJob(float levels);

		float AddModelingExpToMainNonPlayer(float levels, out float totalEnMemoria);

		float AddModelingExpToMainPlayer(float levels);

		float AddModelingExpToHeroPlayer(float levels);

		float AddFatigueToCurrentJob(float percentage);

		float AddFatigueToMainNonPlayer(float percentage);

		float AddFatigueToMainNonPlayerInJob(float percentage);

		float PayMoneyToManager(float paymnentAmountModifier, float paymnentAmountAddBonus);

		float GetExpToMainPlayerInCurrentJob();

		float GetExpToMainNonPlayerInCurrentJob();

		void GetPreferredTreatmentForClientsWeights(Guid characterID, out float nonSexual, out float softCore, out float hardcore);

		void SetOutfit(Guid characterID, ITValleOutfit outfit);

		IEnumerator SetOutfitAndWait(Guid characterID, ITValleOutfit outfit);

		void DropAllProps(Guid characterID);

		float CalculeModelingExp(float maxSessionExpGain, (Guid from, Guid to)? charactersOverrider = null);
	}
}
