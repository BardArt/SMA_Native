using System;

namespace Assets.TValle.Tools.Runtime.Characters.Scenes
{
	public interface ISceneInteractions
	{
		event OnCharactersInteractionHandler onInteraction;

		event OnRegisterChangedHandler onRegister;

		void StartRecording();

		void FinalizeTakingPlaceInteractions();

		ICharactersSceneInteractions GetTakingPlaceInteractions(SceneCharacter from, SceneCharacter to);

		ICharactersSceneInteractions GetTakingPlaceInteractionsNotNull(SceneCharacter from, SceneCharacter to);

		ICharactersSceneInteractions GetTakingPlaceInteractions(Guid from, Guid to);

		ICharactersSceneInteractionsArchived GetMainArchivedInteractions(Guid from, Guid to);

		ICharactersSceneInteractionsArchived GetSecondaryArchivedInteractions(Guid from, Guid to);

		ICharactersSceneInteractionsArchived GetMainAndSecondaryArchivedInteractions(Guid from, Guid to);

		ICharactersSceneInteractionsArchived GetMainAndSecondaryArchivedInteractionsNotNull(SceneCharacter from, SceneCharacter to);

		void EndRecordign();

		void Clear();

		void DefaultBuffAndDebuffGenerate(SceneCharacter male, SceneCharacter female, bool sceneAborted, DateTime now, out SceneCharacterFromToBuffAndDebuff maleBuffByInteractions, out SceneCharacterFromToBuffAndDebuff femaleBuffByInteractions);

		void DefaultBuffAndDebuffGenerate(SceneCharacter male, Guid female, bool sceneAborted, DateTime now, out SceneCharacterFromToBuffAndDebuff maleBuffByInteractions);

		void DefaultBuffAndDebuffGenerateOnlyFemale(Guid male, SceneCharacter female, bool sceneAborted, DateTime now, out SceneCharacterFromToBuffAndDebuff femaleBuffByInteractions);

		void DefaultBuffAndDebuffGenerateOnlyMale(Guid female, SceneCharacter male, bool sceneAborted, DateTime now, out SceneCharacterFromToBuffAndDebuff maleBuffByInteractions);
	}
}
