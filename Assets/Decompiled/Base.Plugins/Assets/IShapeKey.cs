using UnityEngine;

namespace Assets
{
	public interface IShapeKey
	{
		string nombre { get; }

		bool polar { get; }

		float GetValor(SkinnedMeshRenderer renderer);

		void SetValor(SkinnedMeshRenderer renderer, float valor);

		bool TryGetValor(SkinnedMeshRenderer renderer, out float valor);

		bool TrySetValor(SkinnedMeshRenderer renderer, float valor);
	}
}
