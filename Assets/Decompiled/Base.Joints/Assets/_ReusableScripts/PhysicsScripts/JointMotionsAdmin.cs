using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public sealed class JointMotionsAdmin : BaseJointAdminNoUpdateEvent<JointMotionsAdmin.Configuracion>
	{
		[Serializable]
		public class Configuracion : BaseConfig
		{
			public ConfigurableJointMotion xMotion;

			public ConfigurableJointMotion yMotion;

			public ConfigurableJointMotion zMotion;

			public ConfigurableJointMotion angularXMotion;

			public ConfigurableJointMotion angularYMotion;

			public ConfigurableJointMotion angularZMotion;
		}

		public class Overrides
		{
			public ConfigurableJointMotion? xMotion;

			public ConfigurableJointMotion? yMotion;

			public ConfigurableJointMotion? zMotion;

			public ConfigurableJointMotion? angularXMotion;

			public ConfigurableJointMotion? angularYMotion;

			public ConfigurableJointMotion? angularZMotion;
		}

		public Overrides overrides = new Overrides();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		protected override void OnFix()
		{
			base.joint.xMotion = (overrides.xMotion.HasValue ? overrides.xMotion.Value : base.configuracion.xMotion);
			base.joint.yMotion = (overrides.yMotion.HasValue ? overrides.yMotion.Value : base.configuracion.yMotion);
			base.joint.zMotion = (overrides.zMotion.HasValue ? overrides.zMotion.Value : base.configuracion.zMotion);
			base.joint.angularXMotion = (overrides.angularXMotion.HasValue ? overrides.angularXMotion.Value : base.configuracion.angularXMotion);
			base.joint.angularYMotion = (overrides.angularYMotion.HasValue ? overrides.angularYMotion.Value : base.configuracion.angularYMotion);
			base.joint.angularZMotion = (overrides.angularZMotion.HasValue ? overrides.angularZMotion.Value : base.configuracion.angularZMotion);
		}
	}
}
