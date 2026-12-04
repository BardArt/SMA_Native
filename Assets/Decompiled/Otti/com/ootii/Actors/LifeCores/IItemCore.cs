using UnityEngine;
using com.ootii.Base;
using com.ootii.Items;

namespace com.ootii.Actors.LifeCores
{
	public interface IItemCore : IItem, IBaseObject, ILifeCore
	{
		GameObject Owner { get; set; }

		Vector3 LocalPosition { get; }

		Quaternion LocalRotation { get; }

		void OnEquipped();

		void OnStored();
	}
}
