using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public class DatabaseManager
	{
		private DialogueDatabase masterDatabase;

		private List<DialogueDatabase> loadedDatabases = new List<DialogueDatabase>();

		public DialogueDatabase DefaultDatabase { get; set; }

		public DialogueDatabase MasterDatabase => GetMasterDatabase();

		public DatabaseManager(DialogueDatabase defaultDatabase = null)
		{
			masterDatabase = ScriptableObject.CreateInstance(typeof(DialogueDatabase)) as DialogueDatabase;
			DefaultDatabase = defaultDatabase;
		}

		private DialogueDatabase GetMasterDatabase()
		{
			if (loadedDatabases.Count == 0)
			{
				Add(DefaultDatabase);
			}
			return masterDatabase;
		}

		public void Add(DialogueDatabase database)
		{
			if (database != null && !loadedDatabases.Contains(database))
			{
				if (loadedDatabases.Count == 0)
				{
					DialogueLua.InitializeChatMapperVariables();
				}
				DialogueLua.AddChatMapperVariables(database, loadedDatabases);
				masterDatabase.Add(database);
				loadedDatabases.Add(database);
			}
		}

		public void Remove(DialogueDatabase database)
		{
			if (database != null)
			{
				loadedDatabases.Remove(database);
				masterDatabase.Remove(database, loadedDatabases);
				DialogueLua.RemoveChatMapperVariables(database, loadedDatabases);
			}
		}

		public void Clear()
		{
			DialogueLua.InitializeChatMapperVariables();
			masterDatabase.Clear();
			loadedDatabases.Clear();
		}

		public void Reset(DatabaseResetOptions databaseResetOptions = DatabaseResetOptions.RevertToDefault)
		{
			switch (databaseResetOptions)
			{
			case DatabaseResetOptions.RevertToDefault:
				ResetToDefaultDatabase();
				break;
			case DatabaseResetOptions.KeepAllLoaded:
				ResetToLoadedDatabases();
				break;
			}
		}

		private void ResetToDefaultDatabase()
		{
			Clear();
			Add(DefaultDatabase);
		}

		private void ResetToLoadedDatabases()
		{
			List<DialogueDatabase> list = new List<DialogueDatabase>(loadedDatabases);
			Clear();
			Add(DefaultDatabase);
			foreach (DialogueDatabase item in list)
			{
				Add(item);
			}
		}
	}
}
