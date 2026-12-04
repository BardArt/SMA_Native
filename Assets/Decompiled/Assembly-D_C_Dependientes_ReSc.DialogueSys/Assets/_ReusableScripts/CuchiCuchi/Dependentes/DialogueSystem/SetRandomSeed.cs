using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using PixelCrushers.DialogueSystem;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public sealed class SetRandomSeed : Singleton<SetRandomSeed>
	{
		protected override void InitData(bool esEditorTime)
		{
			Lua.Run("math.randomseed(" + DateTime.Now.Millisecond + ");");
			Lua.Run("math.random(); math.random(); math.random();");
		}
	}
}
