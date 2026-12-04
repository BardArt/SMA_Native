using System.Collections.Generic;
using System.Linq;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.AI.Estimulos.ObjetosEstimulantes
{
	public class ManosAgarrantesDeMaleChar : CustomMonobehaviour
	{
		private ManoAgarranteDeMaleChar[] m_manos;

		public IReadOnlyList<ManoAgarranteDeMaleChar> manos => m_manos;

		public void Init(IReadOnlyList<ManoAgarranteDeMaleChar> Manos)
		{
			m_manos = Manos.ToArray();
		}
	}
}
