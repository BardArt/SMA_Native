using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime
{
	public interface ILookAt : IComponentStartable
	{
		Vector3 mirandoWorldPosition { get; }
	}
}
