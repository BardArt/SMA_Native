using UnityEngine;
using UnityEngine.SceneManagement;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	[AddComponentMenu("")]
	public class SequencerCommandLoadLevel : SequencerCommand
	{
		public void Start()
		{
			string parameter = GetParameter(0);
			string parameter2 = GetParameter(1);
			if (string.IsNullOrEmpty(parameter))
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: LoadLevel() level name is an empty string", "Dialogue System"));
				}
			}
			else
			{
				if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: Sequencer: LoadLevel({1})", "Dialogue System", GetParameters()));
				}
				DialogueLua.SetActorField("Player", "Spawnpoint", parameter2);
				LevelManager levelManager = Object.FindObjectOfType<LevelManager>();
				if (levelManager != null)
				{
					levelManager.LoadLevel(parameter);
				}
				else
				{
					PersistentDataManager.Record();
					PersistentDataManager.LevelWillBeUnloaded();
					SceneManager.LoadScene(parameter, LoadSceneMode.Single);
					PersistentDataManager.Apply();
				}
			}
			Stop();
		}
	}
}
