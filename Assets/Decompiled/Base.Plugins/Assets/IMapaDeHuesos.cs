using UnityEngine;

namespace Assets
{
	public interface IMapaDeHuesos
	{
		bool ContieneHueso(string fieldONombre, Animator anim);

		Transform ObtenerHueso(string fieldONombre, Animator anim);
	}
}
