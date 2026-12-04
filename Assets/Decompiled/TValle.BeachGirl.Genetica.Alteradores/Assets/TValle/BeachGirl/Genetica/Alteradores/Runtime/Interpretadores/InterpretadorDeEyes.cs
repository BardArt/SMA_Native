using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class InterpretadorDeEyes
	{
		public static InterpretacionDeEyes Interpretar(IInterpretadorHelperConAlteradoresDeApariencia helper, IEyesInterpretadorHelper eyesHelper)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			if (eyesHelper == null)
			{
				throw new ArgumentNullException("eyesHelper", "eyesHelper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			return new InterpretacionDeEyes
			{
				height = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_L, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_R, 1, 1)),
				distance = InterHelper.GetParaGenesDefault<Interpretacion.Distance>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_L, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_R, 0, 0, inverted1: true, inverted2: true)),
				depth = InterHelper.GetParaGenesDefault<Interpretacion.Depth>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_L, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_R, 2, 2, inverted1: true, inverted2: true)),
				size = InterHelper.GetParaGenesDefault<Interpretacion.Size>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ojo_L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ojo_R, 0, 0)),
				amplitude = InterHelper.GetParaGenesDefault<Interpretacion.Amplitude>(InterHelper.GetModDeSlider(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Round, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Thin, 0, 0)),
				angle = InterHelper.GetParaGenesDefault<Interpretacion.AngleDirection>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Height_Inner, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Height_Outer, 0, 0, inverted1: true, inverted2: true)),
				irisSize = InterHelper.GetParaGenesDefault<Interpretacion.Size>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Iris_L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Iris_R, 0, 0, inverted1: true, inverted2: true)),
				irisColor = InterHelper.InterpretarColor(eyesHelper.irisColorLSinModificaciones, eyesHelper.irisColorRSinModificaciones),
				eyelidHeavy = InterHelper.GetParaGenesDefault<Interpretacion.CantidadNoContable>(InterHelper.GetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Heavy, 0)),
				eyelidDistance = InterHelper.GetParaGenesDefault<Interpretacion.Distance>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Double_eyelid_type, 0)),
				eyelidDepth = InterHelper.GetParaGenesDefault<Interpretacion.Depth>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Inner_Depth, 0)),
				upperEyelidSmooth = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Smooth, 0)),
				upperEyelidHeight = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Upper_Height, 0)),
				eyelidTopFlat = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Top_Flat, 0)),
				eyelidTopInHeight = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Top_In_Height, 0)),
				lowerEyelidHeight = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Lower_Height, 0, inverted: true)),
				eyelidBottomDefine = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Bottom_Define, 0)),
				eyelidBottomOutHeight = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Bottom_Out_Height, 0)),
				wrinkleInner = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Wrinkle_Inner, 0)),
				eyelashesLength = InterHelper.GetParaGenesDefault<Interpretacion.Length>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Lower_Eyelashes_Length, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Upper_Eyelashes_Length, 0, 0)),
				lacrimalDistance = InterHelper.GetParaGenesDefault<Interpretacion.Distance>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Almond_Inner, 0)),
				lacrimalExposure = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Lacrimals_Pinch, 0, inverted: true))
			};
		}

		public static void InterpretarInverse(IInterpretadorHelperConAlteradoresDeApariencia helper, InterpretacionDeEyes interpretacion, out Color irisColor)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_L, 1, InterHelper.GetParaGenesDefault_Inverse(interpretacion.height));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_R, 1, InterHelper.GetParaGenesDefault_Inverse(interpretacion.height));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_L, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.distance), inverted: true);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_R, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.distance), inverted: true);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_L, 2, InterHelper.GetParaGenesDefault_Inverse(interpretacion.depth), inverted: true);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Ojo_R, 2, InterHelper.GetParaGenesDefault_Inverse(interpretacion.depth), inverted: true);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ojo_L, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.size));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Ojo_R, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.size));
			float paraGenesDefault_Inverse = InterHelper.GetParaGenesDefault_Inverse(interpretacion.amplitude);
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Round, 0, Mathf.InverseLerp(0.5f, 1f, paraGenesDefault_Inverse));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Thin, 0, Mathf.InverseLerp(0.5f, 0f, paraGenesDefault_Inverse));
			float paraGenesDefault_Inverse2 = InterHelper.GetParaGenesDefault_Inverse(interpretacion.angle);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Height_Inner, 0, paraGenesDefault_Inverse2, inverted: true);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Height_Outer, 0, paraGenesDefault_Inverse2, inverted: true);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Iris_L, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.irisSize), inverted: true);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Iris_R, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.irisSize), inverted: true);
			irisColor = InterHelper.InterpretarColor_Inverse(interpretacion.irisColor);
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Heavy, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.eyelidHeavy));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Double_eyelid_type, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.eyelidDistance));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Inner_Depth, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.eyelidDepth));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Smooth, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.upperEyelidSmooth));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Upper_Height, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.upperEyelidHeight));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Top_Flat, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.eyelidTopFlat));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Top_In_Height, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.eyelidTopInHeight));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Lower_Height, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.lowerEyelidHeight), inverted: true);
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Bottom_Define, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.eyelidBottomDefine));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Bottom_Out_Height, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.eyelidBottomOutHeight));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Wrinkle_Inner, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.wrinkleInner));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Lower_Eyelashes_Length, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.eyelashesLength));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Upper_Eyelashes_Length, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.eyelashesLength));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Almond_Inner, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.lacrimalDistance));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Lacrimals_Pinch, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.lacrimalExposure), inverted: true);
		}
	}
}
