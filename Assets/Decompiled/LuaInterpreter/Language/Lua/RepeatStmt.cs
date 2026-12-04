namespace Language.Lua
{
	public class RepeatStmt : Statement
	{
		public Chunk Body;

		public Expr Condition;

		public override LuaValue Execute(LuaTable enviroment, out bool isBreak)
		{
			LuaValue luaValue2;
			do
			{
				LuaValue luaValue = Body.Execute(enviroment, out isBreak);
				if (luaValue != null || isBreak)
				{
					isBreak = false;
					return luaValue;
				}
				luaValue2 = Condition.Evaluate(enviroment);
			}
			while (!luaValue2.GetBooleanValue());
			return null;
		}
	}
}
