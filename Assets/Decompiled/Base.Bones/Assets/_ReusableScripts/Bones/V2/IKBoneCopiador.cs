namespace Assets._ReusableScripts.Bones.V2
{
	public class IKBoneCopiador : IKTransformCopiador
	{
		private BoneHijo m_bone;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_bone = this.GetComponentNotNull<BoneHijo>();
		}

		public void ResetBone()
		{
			m_bone.ResetPosition();
			m_bone.ResetRotation();
			if (m_followScale)
			{
				m_bone.ResetScale();
			}
		}
	}
}
