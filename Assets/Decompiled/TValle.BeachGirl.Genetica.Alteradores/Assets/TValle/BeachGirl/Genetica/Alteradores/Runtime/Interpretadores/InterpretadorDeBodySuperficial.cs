using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class InterpretadorDeBodySuperficial
	{
		public const float estaturaDeMeshValorGlobalDefectoEnMetros = 1.816f;

		public const float estaturaParaSerAlta = 1.75f;

		public const float piernasAnchoMiddleWeigth = 0.35f;

		public const float calfAnchoMiddleWeigth = 0.45f;

		public const float brazosAnchoMiddleWeigth = 0.35f;

		public const float antebrazosAnchoMiddleWeigth = 0.4f;

		public const float estaturaMiddleWeigth = 0.4f;

		public const float bodyFatAmountMiddle = 0.5f;

		public static InterpretacionDeBodySuperficial Interpretar(IBodySuperficialInterpretadorHelper helper)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			float worldSpaceEstatura = helper.GetWorldSpaceEstatura();
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			return new InterpretacionDeBodySuperficial
			{
				altura = GetEstatura(worldSpaceEstatura),
				bodyfat = InterHelper.GetParaGenesNoCentrados<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BODY_fat, 0), 0.5f),
				ribcageThickness = InterHelper.GetParaGenesDefault<Interpretacion.Thickness>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Spine02, 0)),
				headsize = InterHelper.GetParaGenesDefault<Interpretacion.Size>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Cabeza, 0)),
				neckThickness = InterHelper.GetParaGenesDefault<Interpretacion.Thickness>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Cuello, 0)),
				neckLength = InterHelper.GetParaGenesDefault<Interpretacion.Length>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Cuello, 0)),
				armsThickness = InterHelper.GetParaGenesNoCentrados<Interpretacion.Thickness>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_BrazoSuperior_L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_BrazoSuperior_R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_BrazoInferior_L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_BrazoInferior_R, 0, 0, 0, 0), 0.35f),
				forearmsThickness = InterHelper.GetParaGenesNoCentrados<Interpretacion.Thickness>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_AnteBrazoSuperior_L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_AnteBrazoSuperior_R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_AnteBrazoInferior_L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_AnteBrazoInferior_R, 0, 0, 0, 0), 0.4f),
				handsSize = InterHelper.GetParaGenesDefault<Interpretacion.Size>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Mano_L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Mano_R, 0, 0)),
				cinturaThickness = InterHelper.GetParaGenesDefault<Interpretacion.Thickness>(InterHelper.GetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Spine01, 0)),
				caderaThickness = InterHelper.GetParaGenesDefault<Interpretacion.Thickness>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PelvisLat_L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PelvisLat_R, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_PelvisLat_L, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_PelvisLat_R, 0, 0, 0, 0)),
				caderaAltura = InterHelper.GetParaGenesDefault<Interpretacion.Capacidad>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_PelvisLat_L, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_PelvisLat_R, 2, 2, inverted1: true, inverted2: true)),
				thighgap = InterHelper.GetParaGenesDefault<Interpretacion.Size>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_DePivotDePiernas_L, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_DePivotDePiernas_R, 0, 0)),
				thighThickness = InterHelper.GetParaGenesNoCentrados<Interpretacion.Thickness>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaSuperior_L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaSuperior_R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaInferior_L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaInferior_R, 0, 0, 0, 0), 0.35f),
				calfThickness = InterHelper.GetParaGenesNoCentrados<Interpretacion.Thickness>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_CanillaSuperior_L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_CanillaSuperior_R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_CanillaInferior_L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_CanillaInferior_R, 0, 0, 0, 0), 0.45f),
				feetSize = InterHelper.GetParaGenesDefault<Interpretacion.Size>(InterHelper.GetModDeAlteradores(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Pie_L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Pie_R, 0, 0))
			};
		}

		public static void InterpretarInverse(IInterpretadorHelperConAlteradoresDeApariencia helper, InterpretacionDeBodySuperficial interpretacion)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scala_Puppet, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.altura, 0.4f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_BODY_fat, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.bodyfat, 0.5f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Spine02, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.ribcageThickness));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Cabeza, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.headsize));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Cuello, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.neckThickness));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Cuello, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.neckLength));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_BrazoSuperior_L, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.armsThickness, 0.35f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_BrazoSuperior_R, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.armsThickness, 0.35f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_BrazoInferior_L, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.armsThickness, 0.35f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_BrazoInferior_R, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.armsThickness, 0.35f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_AnteBrazoSuperior_L, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.forearmsThickness, 0.4f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_AnteBrazoSuperior_R, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.forearmsThickness, 0.4f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_AnteBrazoInferior_L, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.forearmsThickness, 0.4f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_AnteBrazoInferior_R, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.forearmsThickness, 0.4f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Mano_L, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.handsSize));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Mano_R, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.handsSize));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Spine01, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.cinturaThickness));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PelvisLat_L, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.caderaThickness));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PelvisLat_R, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.caderaThickness));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_PelvisLat_L, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.caderaThickness));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_PelvisLat_R, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.caderaThickness));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_PelvisLat_L, 2, InterHelper.GetParaGenesDefault_Inverse(interpretacion.caderaAltura), inverted: true);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_PelvisLat_R, 2, InterHelper.GetParaGenesDefault_Inverse(interpretacion.caderaAltura), inverted: true);
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_DePivotDePiernas_L, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.thighgap));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_DePivotDePiernas_R, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.thighgap));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaSuperior_L, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.thighThickness, 0.35f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaSuperior_R, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.thighThickness, 0.35f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaInferior_L, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.thighThickness, 0.35f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_PiernaInferior_R, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.thighThickness, 0.35f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_CanillaSuperior_L, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.calfThickness, 0.45f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_CanillaSuperior_R, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.calfThickness, 0.45f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_CanillaInferior_L, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.calfThickness, 0.45f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_CanillaInferior_R, 0, InterHelper.GetParaGenesNoCentrados_Inverse(interpretacion.calfThickness, 0.45f));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Pie_L, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.feetSize));
			InterHelper.SetModDeAlteradorND(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Pie_R, 0, InterHelper.GetParaGenesDefault_Inverse(interpretacion.feetSize));
		}

		private static Interpretacion.Height GetEstatura(float worldSpaceEstatura)
		{
			if (worldSpaceEstatura >= 1.9250001f)
			{
				return Interpretacion.Height.veryTall;
			}
			if (worldSpaceEstatura >= 1.75f)
			{
				return Interpretacion.Height.tall;
			}
			if (worldSpaceEstatura >= 1.590909f)
			{
				return Interpretacion.Height.normal;
			}
			if (worldSpaceEstatura >= 1.446281f)
			{
				return Interpretacion.Height.@short;
			}
			return Interpretacion.Height.veryShort;
		}

		[Obsolete("No funciona bien", true)]
		private static float GetEstaturaInverseMod(Interpretacion.Height feight)
		{
			return feight switch
			{
				Interpretacion.Height.veryShort => 0.3305785f, 
				Interpretacion.Height.@short => 0.36363637f, 
				Interpretacion.Height.normal => 0.4f, 
				Interpretacion.Height.tall => 0.5f, 
				Interpretacion.Height.veryTall => 0.75f, 
				_ => throw new ArgumentOutOfRangeException(feight.ToString()), 
			};
		}

		private static float GetEstaturaInverseCM(Interpretacion.Height feight)
		{
			return feight switch
			{
				Interpretacion.Height.veryShort => 1.3910794f, 
				Interpretacion.Height.@short => 1.518595f, 
				Interpretacion.Height.normal => 91.59546f, 
				Interpretacion.Height.tall => 181.6f, 
				Interpretacion.Height.veryTall => 2.02125f, 
				_ => throw new ArgumentOutOfRangeException(feight.ToString()), 
			};
		}
	}
}
