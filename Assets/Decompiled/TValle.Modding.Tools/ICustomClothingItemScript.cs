using System.Collections.Generic;
using UnityEngine;

public interface ICustomClothingItemScript
{
	void OnInit(GameObject yourClothingItemInstance, GameObject yourClothingItemCustomArmatureInstance);

	void OnCollidersInit(IReadOnlyList<GameObject> yourClothingItemInstantiatedColliders);

	void OnMaterialsAdded();

	void OnAdded();

	void OnShown();

	void OnHidden();

	void OnRemoved();
}
