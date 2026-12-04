using System;
using System.Collections.Generic;

namespace PixelCrushers.DialogueSystem
{
	public class LuaWatchList
	{
		private List<LuaWatchItem> watchList = new List<LuaWatchItem>();

		public void AddObserver(string luaExpression, LuaChangedDelegate luaChangedHandler)
		{
			watchList.Add(new LuaWatchItem(luaExpression, luaChangedHandler));
		}

		public void RemoveObserver(string luaExpression, LuaChangedDelegate luaChangedHandler)
		{
			watchList.RemoveAll((LuaWatchItem watchItem) => watchItem.Matches(luaExpression, luaChangedHandler));
		}

		public void RemoveAllObservers()
		{
			watchList.Clear();
		}

		public void NotifyObservers()
		{
			if (watchList.Count <= 0)
			{
				return;
			}
			try
			{
				int count = watchList.Count;
				for (int num = count - 1; num >= 0; num--)
				{
					watchList[num].Check();
				}
			}
			catch (InvalidOperationException)
			{
			}
		}
	}
}
