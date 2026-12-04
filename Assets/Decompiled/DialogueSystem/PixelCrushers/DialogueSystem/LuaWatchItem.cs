namespace PixelCrushers.DialogueSystem
{
	public class LuaWatchItem
	{
		private string currentValue;

		public string LuaExpression { get; set; }

		private event LuaChangedDelegate LuaChanged;

		public LuaWatchItem(string luaExpression, LuaChangedDelegate luaChangedHandler)
		{
			LuaExpression = ((!luaExpression.StartsWith("return ")) ? ("return " + luaExpression) : luaExpression);
			currentValue = Lua.Run(LuaExpression).AsString;
			this.LuaChanged = luaChangedHandler;
		}

		public bool Matches(string luaExpression, LuaChangedDelegate luaChangedHandler)
		{
			return luaChangedHandler == this.LuaChanged && string.Equals(luaExpression, LuaExpression);
		}

		public void Check()
		{
			Lua.Result newValue = Lua.Run(LuaExpression);
			string asString = newValue.AsString;
			if (!string.Equals(currentValue, asString))
			{
				currentValue = asString;
				if (this.LuaChanged != null)
				{
					this.LuaChanged(this, newValue);
				}
			}
		}
	}
}
