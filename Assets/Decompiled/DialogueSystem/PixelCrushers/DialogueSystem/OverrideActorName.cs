using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[AddComponentMenu("Dialogue System/Actor/Override Actor Name")]
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/override_actor_name.html")]
	public class OverrideActorName : MonoBehaviour
	{
		[Tooltip("Use this actor name in conversations.")]
		public string overrideName;

		[Tooltip("Name used when saving persistent data.")]
		public string internalName;

		[Tooltip("Look up the localized field associated with the actor's name.")]
		public bool useLocalizedNameInDatabase;

		public void OnEnable()
		{
			if (!string.IsNullOrEmpty(overrideName))
			{
				CharacterInfo.RegisterActorTransform(overrideName, base.transform);
			}
		}

		public void OnDisable()
		{
			if (!string.IsNullOrEmpty(overrideName))
			{
				CharacterInfo.UnregisterActorTransform(overrideName, base.transform);
			}
		}

		public string GetName()
		{
			string text = ((!string.IsNullOrEmpty(overrideName)) ? overrideName : base.name);
			if (useLocalizedNameInDatabase)
			{
				string localizedDisplayNameInDatabase = CharacterInfo.GetLocalizedDisplayNameInDatabase(DialogueLua.GetActorField(text, "Name").AsString);
				return string.IsNullOrEmpty(localizedDisplayNameInDatabase) ? text : localizedDisplayNameInDatabase;
			}
			return text;
		}

		public string GetOverrideName()
		{
			if (overrideName.Contains("[lua") || overrideName.Contains("[var"))
			{
				return FormattedText.Parse(overrideName, DialogueManager.MasterDatabase.emphasisSettings).text;
			}
			return overrideName;
		}

		public string GetInternalName()
		{
			return (!string.IsNullOrEmpty(internalName)) ? internalName : GetOverrideName();
		}

		public static OverrideActorName GetOverrideActorName(Transform t)
		{
			if (t == null)
			{
				return null;
			}
			OverrideActorName overrideActorName = t.GetComponentInChildren<OverrideActorName>();
			if (overrideActorName == null && t.parent != null)
			{
				overrideActorName = t.parent.GetComponent<OverrideActorName>();
			}
			return overrideActorName;
		}

		public static string GetActorName(Transform t)
		{
			if (t == null)
			{
				return string.Empty;
			}
			OverrideActorName overrideActorName = GetOverrideActorName(t);
			return (!(overrideActorName == null)) ? overrideActorName.GetName() : CharacterInfo.GetLocalizedDisplayNameInDatabase(t.name);
		}

		public static string GetInternalName(Transform t)
		{
			if (t == null)
			{
				return string.Empty;
			}
			OverrideActorName overrideActorName = GetOverrideActorName(t);
			if (overrideActorName != null)
			{
				if (!string.IsNullOrEmpty(overrideActorName.internalName))
				{
					return overrideActorName.internalName;
				}
				if (!string.IsNullOrEmpty(overrideActorName.overrideName))
				{
					return overrideActorName.overrideName;
				}
			}
			return t.name;
		}
	}
}
