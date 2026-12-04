using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases
{
	[Serializable]
	public class ParesDeReaccion : BaseParesInt<ParDeReaccion, ReaccionHumana>
	{
		public sealed override int GetInt(ReaccionHumana tag)
		{
			return (int)tag;
		}
	}
}
