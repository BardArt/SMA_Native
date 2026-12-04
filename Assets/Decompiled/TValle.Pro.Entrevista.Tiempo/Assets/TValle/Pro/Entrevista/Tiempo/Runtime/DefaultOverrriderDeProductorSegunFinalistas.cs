using System;
using Assets.Base.Genetica.Runtime;
using Assets.Base.Genetica.Runtime.NPCs;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Tiempo.Runtime
{
	public class DefaultOverrriderDeProductorSegunFinalistas : CustomMonobehaviour, ISujetoNpcProductorDefaultOverrider, ISujetoProductorDefaultOverrider
	{
		private T getDefault<T>(string piscinaID) where T : class
		{
			Type typeFromHandle = typeof(T);
			if (!MapaSingleton<SujetoMapasFemeninosDefectoGetter>.Existe)
			{
				Debug.LogWarning("No se puede sobreescribir default de " + typeof(T).Name + ". " + typeof(SujetoMapasFemeninosDefectoGetter)?.ToString() + " singleton no existe", this);
				return null;
			}
			if (typeof(SujetoIdentificableNpcAlteradoresFemeninos).IsAssignableFrom(typeFromHandle))
			{
				return MapaSingleton<SujetoMapasFemeninosDefectoGetter>.instance.Random() as T;
			}
			if (typeof(SujetoIdentificableAlteradoresAparienciaFemeninos).IsAssignableFrom(typeFromHandle))
			{
				return MapaSingleton<SujetoMapasFemeninosDefectoGetter>.instance.Random().aparienciaFisicaMapa as T;
			}
			if (typeof(SujetoIdentificableAlteradoresPersonalidadFemeninos).IsAssignableFrom(typeFromHandle))
			{
				return MapaSingleton<SujetoMapasFemeninosDefectoGetter>.instance.Random().personalidadMapa as T;
			}
			throw new ArgumentOutOfRangeException("No es compatible con typo: " + typeFromHandle.Name);
		}

		T ISujetoNpcProductorDefaultOverrider.GetDefault<T>(string piscinaID)
		{
			return getDefault<T>(piscinaID);
		}

		T ISujetoProductorDefaultOverrider.GetDefault<T>(string piscinaID)
		{
			return getDefault<T>(piscinaID);
		}
	}
}
