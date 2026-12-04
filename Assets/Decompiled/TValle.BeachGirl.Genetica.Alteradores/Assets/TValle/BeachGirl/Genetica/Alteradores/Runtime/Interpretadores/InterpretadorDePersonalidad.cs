using System;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class InterpretadorDePersonalidad
	{
		public static InterpretacionDePersonalidad Interpretar(IInterpretadorHelperConAlteradoresDePersonalidad helper, ITraitsInterpretadorHelper helperTraits, IPersonalidadInterpretadorHelper helperPersonalidad)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			if (helperTraits == null)
			{
				throw new ArgumentNullException("helperTraits", "helperTraits null reference.");
			}
			if (helperPersonalidad == null)
			{
				throw new ArgumentNullException("helperPersonalidad", "helperPersonalidad null reference.");
			}
			InterpretacionDePersonalidad result = default(InterpretacionDePersonalidad);
			result.patience = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.patienceValorPolarizado);
			result.estandaresAltos = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.estandaresAltosValorPolarizado);
			result.responsiveness = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.responsivenessValorPolarizado);
			result.expressiveness = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.expressivenessValorPolarizado);
			result.traits = default(PersonalidadTraits);
			result.traits.perverted = InterHelper.GetParaGenesNoCentrados<Interpretacion.Capacidad>(helperPersonalidad.perverted, helperPersonalidad.middle);
			result.traits.honest = InterHelper.GetParaGenesNoCentrados<Interpretacion.Capacidad>(helperPersonalidad.honest, helperPersonalidad.middle);
			result.traits.exhibitionist = InterHelper.GetParaGenesNoCentrados<Interpretacion.Capacidad>(helperPersonalidad.exhibitionist, helperPersonalidad.middle);
			result.traits.extroverted = InterHelper.GetParaGenesNoCentrados<Interpretacion.Capacidad>(helperPersonalidad.extroverted, helperPersonalidad.middle);
			result.traits.optimistic = InterHelper.GetParaGenesNoCentrados<Interpretacion.Capacidad>(helperPersonalidad.optimistic, helperPersonalidad.middle);
			result.traits.respectful = InterHelper.GetParaGenesNoCentrados<Interpretacion.Capacidad>(helperPersonalidad.respectful, helperPersonalidad.middle);
			result.traits.shy = InterHelper.GetParaGenesNoCentrados<Interpretacion.Capacidad>(helperPersonalidad.shy, helperPersonalidad.middle);
			result.traits.rude = InterHelper.GetParaGenesNoCentrados<Interpretacion.Capacidad>(helperPersonalidad.dominant, helperPersonalidad.middle);
			result.traits.masochist = InterHelper.GetParaGenesNoCentrados<Interpretacion.Capacidad>(helperPersonalidad.masoquista, helperPersonalidad.middle);
			result.traits.submissive = InterHelper.GetParaGenesNoCentrados<Interpretacion.Capacidad>(helperPersonalidad.submissive, helperPersonalidad.middle);
			result.traits.passive = InterHelper.GetParaGenesNoCentrados<Interpretacion.Capacidad>(helperPersonalidad.hybristophilia, helperPersonalidad.middle);
			return result;
		}

		private static T_Enum GetGain<T_Enum>(float defaultVal, float currentVal) where T_Enum : Enum
		{
			float offset = ((defaultVal == 0f) ? 1E+13f : (currentVal / defaultVal));
			return InterHelper.GetParaGenesPorValor<T_Enum>(GetValueConOffsetCentrado(offset));
		}

		private static int GetValueConOffsetCentrado(float offset)
		{
			if (offset >= 3f)
			{
				return 2;
			}
			if (offset >= 1.5f)
			{
				return 1;
			}
			if (offset >= 0.6666f)
			{
				return 0;
			}
			if (offset >= 0.3333f)
			{
				return -1;
			}
			return -2;
		}
	}
}
