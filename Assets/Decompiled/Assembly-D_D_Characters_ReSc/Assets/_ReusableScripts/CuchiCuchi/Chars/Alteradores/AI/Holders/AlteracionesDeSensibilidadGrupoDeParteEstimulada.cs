using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders
{
	public sealed class AlteracionesDeSensibilidadGrupoDeParteEstimulada : AlteracionesDeGrupoQueCompartenValores
	{
		public const string nombrePrefijo = "Personalidad_Grupo_Sensibilidad_ParteEstimulada_";

		public static readonly DiccionaryEnum<ParteDelCuerpoHumano, string> nombresDeAlteradores;

		unsafe static AlteracionesDeSensibilidadGrupoDeParteEstimulada()
		{
			nombresDeAlteradores = new DiccionaryEnum<ParteDelCuerpoHumano, string>((ParteDelCuerpoHumano r) => (int)r);
			foreach (int item in typeof(ParteDelCuerpoHumano).GetEnumValoresInt())
			{
				nombresDeAlteradores.Add((ParteDelCuerpoHumano)item, "Personalidad_Grupo_Sensibilidad_ParteEstimulada_" + *(ParteDelCuerpoHumano*)(&item));
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorDeGrupoQueCompartenValores> resultado)
		{
			foreach (ParteDelCuerpoHumano parte in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
			{
				Func<GrupoQueCompartenValores> enumGetter = () => m_Personalidad.GetGrupoDeSensibilidadEstimulable(parte, TipoDeEstimulo.tactil);
				Action<GrupoQueCompartenValores> enumSetter = delegate(GrupoQueCompartenValores s)
				{
					m_Personalidad.SetGrupoDeSensibilidadEstimulable(s, parte, TipoDeEstimulo.tactil);
				};
				AlteradorDeGrupoQueCompartenValores item = new AlteradorDeGrupoQueCompartenValores(nombresDeAlteradores[parte], this, enumGetter, enumSetter);
				resultado.Add(item);
			}
		}
	}
}
