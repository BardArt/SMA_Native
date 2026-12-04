using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.AI.Holders
{
	public sealed class AlteracionesDeConsentCambiosPorSessiones : HolderDualDeAlteradores<AlteradorGenericoConInicial, AlteradorGenericoConInicial>
	{
		public const string nombrePrefijo = "Personalidad_ConsentCambiosPorSessiones_";

		public static readonly Dictionary<string, string> nombresDeAlteradoresTodos;

		public static readonly Dictionary<string, string> nombresDeAlteradoresMaxConsentPorPlacer;

		private Personalidad m_Personalidad;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update1;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		static AlteracionesDeConsentCambiosPorSessiones()
		{
			nombresDeAlteradoresTodos = new Dictionary<string, string>();
			nombresDeAlteradoresTodos.Add("maxConsentPorSessiones", GetAlteradorName("maxConsentPorSessiones"));
			nombresDeAlteradoresTodos.Add("visualMod", GetAlteradorName("visualMod"));
			nombresDeAlteradoresTodos.Add("tactilMod", GetAlteradorName("tactilMod"));
			nombresDeAlteradoresTodos.Add("coitalMod", GetAlteradorName("coitalMod"));
			nombresDeAlteradoresMaxConsentPorPlacer = new Dictionary<string, string>();
			nombresDeAlteradoresMaxConsentPorPlacer.Add("maxConsentPorSessiones", GetAlteradorName("maxConsentPorSessiones"));
		}

		public static string GetAlteradorName(string fieldName)
		{
			return "Personalidad_ConsentCambiosPorSessiones_" + fieldName;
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

		protected override void InstanciarAlteradores(List<AlteradorGenericoConInicial> resultado)
		{
			AlteradorGenericoConInicial item = new AlteradorGenericoConInicial(nombresDeAlteradoresTodos["maxConsentPorSessiones"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.personalidad.consentPorSessiones.maxConsentPorSessionesV2 = v;
			}, () => m_Personalidad.currentPersonalidad.personalidad.consentPorSessiones.maxConsentPorSessionesV2, 20f, 30f);
			resultado.Add(item);
		}

		protected override void InstanciarAlteradoresB(List<AlteradorGenericoConInicial> resultado)
		{
			AlteradorGenericoConInicial alteradorGenericoConInicial = new AlteradorGenericoConInicial(nombresDeAlteradoresTodos["visualMod"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.personalidad.consentPorSessiones.visualMod = v;
			}, () => m_Personalidad.currentPersonalidad.personalidad.consentPorSessiones.visualMod, 0.1f, 10f);
			AlteradorGenericoConInicial alteradorGenericoConInicial2 = new AlteradorGenericoConInicial(nombresDeAlteradoresTodos["tactilMod"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.personalidad.consentPorSessiones.tactilMod = v;
			}, () => m_Personalidad.currentPersonalidad.personalidad.consentPorSessiones.tactilMod, 0.2f, 5f);
			AlteradorGenericoConInicial alteradorGenericoConInicial3 = new AlteradorGenericoConInicial(nombresDeAlteradoresTodos["coitalMod"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.personalidad.consentPorSessiones.coitalMod = v;
			}, () => m_Personalidad.currentPersonalidad.personalidad.consentPorSessiones.coitalMod, 0.2f, 5f);
			alteradorGenericoConInicial.esSensible = true;
			alteradorGenericoConInicial2.esSensible = true;
			alteradorGenericoConInicial3.esSensible = true;
			alteradorGenericoConInicial.minValoresSonModDeInicial = (alteradorGenericoConInicial2.minValoresSonModDeInicial = (alteradorGenericoConInicial3.minValoresSonModDeInicial = true));
			alteradorGenericoConInicial.maxValoresSonModDeInicial = (alteradorGenericoConInicial2.maxValoresSonModDeInicial = (alteradorGenericoConInicial3.maxValoresSonModDeInicial = true));
			resultado.Add(alteradorGenericoConInicial);
			resultado.Add(alteradorGenericoConInicial2);
			resultado.Add(alteradorGenericoConInicial3);
		}
	}
}
