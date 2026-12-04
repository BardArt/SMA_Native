using System;
using System.Reflection;
using Language.Lua;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public sealed class Lua
	{
		public struct Result
		{
			public LuaValue luaValue;

			public LuaTableWrapper luaTableWrapper;

			public bool HasReturnValue => luaValue != null;

			public string AsString => (!HasReturnValue) ? string.Empty : luaValue.ToString();

			public bool AsBool => (!HasReturnValue || !(luaValue is LuaBoolean)) ? (string.Compare(AsString, "True", StringComparison.OrdinalIgnoreCase) == 0) : (luaValue as LuaBoolean).BoolValue;

			public float AsFloat => (!HasReturnValue) ? 0f : Tools.StringToFloat(luaValue.ToString());

			public int AsInt => HasReturnValue ? Tools.StringToInt(luaValue.ToString()) : 0;

			public bool IsTable => HasReturnValue & (luaValue is LuaTable);

			public LuaTableWrapper AsTable => luaTableWrapper;

			public Result(LuaValue luaValue)
			{
				this.luaValue = luaValue;
				luaTableWrapper = new LuaTableWrapper(luaValue as LuaTable);
			}
		}

		public static readonly Result NoResult = new Result(null);

		private static bool muteExceptions = false;

		private static bool warnRegisteringExistingFunction = false;

		private static LuaTable environment = LuaInterpreter.CreateGlobalEnviroment();

		public static bool WasInvoked { get; set; }

		public static bool MuteExceptions
		{
			get
			{
				return muteExceptions;
			}
			set
			{
				muteExceptions = value;
			}
		}

		public static bool WarnRegisteringExistingFunction
		{
			get
			{
				return warnRegisteringExistingFunction;
			}
			set
			{
				warnRegisteringExistingFunction = value;
			}
		}

		public static LuaTable Environment => environment;

		public static Result Run(string luaCode, bool debug, bool allowExceptions)
		{
			return new Result(RunRaw(luaCode, debug, allowExceptions));
		}

		public static Result Run(string luaCode, bool debug)
		{
			return Run(luaCode, debug, allowExceptions: false);
		}

		public static Result Run(string luaCode)
		{
			return Run(luaCode, debug: false, allowExceptions: false);
		}

		public static bool IsTrue(string luaCondition, bool debug, bool allowExceptions)
		{
			return Tools.IsStringNullOrEmptyOrWhitespace(luaCondition) || Run("return " + luaCondition, debug, allowExceptions).AsBool;
		}

		public static bool IsTrue(string luaCondition, bool debug)
		{
			return IsTrue(luaCondition, debug, allowExceptions: false);
		}

		public static bool IsTrue(string luaCondition)
		{
			return IsTrue(luaCondition, debug: false, allowExceptions: false);
		}

		public static LuaValue RunRaw(string luaCode, bool debug, bool allowExceptions)
		{
			try
			{
				if (string.IsNullOrEmpty(luaCode))
				{
					return null;
				}
				if (Debug.isDebugBuild && debug)
				{
					Debug.Log(string.Format("{0}: Lua({1})", new object[2] { "Dialogue System", luaCode }));
				}
				WasInvoked = true;
				return LuaInterpreter.Interpreter(luaCode, environment);
			}
			catch (Exception ex)
			{
				if (Debug.isDebugBuild && !MuteExceptions)
				{
					Debug.LogError(string.Format("{0}: Lua code '{1}' threw exception '{2}'", new object[3] { "Dialogue System", luaCode, ex.Message }));
				}
				if (allowExceptions)
				{
					throw ex;
				}
				return null;
			}
		}

		public static LuaValue RunRaw(string luaCode, bool debug)
		{
			return RunRaw(luaCode, debug, allowExceptions: false);
		}

		public static LuaValue RunRaw(string luaCode)
		{
			return RunRaw(luaCode, debug: false, allowExceptions: false);
		}

		public static void RegisterFunction(string functionName, object target, MethodInfo method)
		{
			if (environment.ContainsKey(new LuaString(functionName)))
			{
				if (warnRegisteringExistingFunction && DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Can't register Lua function {1}. A function with that name is already registered.", new object[2] { "Dialogue System", functionName }));
				}
				return;
			}
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Registering Lua function {1}", new object[2] { "Dialogue System", functionName }));
			}
			environment.RegisterMethodFunction(functionName, target, method);
		}

		public static void UnregisterFunction(string functionName)
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Unregistering Lua function {1}", new object[2] { "Dialogue System", functionName }));
			}
			environment.SetNameValue(functionName, LuaNil.Nil);
		}
	}
}
