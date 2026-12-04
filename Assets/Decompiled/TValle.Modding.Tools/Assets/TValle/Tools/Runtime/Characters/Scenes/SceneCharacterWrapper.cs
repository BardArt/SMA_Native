using System;

namespace Assets.TValle.Tools.Runtime.Characters.Scenes
{
	public class SceneCharacterWrapper
	{
		private WeakReference<SceneCharacter> m_reference;

		public SceneCharacter sceneCharacter
		{
			get
			{
				if (!m_reference.TryGetTarget(out var target))
				{
					return null;
				}
				return target;
			}
		}

		public SceneCharacterWrapper(SceneCharacter Character)
		{
			if (Character == null)
			{
				throw new ArgumentNullException("Character", "Character null reference.");
			}
			m_reference = new WeakReference<SceneCharacter>(Character);
		}
	}
}
