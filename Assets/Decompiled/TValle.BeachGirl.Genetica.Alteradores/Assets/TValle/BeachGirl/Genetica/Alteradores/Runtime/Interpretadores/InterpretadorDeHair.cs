using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class InterpretadorDeHair
	{
		public static InterpretacionDeHair Interpretar(IInterpretadorHelperConAlteradoresDeApariencia helper, IHairInterpretadorHelper hairHelper)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			if (hairHelper == null)
			{
				throw new ArgumentNullException("hairHelper", "hairHelper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			return new InterpretacionDeHair
			{
				length = InterHelper.GetParaGenesDefault<Interpretacion.Length>(Mathf.Lerp(hairHelper.currentLengthWeigth * 0.333f, hairHelper.currentLengthWeigth, InterHelper.GetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Encojedor_CerdasDeCabello, 0))),
				volume = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_CerdasDeCabello, 0)),
				curls = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradoresD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_RisosDeCabello, DiccionarioDeNombresDeAlteradoresFemeninos.Incrementador_FrequenciaRisosDeCabello, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_AxisDeRisosDeCabello, 0, 0, 0)),
				color = InterHelper.InterpretarColor(hairHelper.colorSinModificaciones)
			};
		}

		public static void InterpretarInverse(IInterpretadorHelperConAlteradoresDeApariencia helper, InterpretacionDeHair interpretacion, out bool styloEsLargo, out Color colorDeCabello)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			float paraGenesDefault_Inverse = InterHelper.GetParaGenesDefault_Inverse(interpretacion.length);
			styloEsLargo = paraGenesDefault_Inverse > 0.5f;
			InterHelper.SetModDeAlteradorD(value: styloEsLargo ? Mathf.InverseLerp(0.5f, 1f, paraGenesDefault_Inverse) : Mathf.InverseLerp(0f, 0.5f, paraGenesDefault_Inverse), preparedAlteradoresDicc: preparedAlteradoresAparienciaDicc, alteradorName: DiccionarioDeNombresDeAlteradoresFemeninos.Encojedor_CerdasDeCabello, index: 0);
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_CerdasDeCabello, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.volume));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_RisosDeCabello, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.curls));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Incrementador_FrequenciaRisosDeCabello, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.curls));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_AxisDeRisosDeCabello, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.curls));
			colorDeCabello = InterHelper.InterpretarColor_Inverse(interpretacion.color);
		}
	}
}
