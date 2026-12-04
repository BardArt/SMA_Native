namespace Language.Lua
{
	public class WhileStmt : Statement
	{
		public Expr Condition;

		public Chunk Body;

		public override LuaValue Execute(LuaTable enviroment, out bool isBreak)
		{
			while (true)
			{
				LuaValue luaValue = Condition.Evaluate(enviroment);
				if (!luaValue.GetBooleanValue())
				{
					break;
				}
				LuaValue luaValue2 = Body.Execute(enviroment, out isBreak);
				if (luaValue2 != null || isBreak)
				{
					isBreak = false;
					return luaValue2;
				}
			}
			isBreak = false;
			return null;
		}
	}
}
