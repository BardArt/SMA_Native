using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Serializable]
	[Obsolete]
	public class FramePenetrationEstimuloValue : FrameStimuloValue<FemalePenetracionTipo>
	{
		public EstimuloTactilData anus = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData facial = EstimuloTactilData.nuevaInstancia;

		public EstimuloTactilData vag = EstimuloTactilData.nuevaInstancia;

		public static FramePenetrationEstimuloValue nuevaInstancia => new FramePenetrationEstimuloValue();

		private FramePenetrationEstimuloValue()
		{
		}

		public override void Clear()
		{
			anus.Clear();
			facial.Clear();
			vag.Clear();
		}

		public override void AcumularSession(Emocion.SessionDeEstimulo session)
		{
			AcumularSessionDeTipo(ref anus, session);
			AcumularSessionDeTipo(ref facial, session);
			AcumularSessionDeTipo(ref vag, session);
		}

		public override FemalePenetracionTipo GetMaxEnum()
		{
			if (anus.estimulo > 0f)
			{
				return FemalePenetracionTipo.anus;
			}
			if (vag.estimulo > 0f)
			{
				return FemalePenetracionTipo.vag;
			}
			if (facial.estimulo > 0f)
			{
				return FemalePenetracionTipo.facial;
			}
			throw new InvalidOperationException("no se puede solicitar este procedimiento sin ningun estimulo");
		}

		public override EstimuloTactilData GetMaxEstimuloData()
		{
			if (anus.estimulo > 0f)
			{
				return anus;
			}
			if (vag.estimulo > 0f)
			{
				return vag;
			}
			if (facial.estimulo > 0f)
			{
				return facial;
			}
			throw new InvalidOperationException("no se puede solicitar este procedimiento sin ningun estimulo");
		}

		protected override float total()
		{
			return anus.estimulo + facial.estimulo + vag.estimulo;
		}

		public override PartesHumanasParaAi GetMaxEstimuloParte()
		{
			return GetMaxEnum().Parse();
		}
	}
}
