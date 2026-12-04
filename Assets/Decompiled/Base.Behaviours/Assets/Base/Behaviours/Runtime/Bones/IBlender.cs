using UnityEngine;

namespace Assets.Base.Behaviours.Runtime.Bones
{
	public interface IBlender
	{
		void Blend(ICharacter poseTo, IPoseTarget target, Transform GoTo = null);
	}
}
