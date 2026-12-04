using UnityEngine.AddressableAssets;

namespace Assets.TValle.Adresables.Runtime
{
	public interface IAddressablesPorIndex
	{
		AssetReference Obtener(int index);
	}
}
