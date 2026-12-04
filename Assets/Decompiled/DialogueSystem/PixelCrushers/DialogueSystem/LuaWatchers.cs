using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public class LuaWatchers
	{
		private LuaWatchList everyUpdateList = new LuaWatchList();

		private LuaWatchList everyDialogueEntryList = new LuaWatchList();

		private LuaWatchList endOfConversationList = new LuaWatchList();

		public void AddObserver(string luaExpression, LuaWatchFrequency frequency, LuaChangedDelegate luaChangedHandler)
		{
			switch (frequency)
			{
			case LuaWatchFrequency.EveryUpdate:
				everyUpdateList.AddObserver(luaExpression, luaChangedHandler);
				return;
			case LuaWatchFrequency.EveryDialogueEntry:
				everyDialogueEntryList.AddObserver(luaExpression, luaChangedHandler);
				return;
			case LuaWatchFrequency.EndOfConversation:
				endOfConversationList.AddObserver(luaExpression, luaChangedHandler);
				return;
			}
			Debug.LogError(string.Format("{0}: Internal error - unexpected Lua watch frequency {1}", new object[2] { "Dialogue System", frequency }));
		}

		public void RemoveObserver(string luaExpression, LuaWatchFrequency frequency, LuaChangedDelegate luaChangedHandler)
		{
			switch (frequency)
			{
			case LuaWatchFrequency.EveryUpdate:
				everyUpdateList.RemoveObserver(luaExpression, luaChangedHandler);
				return;
			case LuaWatchFrequency.EveryDialogueEntry:
				everyDialogueEntryList.RemoveObserver(luaExpression, luaChangedHandler);
				return;
			case LuaWatchFrequency.EndOfConversation:
				endOfConversationList.RemoveObserver(luaExpression, luaChangedHandler);
				return;
			}
			Debug.LogError(string.Format("{0}: Internal error - unexpected Lua watch frequency {1}", new object[2] { "Dialogue System", frequency }));
		}

		public void RemoveAllObservers(LuaWatchFrequency frequency)
		{
			switch (frequency)
			{
			case LuaWatchFrequency.EveryUpdate:
				everyUpdateList.RemoveAllObservers();
				return;
			case LuaWatchFrequency.EveryDialogueEntry:
				everyDialogueEntryList.RemoveAllObservers();
				return;
			case LuaWatchFrequency.EndOfConversation:
				endOfConversationList.RemoveAllObservers();
				return;
			}
			Debug.LogError(string.Format("{0}: Internal error - unexpected Lua watch frequency {1}", new object[2] { "Dialogue System", frequency }));
		}

		public void RemoveAllObservers()
		{
			everyUpdateList.RemoveAllObservers();
			everyDialogueEntryList.RemoveAllObservers();
			endOfConversationList.RemoveAllObservers();
		}

		public void NotifyObservers(LuaWatchFrequency frequency)
		{
			switch (frequency)
			{
			case LuaWatchFrequency.EveryUpdate:
				everyUpdateList.NotifyObservers();
				return;
			case LuaWatchFrequency.EveryDialogueEntry:
				everyDialogueEntryList.NotifyObservers();
				return;
			case LuaWatchFrequency.EndOfConversation:
				endOfConversationList.NotifyObservers();
				return;
			}
			Debug.LogError(string.Format("{0}: Internal error - unexpected Lua watch frequency {1}", new object[2] { "Dialogue System", frequency }));
		}
	}
}
