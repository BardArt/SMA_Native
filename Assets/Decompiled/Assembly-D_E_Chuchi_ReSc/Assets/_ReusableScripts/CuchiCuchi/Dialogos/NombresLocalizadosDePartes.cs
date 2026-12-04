using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.NombresDePartesDelCuerpo;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos
{
	public class NombresLocalizadosDePartes : Singleton<NombresLocalizadosDePartes>
	{
		[SerializeField]
		private List<ListaDeNombresDeParteDelCuerpo> m_nombresDePartesDelCuerpo;

		[SerializeField]
		private List<ListaDeNombresDeParteQueEstimula> m_nombresDePartesQueEstimulan;

		[SerializeField]
		private List<ListaDeNombresDeSemenParticulasQueEstimula> m_nombresDeSemenParticulasQueEstimulan;

		[SerializeField]
		private List<ListaDeNombresDePropsQueEstimula> m_nombresDePropsQueEstimulan;

		private DiccionaryEnum<ParteDelCuerpoHumano, ListaDeNombresDeParteDelCuerpo> m_ES_Cuerpo;

		private DiccionaryEnum<ParteDelCuerpoHumano, ListaDeNombresDeParteDelCuerpo> m_US_Cuerpo;

		private DiccionaryEnum<TipoDeEstimulo, DiccionaryEnum<ParteQuePuedeEstimular, ListaDeNombresDeParteQueEstimula>> m_ES_QueEstimulan;

		private DiccionaryEnum<TipoDeEstimulo, DiccionaryEnum<ParteQuePuedeEstimular, ListaDeNombresDeParteQueEstimula>> m_US_QueEstimulan;

		private DiccionaryEnum<TipoDeEstimulo, DiccionaryEnum<SemenParticulaQuePuedeEstimular, ListaDeNombresDeSemenParticulasQueEstimula>> m_ES_SemenParticulasQueEstimulan;

		private DiccionaryEnum<TipoDeEstimulo, DiccionaryEnum<SemenParticulaQuePuedeEstimular, ListaDeNombresDeSemenParticulasQueEstimula>> m_US_SemenParticulasQueEstimulan;

		private DiccionaryEnum<TipoDeEstimulo, DiccionaryEnum<TipoDeProp, ListaDeNombresDePropsQueEstimula>> m_ES_PropsQueEstimulan;

		private DiccionaryEnum<TipoDeEstimulo, DiccionaryEnum<TipoDeProp, ListaDeNombresDePropsQueEstimula>> m_US_PropsQueEstimulan;

		public bool TryObtenerPrimeroPluralDeCurrentLocalization(ParteDelCuerpoHumano parte, out DialogoInfoParteDelCuerpo diag)
		{
			DiccionaryEnum<ParteDelCuerpoHumano, ListaDeNombresDeParteDelCuerpo> diccionaryEnum;
			switch (Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id)
			{
			case Localizacion.None:
			case Localizacion.US:
				diccionaryEnum = m_US_Cuerpo;
				break;
			case Localizacion.ES:
				diccionaryEnum = m_ES_Cuerpo;
				break;
			default:
				throw new ArgumentOutOfRangeException(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id.ToString());
			}
			if (diccionaryEnum.TryGetValue(parte, out var value))
			{
				if (!value.TienePlural())
				{
					diag = null;
					return false;
				}
				diag = value.ObtenerPluralOrFirst();
				return true;
			}
			diag = null;
			return false;
		}

		public DialogoInfoParteDelCuerpo ObtenerPrimeroPluralDeCurrentLocalization(ParteDelCuerpoHumano parte)
		{
			DiccionaryEnum<ParteDelCuerpoHumano, ListaDeNombresDeParteDelCuerpo> diccionaryEnum;
			switch (Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id)
			{
			case Localizacion.None:
			case Localizacion.US:
				diccionaryEnum = m_US_Cuerpo;
				break;
			case Localizacion.ES:
				diccionaryEnum = m_ES_Cuerpo;
				break;
			default:
				throw new ArgumentOutOfRangeException(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id.ToString());
			}
			if (diccionaryEnum.TryGetValue(parte, out var value))
			{
				return value.ObtenerPluralOrFirst();
			}
			return null;
		}

		public DialogoInfoParteDelCuerpo ObtenerPrimeroSingularDeCurrentLocalization(ParteDelCuerpoHumano parte)
		{
			DiccionaryEnum<ParteDelCuerpoHumano, ListaDeNombresDeParteDelCuerpo> diccionaryEnum;
			switch (Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id)
			{
			case Localizacion.None:
			case Localizacion.US:
				diccionaryEnum = m_US_Cuerpo;
				break;
			case Localizacion.ES:
				diccionaryEnum = m_ES_Cuerpo;
				break;
			default:
				throw new ArgumentOutOfRangeException(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id.ToString());
			}
			if (diccionaryEnum.TryGetValue(parte, out var value))
			{
				return value.ObtenerSingularOrFirst();
			}
			return null;
		}

		public DialogoInfoParteDelCuerpo ObtenerPrimeroDeCurrentLocalization(ParteDelCuerpoHumano parte)
		{
			DiccionaryEnum<ParteDelCuerpoHumano, ListaDeNombresDeParteDelCuerpo> diccionaryEnum;
			switch (Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id)
			{
			case Localizacion.None:
			case Localizacion.US:
				diccionaryEnum = m_US_Cuerpo;
				break;
			case Localizacion.ES:
				diccionaryEnum = m_ES_Cuerpo;
				break;
			default:
				throw new ArgumentOutOfRangeException(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id.ToString());
			}
			if (diccionaryEnum.TryGetValue(parte, out var value))
			{
				return value.ObtenerPrimero();
			}
			return null;
		}

		public DialogoInfoParteDelCuerpo ObtenerRealDeCurrentLocalization(ParteDelCuerpoHumano parte)
		{
			DiccionaryEnum<ParteDelCuerpoHumano, ListaDeNombresDeParteDelCuerpo> diccionaryEnum;
			switch (Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id)
			{
			case Localizacion.None:
			case Localizacion.US:
				diccionaryEnum = m_US_Cuerpo;
				break;
			case Localizacion.ES:
				diccionaryEnum = m_ES_Cuerpo;
				break;
			default:
				throw new ArgumentOutOfRangeException(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id.ToString());
			}
			if (diccionaryEnum.TryGetValue(parte, out var value))
			{
				return value.ObtenerReal();
			}
			return null;
		}

		public DialogoInfoParteDelCuerpo ObtenerDeCurrentLocalization(ParteDelCuerpoHumano parte)
		{
			DiccionaryEnum<ParteDelCuerpoHumano, ListaDeNombresDeParteDelCuerpo> diccionaryEnum;
			switch (Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id)
			{
			case Localizacion.None:
			case Localizacion.US:
				diccionaryEnum = m_US_Cuerpo;
				break;
			case Localizacion.ES:
				diccionaryEnum = m_ES_Cuerpo;
				break;
			default:
				throw new ArgumentOutOfRangeException(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id.ToString());
			}
			if (diccionaryEnum.TryGetValue(parte, out var value))
			{
				return value.Obtener();
			}
			return null;
		}

		public DialogoInfoParteDelCuerpo ObtenerDeCurrentLocalization(ParteQuePuedeEstimular parte, TipoDeEstimulo contexto)
		{
			DiccionaryEnum<ParteQuePuedeEstimular, ListaDeNombresDeParteQueEstimula> diccionaryEnum;
			switch (Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id)
			{
			case Localizacion.None:
			case Localizacion.US:
				try
				{
					diccionaryEnum = m_US_QueEstimulan[contexto];
				}
				catch (Exception)
				{
					Debug.LogError("No se encontro nombre para parte: " + parte.ToString() + " con contexto: " + contexto);
					throw;
				}
				break;
			case Localizacion.ES:
				try
				{
					diccionaryEnum = m_ES_QueEstimulan[contexto];
				}
				catch (Exception)
				{
					Debug.LogError("No se encontro nombre para parte: " + parte.ToString() + " con contexto: " + contexto);
					throw;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id.ToString());
			}
			if (diccionaryEnum.TryGetValue(parte, out var value))
			{
				return value.Obtener();
			}
			return null;
		}

		public DialogoInfoParteDelCuerpo ObtenerDeCurrentLocalization(SemenParticulaQuePuedeEstimular parte, TipoDeEstimulo contexto)
		{
			DiccionaryEnum<SemenParticulaQuePuedeEstimular, ListaDeNombresDeSemenParticulasQueEstimula> diccionaryEnum;
			switch (Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id)
			{
			case Localizacion.None:
			case Localizacion.US:
				try
				{
					diccionaryEnum = m_US_SemenParticulasQueEstimulan[contexto];
				}
				catch (Exception)
				{
					Debug.LogError("No se encontro nombre para parte: " + parte.ToString() + " con contexto: " + contexto);
					throw;
				}
				break;
			case Localizacion.ES:
				try
				{
					diccionaryEnum = m_ES_SemenParticulasQueEstimulan[contexto];
				}
				catch (Exception)
				{
					Debug.LogError("No se encontro nombre para parte: " + parte.ToString() + " con contexto: " + contexto);
					throw;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id.ToString());
			}
			if (diccionaryEnum.TryGetValue(parte, out var value))
			{
				return value.Obtener();
			}
			return null;
		}

		public DialogoInfoParteDelCuerpo ObtenerDeCurrentLocalization(TipoDeProp prop, TipoDeEstimulo contexto)
		{
			DiccionaryEnum<TipoDeProp, ListaDeNombresDePropsQueEstimula> diccionaryEnum;
			switch (Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id)
			{
			case Localizacion.None:
			case Localizacion.US:
				try
				{
					diccionaryEnum = m_US_PropsQueEstimulan[contexto];
				}
				catch (Exception)
				{
					Debug.LogError("No se encontro nombre para prop: " + prop.ToString() + " con contexto: " + contexto);
					throw;
				}
				break;
			case Localizacion.ES:
				try
				{
					diccionaryEnum = m_ES_PropsQueEstimulan[contexto];
				}
				catch (Exception)
				{
					Debug.LogError("No se encontro nombre para prop: " + prop.ToString() + " con contexto: " + contexto);
					throw;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id.ToString());
			}
			if (diccionaryEnum.TryGetValue(prop, out var value))
			{
				return value.Obtener();
			}
			return null;
		}

		protected override void InitData(bool esEditorTime)
		{
			m_ES_Cuerpo = new DiccionaryEnum<ParteDelCuerpoHumano, ListaDeNombresDeParteDelCuerpo>((ParteDelCuerpoHumano x) => (int)x);
			m_US_Cuerpo = new DiccionaryEnum<ParteDelCuerpoHumano, ListaDeNombresDeParteDelCuerpo>((ParteDelCuerpoHumano x) => (int)x);
			foreach (ListaDeNombresDeParteDelCuerpo item in m_nombresDePartesDelCuerpo)
			{
				DiccionaryEnum<ParteDelCuerpoHumano, ListaDeNombresDeParteDelCuerpo> diccionaryEnum;
				if (item.ParaCultura(Localizacion.ES))
				{
					diccionaryEnum = m_ES_Cuerpo;
				}
				else
				{
					if (!item.ParaCultura(Localizacion.US))
					{
						Debug.LogError("mapa no es mapa culturas establecidas: " + item.paraCulturas, item);
						continue;
					}
					diccionaryEnum = m_US_Cuerpo;
				}
				if (!diccionaryEnum.TryGetValue(item.parte, out var value))
				{
					value = ScriptableObject.CreateInstance<ListaDeNombresDeParteDelCuerpo>();
					value.CopiarDe(item);
					diccionaryEnum.Add(item.parte, value);
				}
				value.Add(item, insert: false);
			}
			m_ES_QueEstimulan = new DiccionaryEnum<TipoDeEstimulo, DiccionaryEnum<ParteQuePuedeEstimular, ListaDeNombresDeParteQueEstimula>>((TipoDeEstimulo x) => (int)x);
			m_US_QueEstimulan = new DiccionaryEnum<TipoDeEstimulo, DiccionaryEnum<ParteQuePuedeEstimular, ListaDeNombresDeParteQueEstimula>>((TipoDeEstimulo x) => (int)x);
			foreach (ListaDeNombresDeParteQueEstimula item2 in m_nombresDePartesQueEstimulan)
			{
				foreach (TipoDeEstimulo item3 in typeof(TipoDeEstimulo).GetEnumValoresObject())
				{
					if (item3 == TipoDeEstimulo.None)
					{
						continue;
					}
					TipoDeEstimuloFlags enumValue = item3.ParceAFlags();
					if (!((int)item2.contexto).HasFlag((int)enumValue))
					{
						continue;
					}
					DiccionaryEnum<ParteQuePuedeEstimular, ListaDeNombresDeParteQueEstimula> value2;
					if (item2.ParaCultura(Localizacion.US))
					{
						if (!m_US_QueEstimulan.TryGetValue(item3, out value2))
						{
							value2 = new DiccionaryEnum<ParteQuePuedeEstimular, ListaDeNombresDeParteQueEstimula>((ParteQuePuedeEstimular x) => (int)x);
							m_US_QueEstimulan.Add(item3, value2);
						}
					}
					else
					{
						if (!item2.ParaCultura(Localizacion.ES))
						{
							Debug.LogError("mapa no es mapa culturas establecidas: " + item2.paraCulturas, item2);
							continue;
						}
						if (!m_ES_QueEstimulan.TryGetValue(item3, out value2))
						{
							value2 = new DiccionaryEnum<ParteQuePuedeEstimular, ListaDeNombresDeParteQueEstimula>((ParteQuePuedeEstimular x) => (int)x);
							m_ES_QueEstimulan.Add(item3, value2);
						}
					}
					if (!value2.TryGetValue(item2.parte, out var value3))
					{
						value3 = ScriptableObject.CreateInstance<ListaDeNombresDeParteQueEstimula>();
						value3.CopiarDe(item2);
						value2.Add(item2.parte, value3);
					}
					value3.Add(item2, insert: false);
				}
			}
			m_ES_SemenParticulasQueEstimulan = new DiccionaryEnum<TipoDeEstimulo, DiccionaryEnum<SemenParticulaQuePuedeEstimular, ListaDeNombresDeSemenParticulasQueEstimula>>((TipoDeEstimulo x) => (int)x);
			m_US_SemenParticulasQueEstimulan = new DiccionaryEnum<TipoDeEstimulo, DiccionaryEnum<SemenParticulaQuePuedeEstimular, ListaDeNombresDeSemenParticulasQueEstimula>>((TipoDeEstimulo x) => (int)x);
			foreach (ListaDeNombresDeSemenParticulasQueEstimula item4 in m_nombresDeSemenParticulasQueEstimulan)
			{
				foreach (TipoDeEstimulo item5 in typeof(TipoDeEstimulo).GetEnumValoresObject())
				{
					if (item5 == TipoDeEstimulo.None)
					{
						continue;
					}
					TipoDeEstimuloFlags enumValue2 = item5.ParceAFlags();
					if (!((int)item4.contexto).HasFlag((int)enumValue2))
					{
						continue;
					}
					DiccionaryEnum<SemenParticulaQuePuedeEstimular, ListaDeNombresDeSemenParticulasQueEstimula> value4;
					if (item4.ParaCultura(Localizacion.US))
					{
						if (!m_US_SemenParticulasQueEstimulan.TryGetValue(item5, out value4))
						{
							value4 = new DiccionaryEnum<SemenParticulaQuePuedeEstimular, ListaDeNombresDeSemenParticulasQueEstimula>((SemenParticulaQuePuedeEstimular x) => (int)x);
							m_US_SemenParticulasQueEstimulan.Add(item5, value4);
						}
					}
					else
					{
						if (!item4.ParaCultura(Localizacion.ES))
						{
							Debug.LogError("mapa no es mapa culturas establecidas: " + item4.paraCulturas, item4);
							continue;
						}
						if (!m_ES_SemenParticulasQueEstimulan.TryGetValue(item5, out value4))
						{
							value4 = new DiccionaryEnum<SemenParticulaQuePuedeEstimular, ListaDeNombresDeSemenParticulasQueEstimula>((SemenParticulaQuePuedeEstimular x) => (int)x);
							m_ES_SemenParticulasQueEstimulan.Add(item5, value4);
						}
					}
					if (!value4.TryGetValue(item4.parte, out var value5))
					{
						value5 = ScriptableObject.CreateInstance<ListaDeNombresDeSemenParticulasQueEstimula>();
						value5.CopiarDe(item4);
						value4.Add(item4.parte, value5);
					}
					value5.Add(item4, insert: false);
				}
			}
			m_ES_PropsQueEstimulan = new DiccionaryEnum<TipoDeEstimulo, DiccionaryEnum<TipoDeProp, ListaDeNombresDePropsQueEstimula>>((TipoDeEstimulo x) => (int)x);
			m_US_PropsQueEstimulan = new DiccionaryEnum<TipoDeEstimulo, DiccionaryEnum<TipoDeProp, ListaDeNombresDePropsQueEstimula>>((TipoDeEstimulo x) => (int)x);
			foreach (ListaDeNombresDePropsQueEstimula item6 in m_nombresDePropsQueEstimulan)
			{
				foreach (TipoDeEstimulo item7 in typeof(TipoDeEstimulo).GetEnumValoresObject())
				{
					if (item7 == TipoDeEstimulo.None)
					{
						continue;
					}
					TipoDeEstimuloFlags enumValue3 = item7.ParceAFlags();
					if (!((int)item6.contexto).HasFlag((int)enumValue3))
					{
						continue;
					}
					DiccionaryEnum<TipoDeProp, ListaDeNombresDePropsQueEstimula> value6;
					if (item6.ParaCultura(Localizacion.US))
					{
						if (!m_US_PropsQueEstimulan.TryGetValue(item7, out value6))
						{
							value6 = new DiccionaryEnum<TipoDeProp, ListaDeNombresDePropsQueEstimula>((TipoDeProp x) => (int)x);
							m_US_PropsQueEstimulan.Add(item7, value6);
						}
					}
					else
					{
						if (!item6.ParaCultura(Localizacion.ES))
						{
							Debug.LogError("mapa no es mapa culturas establecidas: " + item6.paraCulturas, item6);
							continue;
						}
						if (!m_ES_PropsQueEstimulan.TryGetValue(item7, out value6))
						{
							value6 = new DiccionaryEnum<TipoDeProp, ListaDeNombresDePropsQueEstimula>((TipoDeProp x) => (int)x);
							m_ES_PropsQueEstimulan.Add(item7, value6);
						}
					}
					if (!value6.TryGetValue(item6.parte, out var value7))
					{
						value7 = ScriptableObject.CreateInstance<ListaDeNombresDePropsQueEstimula>();
						value7.CopiarDe(item6);
						value6.Add(item6.parte, value7);
					}
					value7.Add(item6, insert: false);
				}
			}
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			if (wasInitiated)
			{
				foreach (KeyValuePair<int, ListaDeNombresDeParteDelCuerpo> item in m_ES_Cuerpo)
				{
					if (item.Value != null)
					{
						UnityEngine.Object.Destroy(item.Value);
					}
				}
				foreach (KeyValuePair<int, ListaDeNombresDeParteDelCuerpo> item2 in m_US_Cuerpo)
				{
					if (item2.Value != null)
					{
						UnityEngine.Object.Destroy(item2.Value);
					}
				}
				foreach (KeyValuePair<int, DiccionaryEnum<ParteQuePuedeEstimular, ListaDeNombresDeParteQueEstimula>> item3 in m_ES_QueEstimulan)
				{
					if (item3.Value == null)
					{
						continue;
					}
					foreach (KeyValuePair<int, ListaDeNombresDeParteQueEstimula> item4 in item3.Value)
					{
						UnityEngine.Object.Destroy(item4.Value);
					}
				}
				foreach (KeyValuePair<int, DiccionaryEnum<ParteQuePuedeEstimular, ListaDeNombresDeParteQueEstimula>> item5 in m_US_QueEstimulan)
				{
					if (item5.Value == null)
					{
						continue;
					}
					foreach (KeyValuePair<int, ListaDeNombresDeParteQueEstimula> item6 in item5.Value)
					{
						UnityEngine.Object.Destroy(item6.Value);
					}
				}
				foreach (KeyValuePair<int, DiccionaryEnum<SemenParticulaQuePuedeEstimular, ListaDeNombresDeSemenParticulasQueEstimula>> item7 in m_ES_SemenParticulasQueEstimulan)
				{
					if (item7.Value == null)
					{
						continue;
					}
					foreach (KeyValuePair<int, ListaDeNombresDeSemenParticulasQueEstimula> item8 in item7.Value)
					{
						UnityEngine.Object.Destroy(item8.Value);
					}
				}
				foreach (KeyValuePair<int, DiccionaryEnum<SemenParticulaQuePuedeEstimular, ListaDeNombresDeSemenParticulasQueEstimula>> item9 in m_US_SemenParticulasQueEstimulan)
				{
					if (item9.Value == null)
					{
						continue;
					}
					foreach (KeyValuePair<int, ListaDeNombresDeSemenParticulasQueEstimula> item10 in item9.Value)
					{
						UnityEngine.Object.Destroy(item10.Value);
					}
				}
				foreach (KeyValuePair<int, DiccionaryEnum<TipoDeProp, ListaDeNombresDePropsQueEstimula>> item11 in m_ES_PropsQueEstimulan)
				{
					if (item11.Value == null)
					{
						continue;
					}
					foreach (KeyValuePair<int, ListaDeNombresDePropsQueEstimula> item12 in item11.Value)
					{
						UnityEngine.Object.Destroy(item12.Value);
					}
				}
				foreach (KeyValuePair<int, DiccionaryEnum<TipoDeProp, ListaDeNombresDePropsQueEstimula>> item13 in m_US_PropsQueEstimulan)
				{
					if (item13.Value == null)
					{
						continue;
					}
					foreach (KeyValuePair<int, ListaDeNombresDePropsQueEstimula> item14 in item13.Value)
					{
						UnityEngine.Object.Destroy(item14.Value);
					}
				}
			}
			m_ES_Cuerpo = null;
			m_US_Cuerpo = null;
			m_ES_QueEstimulan = null;
			m_US_QueEstimulan = null;
			m_ES_SemenParticulasQueEstimulan = null;
			m_US_SemenParticulasQueEstimulan = null;
			m_ES_PropsQueEstimulan = null;
			m_US_PropsQueEstimulan = null;
		}
	}
}
