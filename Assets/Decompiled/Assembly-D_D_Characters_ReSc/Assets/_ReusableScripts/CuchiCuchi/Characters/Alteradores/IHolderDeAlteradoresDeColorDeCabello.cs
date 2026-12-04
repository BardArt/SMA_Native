using System;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores
{
	public interface IHolderDeAlteradoresDeColorDeCabello
	{
		event Action onAlteradorDeColorChanged;

		void GetValoresDeAlteradorDeColorDeCabello(out float a, out float b, out float c);
	}
}
