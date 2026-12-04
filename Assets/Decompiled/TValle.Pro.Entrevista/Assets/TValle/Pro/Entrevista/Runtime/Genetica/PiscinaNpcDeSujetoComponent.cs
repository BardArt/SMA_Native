using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs;
using Assets._ReusableScripts.Genetica.NPCs;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Genetica
{
	public class PiscinaNpcDeSujetoComponent : CustomMonobehaviour
	{
		[SerializeField]
		[ReadOnlyUI]
		private PiscinaDeNpcsManager m_piscinaOwner;

		[SerializeField]
		[ReadOnlyUI]
		private SujetoIdentificableNpcAlteradoresFemeninos m_self;

		private bool m_binded;

		public PiscinaDeNpcsManager piscinaOwner => m_piscinaOwner;

		public SujetoIdentificableNpcAlteradoresFemeninos self => m_self;

		public void Bind(PiscinaDeNpcsManager piscina, SujetoIdentificableNpcAlteradoresFemeninos mapa)
		{
			if (m_binded)
			{
				throw new InvalidOperationException();
			}
			if (mapa == null)
			{
				throw new ArgumentNullException("mapa", "mapa null reference.");
			}
			if (piscina == null)
			{
				throw new ArgumentNullException("piscina", "piscina null reference.");
			}
			m_piscinaOwner = piscina;
			m_self = mapa;
			m_binded = true;
		}
	}
}
