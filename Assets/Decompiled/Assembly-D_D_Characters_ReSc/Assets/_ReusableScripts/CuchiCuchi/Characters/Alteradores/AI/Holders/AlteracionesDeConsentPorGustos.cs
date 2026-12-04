using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.AI.Holders
{
	public sealed class AlteracionesDeConsentPorGustos : HolderDeAlteradores<AlteradorGenericoConInicial>
	{
		public const string nombrePrefijo = "Personalidad_ConsentPorGustos_";

		public static readonly Dictionary<string, string> nombresDeAlteradores;

		private Personalidad m_Personalidad;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update1;

		static AlteracionesDeConsentPorGustos()
		{
			nombresDeAlteradores = new Dictionary<string, string>();
			nombresDeAlteradores.Add("musculos", GetAlteradorName("musculos"));
			nombresDeAlteradores.Add("slender", GetAlteradorName("slender"));
			nombresDeAlteradores.Add("madurez", GetAlteradorName("madurez"));
			nombresDeAlteradores.Add("bodyFat", GetAlteradorName("bodyFat"));
			nombresDeAlteradores.Add("juventud", GetAlteradorName("juventud"));
			nombresDeAlteradores.Add("altura", GetAlteradorName("altura"));
			nombresDeAlteradores.Add("lujos", GetAlteradorName("lujos"));
			nombresDeAlteradores.Add("paquete", GetAlteradorName("paquete"));
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
		}

		public static string GetAlteradorName(string fieldName)
		{
			return "Personalidad_ConsentPorGustos_" + fieldName;
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoConInicial> resultado)
		{
			_ = m_Personalidad.currentPersonalidad.personalidad;
			AlteradorGenericoConInicial alteradorGenericoConInicial = new AlteradorGenericoConInicial(nombresDeAlteradores["musculos"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.personalidad.maxConsentPorGustos.musculosV2 = v;
			}, () => m_Personalidad.currentPersonalidad.personalidad.maxConsentPorGustos.musculosV2, 0.333f, 3f);
			alteradorGenericoConInicial.minValoresSonModDeInicial = (alteradorGenericoConInicial.maxValoresSonModDeInicial = true);
			AlteradorGenericoConInicial alteradorGenericoConInicial2 = new AlteradorGenericoConInicial(nombresDeAlteradores["slender"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.personalidad.maxConsentPorGustos.slenderV2 = v;
			}, () => m_Personalidad.currentPersonalidad.personalidad.maxConsentPorGustos.slenderV2, 0.333f, 3f);
			alteradorGenericoConInicial2.minValoresSonModDeInicial = (alteradorGenericoConInicial2.maxValoresSonModDeInicial = true);
			AlteradorGenericoConInicial alteradorGenericoConInicial3 = new AlteradorGenericoConInicial(nombresDeAlteradores["bodyFat"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.personalidad.maxConsentPorGustos.bodyFatV2 = v;
			}, () => m_Personalidad.currentPersonalidad.personalidad.maxConsentPorGustos.bodyFatV2, 0.333f, 3f);
			alteradorGenericoConInicial3.minValoresSonModDeInicial = (alteradorGenericoConInicial3.maxValoresSonModDeInicial = true);
			AlteradorGenericoConInicial alteradorGenericoConInicial4 = new AlteradorGenericoConInicial(nombresDeAlteradores["madurez"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.personalidad.maxConsentPorGustos.madurezV2 = v;
			}, () => m_Personalidad.currentPersonalidad.personalidad.maxConsentPorGustos.madurezV2, 0.333f, 3f);
			alteradorGenericoConInicial4.minValoresSonModDeInicial = (alteradorGenericoConInicial4.maxValoresSonModDeInicial = true);
			AlteradorGenericoConInicial alteradorGenericoConInicial5 = new AlteradorGenericoConInicial(nombresDeAlteradores["juventud"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.personalidad.maxConsentPorGustos.juventudV2 = v;
			}, () => m_Personalidad.currentPersonalidad.personalidad.maxConsentPorGustos.juventudV2, 0.333f, 3f);
			alteradorGenericoConInicial5.minValoresSonModDeInicial = (alteradorGenericoConInicial5.maxValoresSonModDeInicial = true);
			AlteradorGenericoConInicial alteradorGenericoConInicial6 = new AlteradorGenericoConInicial(nombresDeAlteradores["altura"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.personalidad.maxConsentPorGustos.bodyFatV2 = v;
			}, () => m_Personalidad.currentPersonalidad.personalidad.maxConsentPorGustos.bodyFatV2, 0.333f, 3f);
			alteradorGenericoConInicial6.minValoresSonModDeInicial = (alteradorGenericoConInicial6.maxValoresSonModDeInicial = true);
			AlteradorGenericoConInicial alteradorGenericoConInicial7 = new AlteradorGenericoConInicial(nombresDeAlteradores["lujos"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.personalidad.maxConsentPorGustos.madurezV2 = v;
			}, () => m_Personalidad.currentPersonalidad.personalidad.maxConsentPorGustos.madurezV2, 0.333f, 3f);
			alteradorGenericoConInicial7.minValoresSonModDeInicial = (alteradorGenericoConInicial7.maxValoresSonModDeInicial = true);
			AlteradorGenericoConInicial alteradorGenericoConInicial8 = new AlteradorGenericoConInicial(nombresDeAlteradores["paquete"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.personalidad.maxConsentPorGustos.juventudV2 = v;
			}, () => m_Personalidad.currentPersonalidad.personalidad.maxConsentPorGustos.juventudV2, 0.333f, 3f);
			alteradorGenericoConInicial8.minValoresSonModDeInicial = (alteradorGenericoConInicial8.maxValoresSonModDeInicial = true);
			alteradorGenericoConInicial.esSensible = true;
			alteradorGenericoConInicial2.esSensible = true;
			alteradorGenericoConInicial3.esSensible = true;
			alteradorGenericoConInicial4.esSensible = true;
			alteradorGenericoConInicial5.esSensible = true;
			alteradorGenericoConInicial6.esSensible = true;
			alteradorGenericoConInicial7.esSensible = true;
			alteradorGenericoConInicial8.esSensible = true;
			resultado.Add(alteradorGenericoConInicial);
			resultado.Add(alteradorGenericoConInicial2);
			resultado.Add(alteradorGenericoConInicial4);
			resultado.Add(alteradorGenericoConInicial3);
			resultado.Add(alteradorGenericoConInicial5);
			resultado.Add(alteradorGenericoConInicial6);
			resultado.Add(alteradorGenericoConInicial7);
			resultado.Add(alteradorGenericoConInicial8);
		}
	}
}
