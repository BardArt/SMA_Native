using System;
using System.Collections;
using Assets.Base.Plugins.Runtime;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public interface IRopaDeCharacterAdmin
	{
		bool generar { get; set; }

		bool estaGenerando { get; }

		ICharacterRoot characterRoot { get; }

		IRopaManager manager { get; }

		event Action<IRopaDeCharacterAdmin> onGenerated;

		IEnumerator Generar(ItemQuality lookingFor, float lookingForPrecisionPercentage, Action ended = null);

		IEnumerator Generar(Action ended = null);
	}
}
