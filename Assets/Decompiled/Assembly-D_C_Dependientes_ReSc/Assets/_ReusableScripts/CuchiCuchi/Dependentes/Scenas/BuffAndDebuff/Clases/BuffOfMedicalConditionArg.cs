using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOfMedicalConditionArg : DisplayableArgumentoDeEfecto<BuffOfMedicalConditionArg>
	{
		public const float yearsToMaxSickness = 0.5f;

		public const float weeksToMinSickness = 1f;

		public string alteratorName;

		public UDateTime fechaDeContagio;

		public float contagioRate = 1f;

		public UDateTime fechaDeTratamientoStart = DateTime.MinValue;

		public UDateTime fechaDeTratamientoEnd = DateTime.MinValue;

		public float tratamientoRate = 1f;

		public float tratamientoEfectividad = 1f;

		public float maxPainGain = 3f;

		public float maxPainIncreaseV2 = 0.5f;

		public float maxPainExpandV2 = 1.1f;

		public GenericDataOfInteractionMultArg[] painData = Array.Empty<GenericDataOfInteractionMultArg>();

		public bool esModelo;

		public bool esSecretaria;

		public bool esAsistente;

		public bool esMedicalJob;

		public float lastSicknessLvl;

		public override DisplayableBuffCategory displayableBuffType => DisplayableBuffCategory.other;

		public bool EstaEnferma()
		{
			return lastSicknessLvl > 0f;
		}

		public bool IsFlaggedTratamientoComenzo()
		{
			DateTime now = Singleton<TiempoDeJuego>.instance.now;
			if (now >= fechaDeTratamientoStart)
			{
				return now <= fechaDeTratamientoEnd;
			}
			return false;
		}

		public void ReforzarTratamiento(float TratamientoEfectividad)
		{
			tratamientoEfectividad += TratamientoEfectividad;
			tratamientoEfectividad = Mathf.Clamp01(tratamientoEfectividad);
		}

		public void FlagTratamientoComenzo(float TratamientoEfectividad = 1f, float TratamientoRate = 1f)
		{
			tratamientoRate = TratamientoRate;
			tratamientoEfectividad = TratamientoEfectividad;
			DateTime now = Singleton<TiempoDeJuego>.instance.now;
			fechaDeTratamientoStart = now;
			DateTime dateTime = now;
			dateTime = dateTime.AddDays(1f * TratamientoRate * 7f);
			fechaDeTratamientoEnd = (fechaDeContagio = dateTime);
		}

		protected override string GenerateNonLocalizedText(DisplayableBuff buff)
		{
			if (DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninos>.memberDeNombre.TryGetValue(alteratorName, out var value))
			{
				return TextoLocalizadoAttribute.Localizado(value, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura) + " " + lastSicknessLvl.ToString("P0");
			}
			return "Known".GetLocalizedText() + " " + lastSicknessLvl.ToString("P0");
		}
	}
}
