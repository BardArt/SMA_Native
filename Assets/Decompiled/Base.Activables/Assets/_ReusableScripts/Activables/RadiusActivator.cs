using Assets._ReusableScripts.Miscellaneous.Activables;
using UnityEngine;

namespace Assets._ReusableScripts.Activables
{
	public abstract class RadiusActivator : ActivadorDeActivable
	{
		public bool debugDraw;

		public float checkRadius = 10f;

		protected abstract Transform GetTarget();

		protected abstract float GetRadiusMod();

		protected override bool Check()
		{
			float num = checkRadius * GetRadiusMod();
			Transform target = GetTarget();
			if (target == null)
			{
				return false;
			}
			bool num2 = (target.position - base.transform.position).magnitude <= num;
			_ = debugDraw;
			if (!num2)
			{
				return false;
			}
			return true;
		}
	}
}
