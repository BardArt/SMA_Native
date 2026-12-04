using UnityEngine;

namespace Assets.TValle.Adresables.Runtime
{
	public delegate void LoadAssetAsyncQueueByIndexSimpleLoadedHandler<T>(T asset, int index) where T : Object;
}
