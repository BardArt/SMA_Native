using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders
{
	public sealed class AlteracionesDeSensibilidadGrupoDeParteEstimulante : AlteracionesDeGrupoQueCompartenValores
	{
		public const string nombrePrefijo = "Personalidad_Grupo_Sensibilidad_ParteEstimulante_";

		public static readonly DiccionaryEnum<ParteQuePuedeEstimular, string> nombresDeAlteradores;

		unsafe static AlteracionesDeSensibilidadGrupoDeParteEstimulante()
		{
			nombresDeAlteradores = new DiccionaryEnum<ParteQuePuedeEstimular, string>((ParteQuePuedeEstimular r) => (int)r);
			foreach (int item in typeof(ParteQuePuedeEstimular).GetEnumValoresInt())
			{
				nombresDeAlteradores.Add((ParteQuePuedeEstimular)item, "Personalidad_Grupo_Sensibilidad_ParteEstimulante_" + *(ParteQuePuedeEstimular*)(&item));
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorDeGrupoQueCompartenValores> resultado)
		{
			foreach (ParteQuePuedeEstimular parte in typeof(ParteQuePuedeEstimular).GetEnumValoresObject())
			{
				Func<GrupoQueCompartenValores> enumGetter = () => m_Personalidad.GetGrupoDeSensibilidadEstimulante(parte);
				Action<GrupoQueCompartenValores> enumSetter = delegate(GrupoQueCompartenValores s)
				{
					m_Personalidad.SetGrupoDeSensibilidadEstimulante(s, parte);
				};
				AlteradorDeGrupoQueCompartenValores item = new AlteradorDeGrupoQueCompartenValores(nombresDeAlteradores[parte], this, enumGetter, enumSetter);
				resultado.Add(item);
			}
		}
	}
}
