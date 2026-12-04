using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class InterpretadorDeBodySkin
	{
		public static InterpretacionDeBodySkin Interpretar(IInterpretadorHelperConAlteradoresDeApariencia helper, IBodySkinRangesParaInterpretadores rangosDefaults, IBodySkinRangesParaInterpretadores rangosHelper, IBodySkinInterpretadorHelper bodySkinHelper)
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
			if (bodySkinHelper == null)
			{
				throw new ArgumentNullException("bodySkinHelper", "bodySkinHelper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			return new InterpretacionDeBodySkin
			{
				skinTone = InterpretarTonoPiel(preparedAlteradoresAparienciaDicc),
				tanLines = InterHelper.GetParaGenesNoCentrados<Interpretacion.Capacidad>(bodySkinHelper.currentSkinTanWeigth, 0.333f),
				uniformity = InterHelper.GetParaGenesNoCentrados<Interpretacion.Capacidad>(bodySkinHelper.currentSkinUniformity, 0.333f),
				fingerNailColor = InterHelper.InterpretarColor(bodySkinHelper.fingerNailsSinModificaciones),
				toeNailColor = InterHelper.InterpretarColor(bodySkinHelper.toeNailsSinModificaciones),
				difficulty = InterHelper.InterpretarDificultad(rangosDefaults, rangosHelper)
			};
		}

		public static void InterpretarInverse(IInterpretadorHelperConAlteradoresDeApariencia helper, InterpretacionDeBodySkin interpretacion, out Color fingerNailColor, out Color toeNailColor, out float tanLinesWeigth, out float uniformityWeigth)
		{
			if (helper == null)
			{
				throw new ArgumentNullException("helper", "helper null reference.");
			}
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresAparienciaDicc = helper.GetPreparedAlteradoresAparienciaDicc();
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_MainPiel, 0, InterpretarTonoPielInverse_Hue(interpretacion.skinTone));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_MainPiel, 1, InterpretarTonoPielInverse_Saturation(interpretacion.skinTone));
			InterHelper.SetModDeAlteradorD(preparedAlteradoresAparienciaDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_MainPiel, 2, InterpretarTonoPielInverse_Brightness(interpretacion.skinTone));
			fingerNailColor = InterHelper.InterpretarColor_Inverse(interpretacion.fingerNailColor);
			toeNailColor = InterHelper.InterpretarColor_Inverse(interpretacion.toeNailColor);
			tanLinesWeigth = InterHelper.GetParaGenesDefault_Inverse(interpretacion.tanLines);
			uniformityWeigth = InterHelper.GetParaGenesDefault_Inverse(interpretacion.uniformity);
		}

		private static float InterpretarTonoPielInverse_Brightness(Interpretacion.SkinTone tono)
		{
			return tono switch
			{
				Interpretacion.SkinTone.lightPale => 0.925f, 
				Interpretacion.SkinTone.pale => 0.775f, 
				Interpretacion.SkinTone.olive => 0.775f, 
				Interpretacion.SkinTone.reddish => 0.775f, 
				Interpretacion.SkinTone.paleDark => 0.6f, 
				Interpretacion.SkinTone.brown => 0.41500002f, 
				Interpretacion.SkinTone.darkReddish => 0.41500002f, 
				Interpretacion.SkinTone.lightBlack => 0.41500002f, 
				Interpretacion.SkinTone.black => 0.165f, 
				_ => throw new ArgumentOutOfRangeException(tono.ToString()), 
			};
		}

		private static float InterpretarTonoPielInverse_Saturation(Interpretacion.SkinTone tono)
		{
			return tono switch
			{
				Interpretacion.SkinTone.lightPale => 0.125f, 
				Interpretacion.SkinTone.pale => 0.375f, 
				Interpretacion.SkinTone.olive => 0.625f, 
				Interpretacion.SkinTone.reddish => 0.625f, 
				Interpretacion.SkinTone.paleDark => 0.25f, 
				Interpretacion.SkinTone.brown => 0.833f, 
				Interpretacion.SkinTone.darkReddish => 0.833f, 
				Interpretacion.SkinTone.lightBlack => 0.333f, 
				Interpretacion.SkinTone.black => 0.5f, 
				_ => throw new ArgumentOutOfRangeException(tono.ToString()), 
			};
		}

		private static float InterpretarTonoPielInverse_Hue(Interpretacion.SkinTone tono)
		{
			return tono switch
			{
				Interpretacion.SkinTone.lightPale => 0.333f, 
				Interpretacion.SkinTone.pale => 0.333f, 
				Interpretacion.SkinTone.olive => 0.666f, 
				Interpretacion.SkinTone.reddish => 0.166f, 
				Interpretacion.SkinTone.paleDark => 0.333f, 
				Interpretacion.SkinTone.brown => 0.666f, 
				Interpretacion.SkinTone.darkReddish => 0.166f, 
				Interpretacion.SkinTone.lightBlack => 0.333f, 
				Interpretacion.SkinTone.black => 0.333f, 
				_ => throw new ArgumentOutOfRangeException(tono.ToString()), 
			};
		}

		private static Interpretacion.SkinTone InterpretarTonoPiel(IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc)
		{
			float modDeAlteradorD = InterHelper.GetModDeAlteradorD(preparedAlteradoresDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_MainPiel, 0);
			float modDeAlteradorD2 = InterHelper.GetModDeAlteradorD(preparedAlteradoresDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_MainPiel, 1);
			float modDeAlteradorD3 = InterHelper.GetModDeAlteradorD(preparedAlteradoresDicc, DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_MainPiel, 2);
			if (modDeAlteradorD3 >= 0.85f)
			{
				if (modDeAlteradorD2 <= 0.25f)
				{
					return Interpretacion.SkinTone.lightPale;
				}
				if (modDeAlteradorD2 <= 0.5f)
				{
					return Interpretacion.SkinTone.pale;
				}
				if (modDeAlteradorD >= 0.33f)
				{
					return Interpretacion.SkinTone.olive;
				}
				return Interpretacion.SkinTone.reddish;
			}
			if (modDeAlteradorD3 >= 0.7f)
			{
				if (modDeAlteradorD >= 0.33f)
				{
					if (modDeAlteradorD2 <= 0.25f)
					{
						return Interpretacion.SkinTone.pale;
					}
					return Interpretacion.SkinTone.olive;
				}
				if (modDeAlteradorD2 <= 0.25f)
				{
					return Interpretacion.SkinTone.pale;
				}
				return Interpretacion.SkinTone.reddish;
			}
			if (modDeAlteradorD3 >= 0.5f)
			{
				if (modDeAlteradorD >= 0.33f)
				{
					if (modDeAlteradorD2 <= 0.5f)
					{
						return Interpretacion.SkinTone.paleDark;
					}
					return Interpretacion.SkinTone.brown;
				}
				if (modDeAlteradorD2 <= 0.5f)
				{
					return Interpretacion.SkinTone.paleDark;
				}
				return Interpretacion.SkinTone.darkReddish;
			}
			if (modDeAlteradorD3 >= 0.33f)
			{
				if (modDeAlteradorD >= 0.33f)
				{
					if (modDeAlteradorD2 <= 0.66f)
					{
						return Interpretacion.SkinTone.lightBlack;
					}
					return Interpretacion.SkinTone.brown;
				}
				if (modDeAlteradorD2 <= 0.66f)
				{
					return Interpretacion.SkinTone.lightBlack;
				}
				return Interpretacion.SkinTone.darkReddish;
			}
			return Interpretacion.SkinTone.black;
		}
	}
}
