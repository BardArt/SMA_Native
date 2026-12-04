using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases
{
	[Serializable]
	public class ParesPartesHumanas : BaseParesInt<ParDePartesHumanas, ParteDelCuerpoHumano>
	{
		public sealed override int GetInt(ParteDelCuerpoHumano tag)
		{
			return (int)tag;
		}
	}
}
