using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases
{
	[Serializable]
	public class ParDeReaccionValorRequerido : BaseParIntMayorOMenor<ReaccionHumana>
	{
		public sealed override int GetInt()
		{
			return (int)flag;
		}
	}
}
