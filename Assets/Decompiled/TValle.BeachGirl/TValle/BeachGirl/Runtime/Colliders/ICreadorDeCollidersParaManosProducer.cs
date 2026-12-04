using Assets;
using Assets._ReusableScripts.CuchiCuchi;

namespace TValle.BeachGirl.Runtime.Colliders
{
	public interface ICreadorDeCollidersParaManosProducer : IComponentStartable
	{
		CreadorDeCollidersParaManos r { get; }

		CreadorDeCollidersParaManos l { get; }
	}
}
