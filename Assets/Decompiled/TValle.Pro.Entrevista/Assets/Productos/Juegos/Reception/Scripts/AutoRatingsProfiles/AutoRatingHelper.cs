using System;
using System.Collections.Generic;
using System.Reflection;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles
{
	public static class AutoRatingHelper
	{
		private delegate object GetterHandler(ref object instance);

		[NonSerialized]
		private static bool m_autoRatingMapInit;

		[NonSerialized]
		private static Dictionary<string, AplicaAConjuntoDeFisicoAttribute> m_ruta_A_RatingNameTargetApariencia = new Dictionary<string, AplicaAConjuntoDeFisicoAttribute>();

		[NonSerialized]
		private static Dictionary<string, AplicaAConjuntoDePersonalidadAttribute> m_ruta_A_RatingNameTargetPersonalidad = new Dictionary<string, AplicaAConjuntoDePersonalidadAttribute>();

		[SerializeField]
		private static StringKeyIntValueDictionary m_RatingNameTargetApariencia_A_CantidadDeInterpretaciones = new StringKeyIntValueDictionary();

		[SerializeField]
		private static StringKeyIntValueDictionary m_RatingNameTargetPersonalidad_A_CantidadDeInterpretaciones = new StringKeyIntValueDictionary();

		[NonSerialized]
		private static HashSet<string> m_rutas;

		[NonSerialized]
		private static Dictionary<string, GetterHandler> m_ruta_A_Getter = new Dictionary<string, GetterHandler>();

		public static void Score(ref InterpretacionCompletaDeFemale profile, ref InterpretacionCompletaDeFemale interpretacion, IDictionary<string, float> aparienciaResult, IDictionary<string, float> personalidadResult)
		{
			InitMapaDeAutoRating();
			Dictionary<string, object> dictionary = new Dictionary<string, object>(m_ruta_A_Getter.Count);
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>(m_ruta_A_Getter.Count);
			object obj = profile;
			object obj2 = interpretacion;
			foreach (string ruta in m_rutas)
			{
				LoadValues(dictionary, obj, ruta, m_ruta_A_Getter);
				LoadValues(dictionary2, obj2, ruta, m_ruta_A_Getter);
			}
			Dictionary<string, float> dictionary3 = new Dictionary<string, float>(m_RatingNameTargetApariencia_A_CantidadDeInterpretaciones.Count);
			foreach (KeyValuePair<string, AplicaAConjuntoDeFisicoAttribute> ruta_A_RatingNameTargetApariencium in m_ruta_A_RatingNameTargetApariencia)
			{
				float num = ScoreEasy(dictionary[ruta_A_RatingNameTargetApariencium.Key], dictionary2[ruta_A_RatingNameTargetApariencium.Key]);
				if (!dictionary3.TryGetValue(ruta_A_RatingNameTargetApariencium.Value.para, out var value))
				{
					value = 0f;
					dictionary3.Add(ruta_A_RatingNameTargetApariencium.Value.para, value);
				}
				dictionary3[ruta_A_RatingNameTargetApariencium.Value.para] = value + num * (float)ruta_A_RatingNameTargetApariencium.Value.weigth;
			}
			Dictionary<string, float> dictionary4 = new Dictionary<string, float>(m_RatingNameTargetPersonalidad_A_CantidadDeInterpretaciones.Count);
			foreach (KeyValuePair<string, AplicaAConjuntoDePersonalidadAttribute> item in m_ruta_A_RatingNameTargetPersonalidad)
			{
				float num2 = ScoreSensible(dictionary[item.Key], dictionary2[item.Key]);
				if (!dictionary4.TryGetValue(item.Value.para, out var value2))
				{
					value2 = 0f;
					dictionary4.Add(item.Value.para, value2);
				}
				dictionary4[item.Value.para] = value2 + num2 * (float)item.Value.weigth;
			}
			foreach (KeyValuePair<string, float> item2 in dictionary3)
			{
				aparienciaResult.Add(item2.Key, item2.Value / (float)m_RatingNameTargetApariencia_A_CantidadDeInterpretaciones[item2.Key]);
			}
			foreach (KeyValuePair<string, float> item3 in dictionary4)
			{
				personalidadResult.Add(item3.Key, item3.Value / (float)m_RatingNameTargetPersonalidad_A_CantidadDeInterpretaciones[item3.Key]);
			}
		}

		private static int DiferenciaV2(object profile, object interpretacion)
		{
			int num = Convert.ToInt32(profile);
			int num2 = Convert.ToInt32(interpretacion);
			Mathf.Abs(num);
			Mathf.Abs(num2);
			return Mathf.Abs(num - num2);
		}

		private static int Diferencia(object profile, object interpretacion, out bool overflow)
		{
			int num = Convert.ToInt32(profile);
			int num2 = Convert.ToInt32(interpretacion);
			int num3 = Mathf.Abs(num);
			int num4 = Mathf.Abs(num2);
			int result = Mathf.Abs(num - num2);
			overflow = num3 > num4;
			return result;
		}

		private static float ScoreSensible(object profile, object interpretacion)
		{
			if (profile.GetType() == typeof(Interpretacion.SkinTone))
			{
				return ScoreSkinTone(profile, interpretacion);
			}
			bool overflow;
			switch (Diferencia(profile, interpretacion, out overflow))
			{
			case 0:
				return 1f;
			case 1:
				if (overflow)
				{
					return 0.11f;
				}
				return 0.1f;
			default:
				return 0f;
			}
		}

		private static float ScoreEasy(object profile, object interpretacion)
		{
			if (profile.GetType() == typeof(Interpretacion.SkinTone))
			{
				return ScoreSkinTone(profile, interpretacion);
			}
			return DiferenciaV2(profile, interpretacion) switch
			{
				0 => 1f, 
				1 => 0.5f, 
				2 => 0.25f, 
				3 => 0.125f, 
				_ => 0f, 
			};
		}

		private static float ScoreSkinTone(object profile, object interpretacion)
		{
			return DiferenciaV2(profile, interpretacion) switch
			{
				0 => 1f, 
				1 => 0.75f, 
				2 => 0.5f, 
				3 => 0.25f, 
				_ => 0f, 
			};
		}

		private static void LoadValues(Dictionary<string, object> ruta_a_valores, object obj, string ruta, Dictionary<string, GetterHandler> ruta_A_Getter)
		{
			string[] array = ruta.Split('.');
			string text = string.Empty;
			for (int i = 0; i < array.Length; i++)
			{
				if (i != 0)
				{
					text += ".";
				}
				text += array[i];
				obj = ruta_a_valores.GetValueNotNull(text, (string key) => ruta_A_Getter[key](ref obj));
			}
		}

		private static void InitMapaDeAutoRating()
		{
			if (m_autoRatingMapInit)
			{
				return;
			}
			m_RatingNameTargetApariencia_A_CantidadDeInterpretaciones.Clear();
			m_RatingNameTargetPersonalidad_A_CantidadDeInterpretaciones.Clear();
			try
			{
				m_ruta_A_Getter.Add("InterpretacionCompleta", delegate(ref object instance)
				{
					return instance;
				});
				AddToMapa(typeof(InterpretacionCompletaDeFemale), m_ruta_A_Getter, m_ruta_A_RatingNameTargetApariencia, m_ruta_A_RatingNameTargetPersonalidad, "InterpretacionCompleta", null, null);
				m_rutas = new HashSet<string>();
				foreach (KeyValuePair<string, AplicaAConjuntoDeFisicoAttribute> ruta_A_RatingNameTargetApariencium in m_ruta_A_RatingNameTargetApariencia)
				{
					m_rutas.Add(ruta_A_RatingNameTargetApariencium.Key);
					if (!m_RatingNameTargetApariencia_A_CantidadDeInterpretaciones.TryGetValue(ruta_A_RatingNameTargetApariencium.Value.para, out var value))
					{
						value = 0;
						m_RatingNameTargetApariencia_A_CantidadDeInterpretaciones.Add(ruta_A_RatingNameTargetApariencium.Value.para, value);
					}
					m_RatingNameTargetApariencia_A_CantidadDeInterpretaciones[ruta_A_RatingNameTargetApariencium.Value.para] = value + ruta_A_RatingNameTargetApariencium.Value.weigth;
				}
				foreach (KeyValuePair<string, AplicaAConjuntoDePersonalidadAttribute> item in m_ruta_A_RatingNameTargetPersonalidad)
				{
					m_rutas.Add(item.Key);
					if (!m_RatingNameTargetPersonalidad_A_CantidadDeInterpretaciones.TryGetValue(item.Value.para, out var value2))
					{
						value2 = 0;
						m_RatingNameTargetPersonalidad_A_CantidadDeInterpretaciones.Add(item.Value.para, value2);
					}
					m_RatingNameTargetPersonalidad_A_CantidadDeInterpretaciones[item.Value.para] = value2 + item.Value.weigth;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			m_autoRatingMapInit = true;
		}

		private static void AddToMapa(Type target, Dictionary<string, GetterHandler> ruta_A_Getter, Dictionary<string, AplicaAConjuntoDeFisicoAttribute> ruta_A_RatingNameTargetApariencia, Dictionary<string, AplicaAConjuntoDePersonalidadAttribute> ruta_A_RatingNameTargetPersonalidad, string currentRuta, AplicaAConjuntoDeFisicoAttribute currentApplicacionApariencia, AplicaAConjuntoDePersonalidadAttribute currentApplicacionPersonalidad)
		{
			if (currentApplicacionApariencia != null && currentApplicacionPersonalidad != null)
			{
				throw new InvalidOperationException(target.FullName + " esta marcado como aplicandose a personalidad y a apariencia");
			}
			MemberInfo[] members = target.GetMembers(BindingFlags.Instance | BindingFlags.Public);
			foreach (MemberInfo miembro in members)
			{
				if (miembro.IsDefined(typeof(IgnoreAttribute), inherit: false))
				{
					continue;
				}
				Type underlyingType = miembro.GetUnderlyingType();
				string text = currentRuta + "." + miembro.Name;
				bool flag = false;
				GetterHandler getterHandler = null;
				if (miembro is FieldInfo)
				{
					getterHandler = delegate(ref object instance)
					{
						return ((FieldInfo)miembro).GetValue(instance);
					};
					flag = true;
				}
				else if (miembro is PropertyInfo)
				{
					getterHandler = delegate(ref object instance)
					{
						return ((PropertyInfo)miembro).GetValue(instance);
					};
					flag = true;
				}
				if (getterHandler != null)
				{
					ruta_A_Getter.Add(text, getterHandler);
				}
				if (flag && (miembro.IsDefined(typeof(ModeloAttribute), inherit: false) || underlyingType.IsDefined(typeof(ModeloAttribute), inherit: false)))
				{
					Attribute attribute = Attribute.GetCustomAttribute(miembro, typeof(AplicaAConjuntoDeFisicoAttribute)) ?? Attribute.GetCustomAttribute(underlyingType, typeof(AplicaAConjuntoDeFisicoAttribute));
					Attribute attribute2 = Attribute.GetCustomAttribute(miembro, typeof(AplicaAConjuntoDePersonalidadAttribute)) ?? Attribute.GetCustomAttribute(underlyingType, typeof(AplicaAConjuntoDePersonalidadAttribute));
					if (attribute != null && attribute2 != null)
					{
						throw new InvalidOperationException("Miembro: " + text + " esta marcado como aplicandose a personalidad y a apariencia");
					}
					if (attribute != null)
					{
						AddToMapa(underlyingType, ruta_A_Getter, ruta_A_RatingNameTargetApariencia, ruta_A_RatingNameTargetPersonalidad, text, (AplicaAConjuntoDeFisicoAttribute)attribute, null);
					}
					else if (attribute2 != null)
					{
						AddToMapa(underlyingType, ruta_A_Getter, ruta_A_RatingNameTargetApariencia, ruta_A_RatingNameTargetPersonalidad, text, null, (AplicaAConjuntoDePersonalidadAttribute)attribute2);
					}
					else if (currentApplicacionApariencia != null)
					{
						AddToMapa(underlyingType, ruta_A_Getter, ruta_A_RatingNameTargetApariencia, ruta_A_RatingNameTargetPersonalidad, text, currentApplicacionApariencia, null);
					}
					else if (currentApplicacionPersonalidad != null)
					{
						AddToMapa(underlyingType, ruta_A_Getter, ruta_A_RatingNameTargetApariencia, ruta_A_RatingNameTargetPersonalidad, text, null, currentApplicacionPersonalidad);
					}
					else
					{
						AddToMapa(underlyingType, ruta_A_Getter, ruta_A_RatingNameTargetApariencia, ruta_A_RatingNameTargetPersonalidad, text, null, null);
					}
				}
				else if (underlyingType.IsEnum && miembro is PropertyInfo)
				{
					Attribute customAttribute = Attribute.GetCustomAttribute(miembro, typeof(AplicaAConjuntoDeFisicoAttribute));
					Attribute customAttribute2 = Attribute.GetCustomAttribute(miembro, typeof(AplicaAConjuntoDePersonalidadAttribute));
					if (customAttribute != null && customAttribute2 != null)
					{
						throw new InvalidOperationException("Miembro: " + text + " esta marcado como aplicandose a personalidad y a apariencia");
					}
					if (customAttribute != null)
					{
						ruta_A_RatingNameTargetApariencia.Add(text, (AplicaAConjuntoDeFisicoAttribute)customAttribute);
					}
					else if (customAttribute2 != null)
					{
						ruta_A_RatingNameTargetPersonalidad.Add(text, (AplicaAConjuntoDePersonalidadAttribute)customAttribute2);
					}
					else if (currentApplicacionApariencia != null)
					{
						ruta_A_RatingNameTargetApariencia.Add(text, currentApplicacionApariencia);
					}
					else if (currentApplicacionPersonalidad != null)
					{
						ruta_A_RatingNameTargetPersonalidad.Add(text, currentApplicacionPersonalidad);
					}
					else
					{
						Debug.LogError("Miembro: " + text + " no tiene ninguna aplicacion... ");
					}
				}
			}
		}
	}
}
