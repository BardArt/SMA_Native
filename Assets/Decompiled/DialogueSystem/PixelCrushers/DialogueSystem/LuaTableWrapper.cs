using System.Collections.Generic;
using Language.Lua;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public class LuaTableWrapper
	{
		public LuaTable luaTable;

		public bool IsValid => luaTable != null;

		public int Count => (luaTable != null) ? Mathf.Max(luaTable.Length, luaTable.Count) : 0;

		public IEnumerable<string> Keys
		{
			get
			{
				if (luaTable == null || Count <= 0)
				{
					yield break;
				}
				foreach (LuaValue key in luaTable.Keys)
				{
					yield return key.ToString();
				}
			}
		}

		public IEnumerable<object> Values
		{
			get
			{
				if (luaTable == null)
				{
					yield break;
				}
				if (luaTable.Length > 0)
				{
					foreach (LuaValue value in luaTable.ListValues)
					{
						yield return (!(value is LuaTable)) ? LuaInterpreterExtensions.LuaValueToObject(value) : new LuaTableWrapper(value as LuaTable);
					}
					yield break;
				}
				if (luaTable.Count <= 0)
				{
					yield break;
				}
				foreach (KeyValuePair<LuaValue, LuaValue> kvp in luaTable.KeyValuePairs)
				{
					yield return (!(kvp.Value is LuaTable)) ? LuaInterpreterExtensions.LuaValueToObject(kvp.Value) : new LuaTableWrapper(kvp.Value as LuaTable);
				}
			}
		}

		public object this[string key]
		{
			get
			{
				if (luaTable == null)
				{
					if (DialogueDebug.LogErrors)
					{
						Debug.LogError(string.Format("{0}: Lua table is null; lookup[{1}] failed", new object[2] { "Dialogue System", key }));
					}
					return null;
				}
				LuaValue nil = LuaNil.Nil;
				if (luaTable.Length > 0)
				{
					nil = luaTable.GetValue(Tools.StringToInt(key));
				}
				else
				{
					LuaValue key2 = luaTable.GetKey(key);
					if (key2 == LuaNil.Nil)
					{
						return null;
					}
					nil = luaTable.GetValue(key);
				}
				if (nil is LuaTable)
				{
					return new LuaTableWrapper(nil as LuaTable);
				}
				return LuaInterpreterExtensions.LuaValueToObject(nil);
			}
		}

		public object this[int key]
		{
			get
			{
				if (luaTable == null)
				{
					if (DialogueDebug.LogErrors)
					{
						Debug.LogError(string.Format("{0}: Lua table is null; lookup[{1}] failed", new object[2] { "Dialogue System", key }));
					}
					return null;
				}
				LuaValue nil = LuaNil.Nil;
				if (luaTable.Length > 0)
				{
					nil = luaTable.GetValue(key);
				}
				else
				{
					LuaValue key2 = luaTable.GetKey(key.ToString());
					if (key2 == LuaNil.Nil)
					{
						return null;
					}
					nil = luaTable.GetValue(key);
				}
				if (nil is LuaTable)
				{
					return new LuaTableWrapper(nil as LuaTable);
				}
				return LuaInterpreterExtensions.LuaValueToObject(nil);
			}
		}

		public LuaTableWrapper(LuaTable luaTable)
		{
			this.luaTable = luaTable;
		}
	}
}
