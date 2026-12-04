using System.Collections;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/level_manager.html")]
	[AddComponentMenu("Dialogue System/Save System/Level Manager")]
	public class LevelManager : MonoBehaviour
	{
		public string defaultStartingLevel;

		public bool IsLoading { get; private set; }

		protected virtual void Awake()
		{
			IsLoading = false;
		}

		protected virtual void OnEnable()
		{
			PersistentDataManager.RegisterPersistentData(base.gameObject);
		}

		protected virtual void OnDisable()
		{
			PersistentDataManager.UnregisterPersistentData(base.gameObject);
		}

		public void LoadGame(string saveData)
		{
			StartCoroutine(LoadLevelFromSaveData(saveData));
		}

		public void RestartGame()
		{
			StartCoroutine(LoadLevelFromSaveData(null));
		}

		private IEnumerator LoadLevelFromSaveData(string saveData)
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log("Dialogue System: LevelManager: Starting LoadLevelFromSaveData coroutine");
			}
			string levelName = defaultStartingLevel;
			if (string.IsNullOrEmpty(saveData))
			{
				if (DialogueDebug.LogInfo)
				{
					Debug.Log("Dialogue System: LevelManager: Save data is empty, so just resetting database");
				}
				DialogueManager.ResetDatabase(DatabaseResetOptions.RevertToDefault);
			}
			else
			{
				if (DialogueDebug.LogInfo)
				{
					Debug.Log("Dialogue System: LevelManager: Applying save data to get value of 'SavedLevelName' variable");
				}
				Lua.Run(saveData, DialogueDebug.LogInfo);
				levelName = DialogueLua.GetVariable("SavedLevelName").AsString;
				if (string.IsNullOrEmpty(levelName) || string.Equals(levelName, "nil"))
				{
					levelName = defaultStartingLevel;
					if (DialogueDebug.LogInfo)
					{
						Debug.Log("Dialogue System: LevelManager: 'SavedLevelName' isn't defined. Using default level " + levelName);
					}
				}
				else if (DialogueDebug.LogInfo)
				{
					Debug.Log("Dialogue System: LevelManager: SavedLevelName = " + levelName);
				}
			}
			PersistentDataManager.LevelWillBeUnloaded();
			if (CanLoadAsync())
			{
				AsyncOperation async = Tools.LoadLevelAsync(levelName);
				IsLoading = true;
				while (!async.isDone)
				{
					yield return null;
				}
				IsLoading = false;
			}
			else
			{
				Tools.LoadLevel(levelName);
			}
			if (DialogueDebug.LogInfo)
			{
				Debug.Log("Dialogue System: LevelManager finished loading level " + levelName + ". Waiting 2 frames for scene objects to start.");
			}
			yield return null;
			yield return null;
			if (!string.IsNullOrEmpty(saveData))
			{
				if (DialogueDebug.LogInfo)
				{
					Debug.Log("Dialogue System: LevelManager waited 2 frames. Appling save data: " + saveData);
				}
				PersistentDataManager.ApplySaveData(saveData);
			}
			DialogueManager.SendUpdateTracker();
		}

		public void LoadLevel(string levelName)
		{
			StartCoroutine(LoadLevelCoroutine(levelName, -1));
		}

		public void LoadLevel(int levelIndex)
		{
			StartCoroutine(LoadLevelCoroutine(null, levelIndex));
		}

		private IEnumerator LoadLevelCoroutine(string levelName, int levelIndex)
		{
			PersistentDataManager.Record();
			PersistentDataManager.LevelWillBeUnloaded();
			if (CanLoadAsync())
			{
				AsyncOperation async = (string.IsNullOrEmpty(levelName) ? Tools.LoadLevelAsync(levelIndex) : Tools.LoadLevelAsync(levelName));
				IsLoading = true;
				while (!async.isDone)
				{
					yield return null;
				}
				IsLoading = false;
			}
			else if (!string.IsNullOrEmpty(levelName))
			{
				Tools.LoadLevel(levelName);
			}
			else
			{
				Tools.LoadLevel(levelIndex);
			}
			yield return null;
			yield return null;
			GameObject player = GameObject.FindGameObjectWithTag("Player");
			PersistentPositionData persistentPos = ((!(player != null)) ? null : player.GetComponent<PersistentPositionData>());
			bool originalValue = false;
			if (persistentPos != null)
			{
				originalValue = persistentPos.restoreCurrentLevelPosition;
				persistentPos.restoreCurrentLevelPosition = false;
			}
			PersistentDataManager.Apply();
			if (persistentPos != null)
			{
				persistentPos.restoreCurrentLevelPosition = originalValue;
			}
			DialogueManager.SendUpdateTracker();
		}

		private bool CanLoadAsync()
		{
			return true;
		}

		public virtual void OnRecordPersistentData()
		{
			DialogueLua.SetVariable("SavedLevelName", Tools.loadedLevelName);
		}
	}
}
