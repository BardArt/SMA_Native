using System;
using Assets._ReusableScripts.Genetica;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos
{
	[Serializable]
	public class ConjuntoEspecificoGenerico : IConjuntoDeGenes
	{
		[SerializeField]
		[ReadOnlyUI]
		private string m_nombreDeConjunto;

		[SerializeField]
		[Range(0f, 1f)]
		private float m_fitnes;

		public string conjuntoName => m_nombreDeConjunto;

		public float fitnes
		{
			get
			{
				return m_fitnes;
			}
			set
			{
				m_fitnes = Mathf.Clamp01(value);
			}
		}

		public ConjuntoEspecificoGenerico(string nombreDeConjunto)
		{
			if (string.IsNullOrWhiteSpace(nombreDeConjunto))
			{
				throw new NotSupportedException();
			}
			m_nombreDeConjunto = nombreDeConjunto;
		}

		public bool GenePertenece(object identificador)
		{
			return ConjuntosDeAparienciaFisica.ContieneIdentificador(m_nombreDeConjunto, identificador);
		}

		public void ResetFitnes()
		{
			m_fitnes = 0f;
		}
	}
}
