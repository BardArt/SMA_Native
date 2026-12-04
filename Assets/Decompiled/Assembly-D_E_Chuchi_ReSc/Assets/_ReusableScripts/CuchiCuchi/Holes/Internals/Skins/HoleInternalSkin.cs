using System;
using Assets._ReusableScripts.CuchiCuchi.Skins;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Skins
{
	public class HoleInternalSkin : Skin
	{
		protected sealed override bool cookAfterPhysics => false;

		public sealed override bool corregirLayer
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public sealed override bool corregirRootBone
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public sealed override bool cambiarBonesReferences
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			CloneMaterialsSimple();
		}
	}
}
