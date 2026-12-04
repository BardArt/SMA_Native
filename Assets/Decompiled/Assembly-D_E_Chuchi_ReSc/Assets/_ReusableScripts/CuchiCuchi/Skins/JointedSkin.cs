using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class JointedSkin<Tjoint> : JointedSkinBase where Tjoint : RecalculableJointBase
	{
		public abstract Tjoint joint { get; }

		public sealed override RecalculableJointBase recalculableJoint => joint;

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				if (!joint.gameObject.activeSelf)
				{
					joint.gameObject.SetActive(value: true);
				}
				if (!joint.enabled)
				{
					joint.enabled = true;
				}
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (!quitting)
			{
				if (joint.gameObject.activeSelf)
				{
					joint.gameObject.SetActive(value: false);
				}
				if (joint.enabled)
				{
					joint.enabled = false;
				}
			}
		}
	}
}
