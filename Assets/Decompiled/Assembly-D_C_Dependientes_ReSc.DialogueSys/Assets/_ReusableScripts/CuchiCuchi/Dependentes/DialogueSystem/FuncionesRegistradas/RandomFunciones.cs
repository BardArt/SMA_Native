using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.FuncionesRegistradas
{
	public class RandomFunciones : CustomUpdatedMonobehaviourBase
	{
		public float frameValue;

		public float frameValue2;

		public int frameInt2Value;

		public int frameInt3Value;

		public int frameInt4Value;

		public int frameInt5Value;

		public int frameInt6Value;

		public override int updateEvent1Index => 0;

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("RandomFrameValue", this, GetType().GetMethod("RandomFrameValue"));
			Lua.RegisterFunction("RandomFrameValue2", this, GetType().GetMethod("RandomFrameValue2"));
			Lua.RegisterFunction("RandomValue", this, GetType().GetMethod("RandomValue"));
			Lua.RegisterFunction("RandomFrameInt2Value", this, GetType().GetMethod("RandomFrameInt2Value"));
			Lua.RegisterFunction("RandomFrameInt3Value", this, GetType().GetMethod("RandomFrameInt3Value"));
			Lua.RegisterFunction("RandomFrameInt4Value", this, GetType().GetMethod("RandomFrameInt4Value"));
			Lua.RegisterFunction("RandomFrameInt5Value", this, GetType().GetMethod("RandomFrameInt5Value"));
			Lua.RegisterFunction("RandomFrameInt6Value", this, GetType().GetMethod("RandomFrameInt6Value"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("RandomFrameValue");
			Lua.UnregisterFunction("RandomFrameValue2");
			Lua.UnregisterFunction("RandomValue");
			Lua.UnregisterFunction("RandomFrameInt2Value");
			Lua.UnregisterFunction("RandomFrameInt3Value");
			Lua.UnregisterFunction("RandomFrameInt4Value");
			Lua.UnregisterFunction("RandomFrameInt5Value");
			Lua.UnregisterFunction("RandomFrameInt6Value");
		}

		public override void OnUpdateEvent1()
		{
			frameValue = Random.value;
			frameValue2 = Random.value;
			frameInt2Value = Random.Range(0, 2);
			frameInt3Value = Random.Range(0, 3);
			frameInt4Value = Random.Range(0, 4);
			frameInt5Value = Random.Range(0, 5);
			frameInt6Value = Random.Range(0, 6);
		}

		public float RandomFrameValue()
		{
			return frameValue;
		}

		public float RandomFrameValue2()
		{
			return frameValue2;
		}

		public float RandomValue()
		{
			return Random.value;
		}

		public int RandomFrameInt2Value()
		{
			return frameInt2Value;
		}

		public int RandomFrameInt3Value()
		{
			return frameInt3Value;
		}

		public int RandomFrameInt4Value()
		{
			return frameInt4Value;
		}

		public int RandomFrameInt5Value()
		{
			return frameInt5Value;
		}

		public int RandomFrameInt6Value()
		{
			return frameInt6Value;
		}
	}
}
