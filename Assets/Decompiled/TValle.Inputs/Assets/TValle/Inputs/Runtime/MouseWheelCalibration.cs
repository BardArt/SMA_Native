using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Inputs.Runtime.Abstract;
using Assets._ReusableScripts;
using UnityEngine;

namespace Assets.TValle.Inputs.Runtime
{
	public class MouseWheelCalibration : AnalogueCalibration
	{
		public bool canUpdate = true;

		public override bool CanUpdate()
		{
			return base.CanUpdate() & canUpdate;
		}

		protected override float GetAxis()
		{
			return Mathf.Clamp(Singleton<GeneralInputProxy>.instance.characterMovement.wheelAxis, -1f, 1f);
		}
	}
}
