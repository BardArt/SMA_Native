using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders
{
	public sealed class AlteracionesDePrivacidadVisualGrupoDeParteEstimulada : AlteracionesDeGrupoQueCompartenValores
	{
		public const string nombrePrefijo = "Personalidad_Grupo_Privacidad_Visual_ParteEstimulada_";

		public static readonly DiccionaryEnum<ParteDelCuerpoHumano, string> nombresDeAlteradores;

		unsafe static AlteracionesDePrivacidadVisualGrupoDeParteEstimulada()
		{
			nombresDeAlteradores = new DiccionaryEnum<ParteDelCuerpoHumano, string>((ParteDelCuerpoHumano r) => (int)r);
			foreach (int item in typeof(ParteDelCuerpoHumano).GetEnumValoresInt())
			{
				nombresDeAlteradores.Add((ParteDelCuerpoHumano)item, "Personalidad_Grupo_Privacidad_Visual_ParteEstimulada_" + *(ParteDelCuerpoHumano*)(&item));
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorDeGrupoQueCompartenValores> resultado)
		{
			foreach (ParteDelCuerpoHumano parte in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
			{
				Func<GrupoQueCompartenValores> enumGetter = () => m_Personalidad.GetGrupoDePrivadaEstimulable(parte, TipoDeEstimulo.visual);
				Action<GrupoQueCompartenValores> enumSetter = delegate(GrupoQueCompartenValores s)
				{
					m_Personalidad.SetGrupoDePrivadaEstimulable(s, parte, TipoDeEstimulo.visual);
				};
				AlteradorDeGrupoQueCompartenValores item = new AlteradorDeGrupoQueCompartenValores(nombresDeAlteradores[parte], this, enumGetter, enumSetter);
				resultado.Add(item);
			}
		}
	}
}
