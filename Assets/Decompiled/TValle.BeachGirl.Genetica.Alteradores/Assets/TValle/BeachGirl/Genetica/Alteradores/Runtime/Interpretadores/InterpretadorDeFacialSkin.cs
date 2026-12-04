using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class InterpretadorDeFacialSkin
	{
		public static InterpretacionDeFacialSkin Interpretar(IInterpretadorHelperConAlteradoresDeApariencia helper, IFacialSkinRangesParaInterpretadores rangosDefaults, IFacialSkinRangesParaInterpretadores rangosHelper, IFacialSkinInterpretadorHelper facialSkinHelper)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			if (rangosHelper == null)
			{
				throw new ArgumentNullException("rangosHelper", "rangosHelper null reference.");
			}
			if (rangosDefaults == null)
			{
				throw new ArgumentNullException("rangosDefaults", "rangosDefaults null reference.");
			}
			if (rangosHelper == rangosDefaults)
			{
				throw new InvalidOperationException();
			}
			if (facialSkinHelper == null)
			{
				throw new ArgumentNullException("facialSkinHelper", "facialSkinHelper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			InterpretacionDeFacialSkin result = default(InterpretacionDeFacialSkin);
			float geneWeigth = InterHelper.GetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Textureador_HeadDecalsAlpha, 0).InPow(2f);
			result.makeUpOnCheeks = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(facialSkinHelper.currentCheeksMakeUpWeigth);
			result.makeUpEyeshadow = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(facialSkinHelper.currentEyeShadowWeigth);
			result.makeUpMaxAmount = InterHelper.GetParaGenesDefault<Interpretacion.CantidadNoContable>(geneWeigth);
			result.difficulty = InterHelper.InterpretarDificultad(rangosDefaults, rangosHelper);
			return result;
		}

		public static void InterpretarInverse(IInterpretadorHelperConAlteradoresDeApariencia helper, InterpretacionDeFacialSkin interpretacion, out float cheeksMakeUpWeigth, out float eyesShadowMakeUpWeigth)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			cheeksMakeUpWeigth = InterHelper.GetParaGenesDefault_Inverse(interpretacion.makeUpOnCheeks);
			eyesShadowMakeUpWeigth = InterHelper.GetParaGenesDefault_Inverse(interpretacion.makeUpEyeshadow);
			InterHelper.SetModDeAlteradorD(value: InterHelper.GetParaGenesDefault_Inverse(interpretacion.makeUpMaxAmount), preparedAlteradoresDicc: preparedAlteradoresAparienciaDicc, alteradorName: DiccionarioDeNombresDeAlteradoresFemeninos.Textureador_HeadDecalsAlpha, index: 0);
		}
	}
}
