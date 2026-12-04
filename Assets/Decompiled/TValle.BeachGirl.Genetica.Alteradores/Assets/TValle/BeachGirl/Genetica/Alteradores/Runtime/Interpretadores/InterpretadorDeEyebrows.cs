using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class InterpretadorDeEyebrows
	{
		public static InterpretacionDeEyebrows Interpretar(IInterpretadorHelperConAlteradoresDeApariencia helper, ICejasInterpretadorHelper cejasHelper)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			if (cejasHelper == null)
			{
				throw new ArgumentNullException("cejasHelper", "cejasHelper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			return new InterpretacionDeEyebrows
			{
				height = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Brow_Lower, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ceja_L, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ceja_R, 0, 1, 1, inverted1: true)),
				distance = InterHelper.GetParaGenesDefault<Interpretacion.Distance>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Brow_Near_Brown, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ceja_L, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ceja_R, 0, 0, 0, inverted1: true)),
				thickness = InterHelper.GetParaGenesDefault<Interpretacion.Thickness>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ceja_L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ceja_R, 1, 1)),
				length = InterHelper.GetParaGenesDefault<Interpretacion.Length>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ceja_L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ceja_R, 0, 0)),
				ridgeSize = InterHelper.GetParaGenesDefault<Interpretacion.Size>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Brow_Width, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Brown_Depth, 0, 0)),
				angle = InterHelper.GetParaGenesDefault<Interpretacion.AngleDirection>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Brown_Angle, 0)),
				color = InterHelper.InterpretarColorAlpha(cejasHelper.colorDeCejasSinModificaciones)
			};
		}

		public static void InterpretarInverse(IInterpretadorHelperConAlteradoresDeApariencia helper, InterpretacionDeEyebrows interpretacion, out Color colorDeCejas)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Brow_Lower, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.height), inverted: true);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ceja_L, 1, InterHelper.GetParaGenesDefault_Inverse(interpretacion.height));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ceja_R, 1, InterHelper.GetParaGenesDefault_Inverse(interpretacion.height));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Brow_Near_Brown, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.distance), inverted: true);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ceja_L, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.distance));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ceja_R, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.distance));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ceja_L, 1, InterHelper.GetParaGenesDefault_Inverse(interpretacion.thickness));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ceja_R, 1, InterHelper.GetParaGenesDefault_Inverse(interpretacion.thickness));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ceja_L, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.length));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ceja_R, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.length));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Brow_Width, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.ridgeSize));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Brown_Depth, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.ridgeSize));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Brown_Angle, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.angle));
			colorDeCejas = InterHelper.InterpretarColorAlpha_Inverse(interpretacion.color);
		}
	}
}
