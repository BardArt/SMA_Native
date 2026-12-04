using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public class CharacterInfo
	{
		public int id;

		public string nameInDatabase;

		public CharacterType characterType;

		public Transform transform;

		public Texture2D portrait;

		private static Dictionary<string, Transform> registeredActorTransforms = new Dictionary<string, Transform>();

		public bool IsPlayer => characterType == CharacterType.PC;

		public bool IsNPC => characterType == CharacterType.NPC;

		public string Name { get; set; }

		public CharacterInfo(int id, string nameInDatabase, Transform transform, CharacterType characterType, Texture2D portrait)
		{
			this.id = id;
			this.nameInDatabase = nameInDatabase;
			this.characterType = characterType;
			this.portrait = portrait;
			this.transform = transform;
			if (transform == null && !string.IsNullOrEmpty(nameInDatabase))
			{
				GameObject gameObject = SequencerTools.FindSpecifier(nameInDatabase, onlyActiveInScene: true);
				if (gameObject != null)
				{
					this.transform = gameObject.transform;
				}
			}
			Name = ((!(this.transform == null)) ? OverrideActorName.GetActorName(this.transform) : GetLocalizedDisplayNameInDatabase(nameInDatabase));
		}

		public static string GetLocalizedDisplayNameInDatabase(string nameInDatabase)
		{
			string text = DialogueLua.GetLocalizedActorField(nameInDatabase, "Display Name").AsString;
			if (string.IsNullOrEmpty(text) || string.Equals(text, "nil"))
			{
				text = DialogueLua.GetLocalizedActorField(nameInDatabase, "Name").AsString;
			}
			if (string.IsNullOrEmpty(text) || string.Equals(text, "nil"))
			{
				text = nameInDatabase;
			}
			return FormattedText.ParseCode(text);
		}

		public Texture2D GetPicOverride(int picNum)
		{
			if (picNum < 2)
			{
				return portrait;
			}
			int num = picNum - 2;
			Actor actor = DialogueManager.MasterDatabase.GetActor(id);
			return (actor == null || num >= actor.alternatePortraits.Count) ? portrait : actor.alternatePortraits[num];
		}

		public static void RegisterActorTransform(string actorName, Transform actorTransform)
		{
			if (string.IsNullOrEmpty(actorName) || actorTransform == null)
			{
				return;
			}
			if (registeredActorTransforms.ContainsKey(actorName))
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning("Dialogue System: Registering transform " + actorTransform.name + " as actor '" + actorName + "' but another transform is already registered. Overwriting with new transform.", actorTransform);
				}
				registeredActorTransforms[actorName] = actorTransform;
			}
			else
			{
				if (DialogueDebug.LogInfo)
				{
					Debug.Log("Dialogue System: Registering transform " + actorTransform.name + " as actor '" + actorName + "'.", actorTransform);
				}
				registeredActorTransforms.Add(actorName, actorTransform);
			}
		}

		public static void UnregisterActorTransform(string actorName, Transform actorTransform)
		{
			if (!string.IsNullOrEmpty(actorName) && !(actorTransform == null) && registeredActorTransforms.ContainsKey(actorName))
			{
				if (DialogueDebug.LogInfo)
				{
					Debug.Log("Dialogue System: Unregistering transform " + actorTransform.name + " from actor '" + actorName + "'.", actorTransform);
				}
				registeredActorTransforms.Remove(actorName);
			}
		}

		public static Transform GetRegisteredActorTransform(string actorName)
		{
			return (!registeredActorTransforms.ContainsKey(actorName)) ? null : registeredActorTransforms[actorName];
		}
	}
}
