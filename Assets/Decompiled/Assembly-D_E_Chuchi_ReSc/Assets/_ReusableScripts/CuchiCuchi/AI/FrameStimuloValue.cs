using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Serializable]
	[Obsolete]
	public abstract class FrameStimuloValue
	{
		public bool activo = true;

		public bool estimulado => Total() > 0f;

		protected abstract float total();

		public float Total()
		{
			if (!activo)
			{
				return 0f;
			}
			return total();
		}

		public abstract void Clear();
	}
	[Serializable]
	[Obsolete]
	public abstract class FrameStimuloValue<TmaxEnum> : FrameStimuloValue<TmaxEnum, EstimuloTactilData>
	{
		public abstract TmaxEnum GetMaxEnum();

		public abstract void AcumularSession(Emocion.SessionDeEstimulo session);

		protected void AcumularSessionDeTipo(ref EstimuloTactilData estimulo, Emocion.SessionDeEstimulo session)
		{
			if (estimulo.estimulo > 0f && ((int)session.tipos).HasFlag((int)estimulo.tipo))
			{
				PartesHumanasParaAi maxEstimuloParte = GetMaxEstimuloParte();
				session.Acumular(estimulo.estimulo, maxEstimuloParte);
			}
		}

		public abstract PartesHumanasParaAi GetMaxEstimuloParte();
	}
	[Serializable]
	[Obsolete]
	public abstract class FrameStimuloValue<TmaxEnum, Testimulodata> : FrameStimuloValue
	{
		public abstract Testimulodata GetMaxEstimuloData();
	}
}
