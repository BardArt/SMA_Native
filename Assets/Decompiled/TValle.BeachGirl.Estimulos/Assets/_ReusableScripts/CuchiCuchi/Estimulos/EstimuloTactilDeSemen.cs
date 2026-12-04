using System;
using Assets.TValle.BeachGirl;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos
{
	[Serializable]
	public class EstimuloTactilDeSemen : EstimuloTactilDeParticulaBase
	{
		[Serializable]
		private struct DataSemenBase
		{
			public IPeneSimple pene;

			public ParteDelCuerpoHumano? penetrando;

			public TipoDeSemen tipoDeSemen;
		}

		[SerializeField]
		private DataSemenBase m_DataSemenBase;

		public IPeneSimple pene
		{
			get
			{
				return m_DataSemenBase.pene;
			}
			set
			{
				m_DataSemenBase.pene = value;
			}
		}

		public ParteDelCuerpoHumano? penetrando
		{
			get
			{
				return m_DataSemenBase.penetrando;
			}
			set
			{
				m_DataSemenBase.penetrando = value;
			}
		}

		public TipoDeSemen tipoDeSemen
		{
			get
			{
				return m_DataSemenBase.tipoDeSemen;
			}
			set
			{
				m_DataSemenBase.tipoDeSemen = value;
			}
		}

		public TipoDeEstimuloTactilDerramante tipoDeEstimuloTactilDerramante
		{
			get
			{
				bool hasValue = m_DataSemenBase.penetrando.HasValue;
				switch (m_DataSemenBase.tipoDeSemen)
				{
				case TipoDeSemen.semen:
					if (!hasValue)
					{
						return TipoDeEstimuloTactilDerramante.cumOn;
					}
					return TipoDeEstimuloTactilDerramante.cumIn;
				case TipoDeSemen.water:
					if (!hasValue)
					{
						return TipoDeEstimuloTactilDerramante.spillOn;
					}
					return TipoDeEstimuloTactilDerramante.flushIn;
				case TipoDeSemen.lubricante:
					if (!hasValue)
					{
						return TipoDeEstimuloTactilDerramante.applyOn;
					}
					return TipoDeEstimuloTactilDerramante.applyIn;
				case TipoDeSemen.orine:
					if (!hasValue)
					{
						return TipoDeEstimuloTactilDerramante.pissOn;
					}
					return TipoDeEstimuloTactilDerramante.pissIn;
				default:
					throw new ArgumentOutOfRangeException(m_DataSemenBase.tipoDeSemen.ToString());
				}
			}
		}

		protected override bool ConvinableCon(InteracionEstimulanteBasica other)
		{
			if (!base.ConvinableCon(other))
			{
				return false;
			}
			if (!(other is EstimuloTactilDeSemen))
			{
				return false;
			}
			return true;
		}

		public override void Clear()
		{
			base.Clear();
			m_DataSemenBase = default(DataSemenBase);
		}

		public override void CopiarA(object resultado, bool convinarPartesEstimuladas)
		{
			base.CopiarA(resultado, convinarPartesEstimuladas);
			if (resultado is EstimuloTactilDeSemen estimuloTactilDeSemen)
			{
				estimuloTactilDeSemen.m_DataSemenBase = m_DataSemenBase;
			}
		}
	}
}
