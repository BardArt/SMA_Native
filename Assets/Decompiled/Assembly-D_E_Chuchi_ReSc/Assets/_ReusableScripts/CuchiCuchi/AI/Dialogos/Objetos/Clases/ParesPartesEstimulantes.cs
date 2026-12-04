using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases
{
	[Serializable]
	public class ParesPartesEstimulantes : BaseParesInt<ParDePartesEstimulantes, ParteQuePuedeEstimular>
	{
		public override int GetInt(ParteQuePuedeEstimular tag)
		{
			return (int)tag;
		}
	}
}
