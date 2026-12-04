using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class InterpretadorDePubicHair
	{
		public static InterpretacionDePubicHair Interpretar(IInterpretadorHelperConAlteradoresDeApariencia helper, IPubicHairInterpretadorHelper hairHelper)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			if (hairHelper == null)
			{
				throw new ArgumentNullException("hairHelper", "hairHelper null reference.");
			}
			return new InterpretacionDePubicHair
			{
				density = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(hairHelper.currentDensity),
				color = InterHelper.InterpretarColor(hairHelper.colorSinModificaciones)
			};
		}

		public static void InterpretarInverse(IInterpretadorHelperConAlteradoresDeApariencia helper, Func<float, int> DensidadAIndexDeTexturaDePubes, InterpretacionDePubicHair interpretacion, out Color colorDeCabello)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			float paraGenesDefault_Inverse = InterHelper.GetParaGenesDefault_Inverse(interpretacion.density);
			InterHelper.SetIndexToAlteradorDeIndex(index: DensidadAIndexDeTexturaDePubes(paraGenesDefault_Inverse), preparedAlteradoresDicc: preparedAlteradoresAparienciaDicc, alteradorName: DiccionarioDeNombresDeAlteradoresFemeninos.Textureador_Pubes, indexDeModificador: 0);
			colorDeCabello = InterHelper.InterpretarColor_Inverse(interpretacion.color);
		}
	}
}
