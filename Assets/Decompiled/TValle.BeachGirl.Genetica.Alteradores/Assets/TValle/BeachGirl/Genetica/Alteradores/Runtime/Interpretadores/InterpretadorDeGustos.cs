using System;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class InterpretadorDeGustos
	{
		public static InterpretacionDeGustos Interpretar(IInterpretadorHelperConAlteradoresDePersonalidad helper, ITraitsInterpretadorHelper helperTraits, IDeseosInterpretadorHelper deseosDefautls, IDeseosInterpretadorHelper deseosCurrent)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			if (helperTraits == null)
			{
				throw new ArgumentNullException("helperTraits", "helperTraits null reference.");
			}
			if (deseosDefautls == null)
			{
				throw new ArgumentNullException("deseosDefautls", "deseosDefautls null reference.");
			}
			if (deseosCurrent == null)
			{
				throw new ArgumentNullException("deseosCurrent", "deseosCurrent null reference.");
			}
			if (deseosDefautls == deseosCurrent)
			{
				throw new InvalidOperationException();
			}
			InterpretacionDeGustos result = default(InterpretacionDeGustos);
			if (deseosDefautls.facialInitial != 0f || deseosDefautls.crotchInitial != 0f || deseosDefautls.assInitial != 0f)
			{
				Debug.LogError("Todos los deseos iniciales deben ser 50");
			}
			if (deseosDefautls.facialGain != 1f || deseosDefautls.crotchGain != 1f || deseosDefautls.assGain != 1f)
			{
				Debug.LogError("Todos los deseos mods iniciales deben ser 1");
			}
			result.facialInitial = InterHelper.GetParaGenesDefault<Interpretacion.CantidadNoContable>(Mathf.InverseLerp(-100f, 100f, deseosCurrent.facialInitial));
			result.crotchInitial = InterHelper.GetParaGenesDefault<Interpretacion.CantidadNoContable>(Mathf.InverseLerp(-100f, 100f, deseosCurrent.crotchInitial));
			result.assInitial = InterHelper.GetParaGenesDefault<Interpretacion.CantidadNoContable>(Mathf.InverseLerp(-100f, 100f, deseosCurrent.assInitial));
			result.facialGain = GetGain<Interpretacion.Capacidad>(deseosDefautls.facialGain, deseosCurrent.facialGain);
			result.crotchGain = GetGain<Interpretacion.Capacidad>(deseosDefautls.crotchGain, deseosCurrent.crotchGain);
			result.assGain = GetGain<Interpretacion.Capacidad>(deseosDefautls.assGain, deseosCurrent.assGain);
			result.deseoByVisual = GetSensi<Interpretacion.Capacidad>(deseosDefautls.deseoByVisual, deseosCurrent.deseoByVisual);
			result.deseoByVerbal = GetSensi<Interpretacion.Capacidad>(deseosDefautls.deseoByVerbal, deseosCurrent.deseoByVerbal);
			result.deseoByTouch = GetSensi<Interpretacion.Capacidad>(deseosDefautls.deseoByTouch, deseosCurrent.deseoByTouch);
			result.deseoByExposure = GetSensi<Interpretacion.Capacidad>(deseosDefautls.deseoByExposure, deseosCurrent.deseoByExposure);
			result.deseoByCoital = GetSensi<Interpretacion.Capacidad>(deseosDefautls.deseoByCoital, deseosCurrent.deseoByCoital);
			result.deseoGainIndirecto = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.deseoGainIndirectoValorPolarizado);
			result.corruptionByDesires = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.corruptionByDesiresValorPolarizado);
			result.deseosResiliance = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.deseosResilianceValorPolarizado);
			result.dispuestaAChupar = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.dispuestaAChuparValorPolarizado);
			result.dispuestaARiding = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.dispuestaARidingValorPolarizado);
			result.dispuestaARidingAnal = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.dispuestaARidingAnalValorPolarizado);
			result.gustoPorPervertidos = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.gustoPorPervertidosValorPolarizado);
			result.gustoPorTimidos = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.gustoPorTimidosValorPolarizado);
			result.gustoPorPatanes = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.gustoPorPatanesValorPolarizado);
			result.gustoPorIntelectuales = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.gustoPorIntelectualesValorPolarizado);
			result.gustoPorConfiados = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.gustoPorConfiadosValorPolarizado);
			result.gustoPorAutistas = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.gustoPorAutistasValorPolarizado);
			result.gustoPorDinero = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.gustoPorDineroValorPolarizado);
			result.gustoPorHumildad = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.gustoPorHumildadValorPolarizado);
			result.gustoPorGordos = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.gustoPorGordosValorPolarizado);
			result.gustoPorViejos = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.gustoPorViejosValorPolarizado);
			result.gustoPorDelgados = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.gustoPorDelgadosValorPolarizado);
			result.gustoPorMusculosos = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.gustoPorMusculososValorPolarizado);
			result.gustoPorJovenes = InterHelper.GetParaGenesPorValor<Interpretacion.Capacidad>(helperTraits.gustoPorJovenesValorPolarizado);
			return result;
		}

		private static T_Enum GetSensi<T_Enum>(float defaultVal, float currentVal) where T_Enum : Enum
		{
			float offset;
			if (defaultVal != 0f)
			{
				offset = currentVal / defaultVal;
			}
			else
			{
				offset = 1E+13f;
				Debug.LogError("Default value era zero");
			}
			return InterHelper.GetParaGenesPorValor<T_Enum>(GetEnumValueParaSensi(offset));
		}

		private static int GetEnumValueParaSensi(float offset)
		{
			if (offset >= 5f)
			{
				return 2;
			}
			if (offset >= 2f)
			{
				return 1;
			}
			if (offset >= 0.5f)
			{
				return 0;
			}
			if (offset >= 0.25f)
			{
				return -1;
			}
			return -2;
		}

		private static T_Enum GetGain<T_Enum>(float defaultVal, float currentVal) where T_Enum : Enum
		{
			float offset;
			if (defaultVal != 0f)
			{
				offset = currentVal / defaultVal;
			}
			else
			{
				offset = 1E+13f;
				Debug.LogError("Default value era zero");
			}
			return InterHelper.GetParaGenesPorValor<T_Enum>(GetEnumValueParaGain(offset));
		}

		private static int GetEnumValueParaGain(float offset)
		{
			if (offset >= 10f)
			{
				return 2;
			}
			if (offset >= 3f)
			{
				return 1;
			}
			if (offset >= 0.333f)
			{
				return 0;
			}
			if (offset >= 0.1f)
			{
				return -1;
			}
			return -2;
		}
	}
}
