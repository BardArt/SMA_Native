using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Helpers
{
	[Serializable]
	public class NalgasSkinRangesData : SkinRangesDataBase, INalgasRangesParaInterpretadores, IRangesParaInterpretadores
	{
		protected override IReadOnlyList<ParteDelCuerpoHumano> partesDeInteraccion => ParteDelCuerpoHumanoHelper.partesDeInteraccionNalgas;
	}
}
