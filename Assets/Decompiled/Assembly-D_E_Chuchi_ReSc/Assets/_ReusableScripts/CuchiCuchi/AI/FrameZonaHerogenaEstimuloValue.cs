using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Serializable]
	[Obsolete]
	public class FrameZonaHerogenaEstimuloValue : FrameStimuloValue<ZonaErogenaUbicacion>
	{
		public EstimuloTactilData brazos = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData cabeza = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData cadera = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData cintura = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData entrepierna = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData pecho = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData piernas = EstimuloTactilData.nuevaInstancia;

		public static FrameZonaHerogenaEstimuloValue nuevaInstancia => new FrameZonaHerogenaEstimuloValue();

		private FrameZonaHerogenaEstimuloValue()
		{
		}

		public override void Clear()
		{
			cabeza.Clear();
			pecho.Clear();
			cintura.Clear();
			cadera.Clear();
			entrepierna.Clear();
			brazos.Clear();
			piernas.Clear();
		}

		public override void AcumularSession(Emocion.SessionDeEstimulo session)
		{
			AcumularSessionDeTipo(ref brazos, session);
			AcumularSessionDeTipo(ref cabeza, session);
			AcumularSessionDeTipo(ref cadera, session);
			AcumularSessionDeTipo(ref cintura, session);
			AcumularSessionDeTipo(ref entrepierna, session);
			AcumularSessionDeTipo(ref pecho, session);
			AcumularSessionDeTipo(ref piernas, session);
		}

		public override ZonaErogenaUbicacion GetMaxEnum()
		{
			if (entrepierna.estimulo > 0f)
			{
				return ZonaErogenaUbicacion.entrepierna;
			}
			if (piernas.estimulo > 0f)
			{
				return ZonaErogenaUbicacion.piernas;
			}
			if (cadera.estimulo > 0f)
			{
				return ZonaErogenaUbicacion.cadera;
			}
			if (pecho.estimulo > 0f)
			{
				return ZonaErogenaUbicacion.pecho;
			}
			if (cintura.estimulo > 0f)
			{
				return ZonaErogenaUbicacion.cintura;
			}
			if (cabeza.estimulo > 0f)
			{
				return ZonaErogenaUbicacion.cabeza;
			}
			if (brazos.estimulo > 0f)
			{
				return ZonaErogenaUbicacion.brazos;
			}
			throw new InvalidOperationException("no se puede solicitar este procedimiento sin ningun estimulo");
		}

		public override EstimuloTactilData GetMaxEstimuloData()
		{
			if (entrepierna.estimulo > 0f)
			{
				return entrepierna;
			}
			if (piernas.estimulo > 0f)
			{
				return piernas;
			}
			if (cadera.estimulo > 0f)
			{
				return cadera;
			}
			if (pecho.estimulo > 0f)
			{
				return pecho;
			}
			if (cintura.estimulo > 0f)
			{
				return cintura;
			}
			if (cabeza.estimulo > 0f)
			{
				return cabeza;
			}
			if (brazos.estimulo > 0f)
			{
				return brazos;
			}
			throw new InvalidOperationException("no se puede solicitar este procedimiento sin ningun estimulo");
		}

		protected override float total()
		{
			return cabeza.estimulo + pecho.estimulo + cintura.estimulo + cadera.estimulo + entrepierna.estimulo + brazos.estimulo + piernas.estimulo;
		}

		public override PartesHumanasParaAi GetMaxEstimuloParte()
		{
			return GetMaxEnum().Parse();
		}
	}
}
