using Assets.TValle.Tools.Runtime.Characters.Intections;

namespace Assets.TValle.Tools.Runtime.Characters.Scenes
{
	public delegate void OnInteractionHandler(ref Interaction newInteraction, ICharactersSceneInteractions sender);
}
