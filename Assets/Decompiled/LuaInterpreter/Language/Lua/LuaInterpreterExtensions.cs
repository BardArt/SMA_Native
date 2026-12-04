using System;
using System.Collections.Generic;

namespace Language.Lua
{
	public static class LuaInterpreterExtensions
	{
		public static List<LuaValue> EvaluateAll(List<Expr> exprList, LuaTable environment)
		{
			List<LuaValue> list = new List<LuaValue>();
			foreach (Expr expr in exprList)
			{
				list.Add(expr.Evaluate(environment));
			}
			return list;
		}

		public static LuaValue ObjectToLuaValue(object o)
		{
			if (o == null)
			{
				return LuaNil.Nil;
			}
			Type type = o.GetType();
			if ((object)type == typeof(bool))
			{
				return (!(bool)o) ? LuaBoolean.False : LuaBoolean.True;
			}
			if ((object)type == typeof(int))
			{
				return new LuaNumber((int)o);
			}
			if ((object)type == typeof(float))
			{
				return new LuaNumber((float)o);
			}
			if ((object)type == typeof(double))
			{
				return new LuaNumber((double)o);
			}
			if ((object)type == typeof(string))
			{
				return new LuaString((string)o);
			}
			if (o is LuaValue)
			{
				return o as LuaValue;
			}
			return new LuaString(o.ToString());
		}

		public static object LuaValueToObject(LuaValue luaValue)
		{
			if (luaValue == null)
			{
				return null;
			}
			if (luaValue is LuaNumber)
			{
				return (float)(luaValue as LuaNumber).Number;
			}
			return luaValue.Value;
		}
	}
}
