using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases
{
	[Serializable]
	public class ParDePartesHumanas : BaseParInt<ParteDelCuerpoHumano>
	{
		public sealed override int GetInt()
		{
			return (int)flag;
		}
	}
}
