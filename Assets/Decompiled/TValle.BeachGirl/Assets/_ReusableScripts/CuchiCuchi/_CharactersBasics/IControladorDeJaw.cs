using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics
{
	public interface IControladorDeJaw : IControladorDirecto, IComponentStartable
	{
		bool estaObstruido { get; }

		Vector3 animationAngles { get; }

		Vector3 controlladorAngles { get; }
	}
}
