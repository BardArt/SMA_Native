using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders
{
	public sealed class AlteracionesDeErogenidadGrupoDeParteEstimulada : AlteracionesDeGrupoQueCompartenValores
	{
		public const string nombrePrefijo = "Personalidad_Grupo_Erogenidad_ParteEstimulada_";

		public static readonly DiccionaryEnum<ParteDelCuerpoHumano, string> nombresDeAlteradores;

		unsafe static AlteracionesDeErogenidadGrupoDeParteEstimulada()
		{
			nombresDeAlteradores = new DiccionaryEnum<ParteDelCuerpoHumano, string>((ParteDelCuerpoHumano r) => (int)r);
			foreach (int item in typeof(ParteDelCuerpoHumano).GetEnumValoresInt())
			{
				nombresDeAlteradores.Add((ParteDelCuerpoHumano)item, "Personalidad_Grupo_Erogenidad_ParteEstimulada_" + *(ParteDelCuerpoHumano*)(&item));
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorDeGrupoQueCompartenValores> resultado)
		{
			foreach (int parte in typeof(ParteDelCuerpoHumano).GetEnumValoresInt())
			{
				Func<GrupoQueCompartenValores> enumGetter = () => m_Personalidad.GetGrupoDeErogenaEstimulable((ParteDelCuerpoHumano)parte, TipoDeEstimulo.tactil);
				Action<GrupoQueCompartenValores> enumSetter = delegate(GrupoQueCompartenValores s)
				{
					m_Personalidad.SetGrupoDeErogenaEstimulable(s, (ParteDelCuerpoHumano)parte, TipoDeEstimulo.tactil);
				};
				AlteradorDeGrupoQueCompartenValores item = new AlteradorDeGrupoQueCompartenValores(nombresDeAlteradores[(ParteDelCuerpoHumano)parte], this, enumGetter, enumSetter);
				resultado.Add(item);
			}
		}
	}
}
