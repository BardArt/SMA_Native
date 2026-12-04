using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases
{
	[Serializable]
	public class ParDePartesEstimulantes : BaseParInt<ParteQuePuedeEstimular>
	{
		public sealed override int GetInt()
		{
			return (int)flag;
		}
	}
}
