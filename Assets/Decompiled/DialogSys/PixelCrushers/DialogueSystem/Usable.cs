using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/usable.html")]
	[AddComponentMenu("Dialogue System/Actor/Usable")]
	public class Usable : MonoBehaviour
	{
		public string overrideName;

		public string overrideUseMessage;

		public float maxUseDistance = 5f;

		public string GetName()
		{
			if (string.IsNullOrEmpty(overrideName))
			{
				return base.name;
			}
			if (overrideName.Contains("[lua") || overrideName.Contains("[var"))
			{
				return FormattedText.Parse(overrideName, DialogueManager.MasterDatabase.emphasisSettings).text;
			}
			return overrideName;
		}

		public virtual void Start()
		{
			if (string.IsNullOrEmpty(overrideName))
			{
				OverrideActorName componentInChildren = GetComponentInChildren<OverrideActorName>();
				if (componentInChildren != null)
				{
					overrideName = componentInChildren.overrideName;
				}
			}
		}
	}
}
