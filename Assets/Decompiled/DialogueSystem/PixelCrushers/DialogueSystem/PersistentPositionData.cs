using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/persistent_position_data.html")]
	[AddComponentMenu("Dialogue System/Save System/Persistent Position Data")]
	public class PersistentPositionData : MonoBehaviour
	{
		public string overrideActorName;

		public bool recordCurrentLevel = true;

		[HideInInspector]
		public bool restoreCurrentLevelPosition = true;

		private string actorName => (!string.IsNullOrEmpty(overrideActorName)) ? overrideActorName : base.gameObject.name;

		protected virtual void OnEnable()
		{
			PersistentDataManager.RegisterPersistentData(base.gameObject);
		}

		protected virtual void OnDisable()
		{
			PersistentDataManager.UnregisterPersistentData(base.gameObject);
		}

		public void Start()
		{
			if (string.IsNullOrEmpty(overrideActorName))
			{
				overrideActorName = OverrideActorName.GetInternalName(base.transform);
			}
		}

		public void OnRecordPersistentData()
		{
			string positionString = GetPositionString();
			string text = ((!recordCurrentLevel) ? "Position" : ("Position_" + SanitizeLevelName(Tools.loadedLevelName)));
			if (DialogueDebug.LogInfo)
			{
				Debug.Log("Dialogue System: Persistent Position Data Actor[" + actorName + "]." + text + "='" + positionString + "'", this);
			}
			DialogueLua.SetActorField(actorName, text, positionString);
		}

		public void OnApplyPersistentData()
		{
			string asString = DialogueLua.GetActorField(actorName, "Spawnpoint").AsString;
			if (!string.IsNullOrEmpty(asString))
			{
				GameObject gameObject = Tools.GameObjectHardFind(asString);
				if (gameObject == null)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning("Dialogue System: Persistent Position Data found Actor[" + actorName + "].Spawnpoint value '" + asString + "' but can't find a GameObject with this name in the scene. Moving actor to saved position instead.", this);
					}
				}
				else
				{
					base.transform.position = gameObject.transform.position;
					base.transform.rotation = gameObject.transform.rotation;
					if (DialogueDebug.LogInfo)
					{
						Debug.Log("Dialogue System: Persistent Position Data spawning " + actorName + " at spawnpoint " + gameObject, this);
					}
				}
				DialogueLua.SetActorField(actorName, "Spawnpoint", string.Empty);
				if (gameObject != null)
				{
					return;
				}
			}
			string text = ((!recordCurrentLevel) ? "Position" : ("Position_" + SanitizeLevelName(Tools.loadedLevelName)));
			string asString2 = DialogueLua.GetActorField(actorName, text).AsString;
			if (!string.IsNullOrEmpty(asString2))
			{
				if (DialogueDebug.LogInfo)
				{
					Debug.Log("Dialogue System: Persistent Position Data restoring " + actorName + " to position " + asString2, this);
				}
				ApplyPositionString(asString2);
			}
			else if (DialogueDebug.LogInfo)
			{
				Debug.Log("Dialogue System: Persistent Position Data Actor[" + actorName + "]." + text + " is blank. Not moving " + actorName, this);
			}
		}

		private string GetPositionString()
		{
			string text = ((!recordCurrentLevel) ? string.Empty : DialogueLua.DoubleQuotesToSingle("," + Tools.loadedLevelName));
			return $"{base.transform.position.x},{base.transform.position.y},{base.transform.position.z},{base.transform.rotation.x},{base.transform.rotation.y},{base.transform.rotation.z},{base.transform.rotation.w}{text}";
		}

		private void ApplyPositionString(string s)
		{
			if (string.IsNullOrEmpty(s) || s.Equals("nil"))
			{
				return;
			}
			string[] array = s.Split(new char[1] { ',' });
			if (7 <= array.Length && array.Length <= 8 && (!recordCurrentLevel || array.Length != 8 || string.Equals(array[7], Tools.loadedLevelName)))
			{
				float[] array2 = new float[7];
				for (int i = 0; i < 7; i++)
				{
					array2[i] = 0f;
					float.TryParse(array[i], out array2[i]);
				}
				base.transform.position = new Vector3(array2[0], array2[1], array2[2]);
				base.transform.rotation = new Quaternion(array2[3], array2[4], array2[5], array2[6]);
			}
		}

		public static string SanitizeLevelName(string levelName)
		{
			return DialogueLua.StringToTableIndex(levelName).Replace(".", "_");
		}
	}
}
