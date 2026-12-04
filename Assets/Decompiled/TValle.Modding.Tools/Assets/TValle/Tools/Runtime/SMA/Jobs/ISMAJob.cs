using System;
using System.Collections;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets.TValle.Tools.Runtime.SMA.Moddding.Jobs.Maps;
using UnityEngine.SceneManagement;

namespace Assets.TValle.Tools.Runtime.SMA.Jobs
{
	public interface ISMAJob
	{
		public delegate void CharacterChangedHandler(SceneCharacter newOne, SceneCharacter oldOne, ISMAJob sender);

		bool isInit { get; }

		bool isAborted { get; set; }

		bool nonPlayerCharacterWillRememberPlayerCharacter { get; }

		SceneCharacter mainPlayerCharacter { get; }

		SceneCharacter mainNonPlayerCharacter { get; }

		DateTime date { get; }

		string ID { get; }

		string Name { get; }

		int lvl { get; }

		Scene mainScene { get; }

		Scene lightingAndGeometricsScene { get; }

		bool showModelingExpGainProgress { get; }

		bool showModelingExpGainProgressOnlyIfGameObjectivesIsShowing { get; }

		float maxModelingExpGainPerSession { get; }

		string modelingPracticeGotoID { get; }

		bool alwaysDoModelingPractice { get; }

		bool requiresModelingContract { get; }

		event CharacterChangedHandler mainPlayerChanged;

		event CharacterChangedHandler mainNonPlayerChanged;

		void Init(ISMAJobsManager jobManager, SMAJobMap map, int Lvl, Guid mainPlayerCharacterID, Guid mainNonPlayerCharacterID, DateTime inGameDate);

		IEnumerator Load();

		IEnumerator DoStart();

		IEnumerator Introduce();

		void OnNonPlayerMaxEmotionValue(Emotion emotion);

		bool OnNonPlayerMaxEmotionValueBuffer(Emotion emotion);

		void OnPlayerMaxEmotionValue(Emotion emotion);

		bool OnPlayerMaxEmotionValueBuffer(Emotion emotion);

		void BeforeAnimationsUpdate();

		void AfterAnimationsUpdate();

		void BeforePhysicsUpdate();

		void AfterPhysicsUpdate();

		void BeforeAIUpdate();

		void AfterAIUpdate();

		IEnumerator Conclude();

		IEnumerator End();

		IEnumerator UnLoad();
	}
}
