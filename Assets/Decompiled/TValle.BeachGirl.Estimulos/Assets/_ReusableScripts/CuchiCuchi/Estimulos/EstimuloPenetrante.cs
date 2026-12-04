using System;
using Assets.TValle.BeachGirl;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos
{
	[Serializable]
	public class EstimuloPenetrante : InteracionEstimulanteBasica
	{
		[Serializable]
		private struct DataPenetrante
		{
			public TipoDeEstimuloCoital tipoDeEstimuloCoital;

			public TipoDeProp tipoDeProp;

			public IPene penetradoPor;

			public IHole holePenetrado;

			public bool justPenetrated;

			public Percentage desgasteVisualActualMotion;

			public Percentage desgasteAIActualMotion;

			public Percentage desgasteVisualActualProfundidad;

			public Percentage desgasteAIActualProfundidad;

			public Percentage desgasteVisualActualAnchura;

			public Percentage desgasteAIActualAnchura;

			public PenetrationInfoLocal estadoActual;

			public PenetrationInfoLocal cambiosEnElUltimoFrame;

			public PenetrationInfoLocal velocidadDeCambios;
		}

		[SerializeField]
		private DataPenetrante m_DataPenetrante;

		public TipoDeProp tipoDeProp
		{
			get
			{
				return m_DataPenetrante.tipoDeProp;
			}
			set
			{
				m_DataPenetrante.tipoDeProp = value;
			}
		}

		public TipoDeEstimuloCoitalConPenes tipoDeEstimuloCoitalConPenes
		{
			get
			{
				switch (m_DataPenetrante.tipoDeEstimuloCoital)
				{
				case TipoDeEstimuloCoital.None:
					return TipoDeEstimuloCoitalConPenes.None;
				case TipoDeEstimuloCoital.conPene:
					return TipoDeEstimuloCoitalConPenes.conPene;
				case TipoDeEstimuloCoital.conDedo:
					return TipoDeEstimuloCoitalConPenes.conDedo;
				case TipoDeEstimuloCoital.otros:
					switch (m_DataPenetrante.tipoDeProp)
					{
					case TipoDeProp.dildo:
						return TipoDeEstimuloCoitalConPenes.toyCogida;
					case TipoDeProp.bulbEnema:
					case TipoDeProp.jeringa:
					case TipoDeProp.lubeTube:
						return TipoDeEstimuloCoitalConPenes.aplicar;
					default:
						return TipoDeEstimuloCoitalConPenes.explorar;
					}
				default:
					throw new ArgumentOutOfRangeException(m_DataPenetrante.tipoDeEstimuloCoital.ToString());
				}
			}
		}

		public IPene penetradoPor
		{
			get
			{
				return m_DataPenetrante.penetradoPor;
			}
			set
			{
				m_DataPenetrante.penetradoPor = value;
			}
		}

		public IHole holePenetrado
		{
			get
			{
				return m_DataPenetrante.holePenetrado;
			}
			set
			{
				m_DataPenetrante.holePenetrado = value;
			}
		}

		public bool justPenetrated
		{
			get
			{
				return m_DataPenetrante.justPenetrated;
			}
			set
			{
				m_DataPenetrante.justPenetrated = value;
			}
		}

		public Percentage desgasteVisualActualMotion
		{
			get
			{
				return m_DataPenetrante.desgasteVisualActualMotion;
			}
			set
			{
				m_DataPenetrante.desgasteVisualActualMotion = value;
			}
		}

		public Percentage desgasteAIActualMotion
		{
			get
			{
				return m_DataPenetrante.desgasteAIActualMotion;
			}
			set
			{
				m_DataPenetrante.desgasteAIActualMotion = value;
			}
		}

		public Percentage desgasteVisualActualProfundidad
		{
			get
			{
				return m_DataPenetrante.desgasteVisualActualProfundidad;
			}
			set
			{
				m_DataPenetrante.desgasteVisualActualProfundidad = value;
			}
		}

		public Percentage desgasteAIActualProfundidad
		{
			get
			{
				return m_DataPenetrante.desgasteAIActualProfundidad;
			}
			set
			{
				m_DataPenetrante.desgasteAIActualProfundidad = value;
			}
		}

		public Percentage desgasteVisualActualAnchura
		{
			get
			{
				return m_DataPenetrante.desgasteVisualActualAnchura;
			}
			set
			{
				m_DataPenetrante.desgasteVisualActualAnchura = value;
			}
		}

		public Percentage desgasteAIActualAnchura
		{
			get
			{
				return m_DataPenetrante.desgasteAIActualAnchura;
			}
			set
			{
				m_DataPenetrante.desgasteAIActualAnchura = value;
			}
		}

		public PenetrationInfoLocal estadoActual
		{
			get
			{
				return m_DataPenetrante.estadoActual;
			}
			set
			{
				m_DataPenetrante.estadoActual = value;
			}
		}

		public PenetrationInfoLocal cambiosEnElUltimoFrame
		{
			get
			{
				return m_DataPenetrante.cambiosEnElUltimoFrame;
			}
			set
			{
				m_DataPenetrante.cambiosEnElUltimoFrame = value;
			}
		}

		public PenetrationInfoLocal velocidadDeCambios
		{
			get
			{
				return m_DataPenetrante.velocidadDeCambios;
			}
			set
			{
				m_DataPenetrante.velocidadDeCambios = value;
			}
		}

		public TipoDeEstimuloCoital tipoDeEstimuloCoital
		{
			get
			{
				return m_DataPenetrante.tipoDeEstimuloCoital;
			}
			set
			{
				m_DataPenetrante.tipoDeEstimuloCoital = value;
			}
		}

		protected override bool ConvinableCon(InteracionEstimulanteBasica other)
		{
			if (!(other is EstimuloPenetrante estimuloPenetrante))
			{
				return false;
			}
			return estimuloPenetrante.m_DataPenetrante.tipoDeEstimuloCoital == m_DataPenetrante.tipoDeEstimuloCoital;
		}

		public sealed override void CopiarA(object resultado, bool convinarPartesEstimuladas)
		{
			base.CopiarA(resultado, convinarPartesEstimuladas);
			(resultado as EstimuloPenetrante).m_DataPenetrante = m_DataPenetrante;
		}

		public sealed override void Clear()
		{
			base.Clear();
			m_DataPenetrante = default(DataPenetrante);
		}
	}
}
