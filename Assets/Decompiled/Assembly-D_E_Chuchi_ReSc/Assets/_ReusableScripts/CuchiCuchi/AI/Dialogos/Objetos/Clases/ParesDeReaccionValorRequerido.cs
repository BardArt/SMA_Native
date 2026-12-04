using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases
{
	[Serializable]
	public class ParesDeReaccionValorRequerido : BaseParesInt<ParDeReaccionValorRequerido, ReaccionHumana>
	{
		public sealed override int GetInt(ReaccionHumana tag)
		{
			return (int)tag;
		}
	}
}
