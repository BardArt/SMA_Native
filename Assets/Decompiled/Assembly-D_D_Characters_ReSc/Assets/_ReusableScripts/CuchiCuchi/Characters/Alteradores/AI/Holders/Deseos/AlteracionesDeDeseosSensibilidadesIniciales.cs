using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.AI.Holders.Deseos
{
	public sealed class AlteracionesDeDeseosSensibilidadesIniciales : HolderDeAlteradores<AlteradorGenericoConInicial>
	{
		public const string nombrePrefijo = "Personalidad_DeseosSensibilidadesIniciales_";

		public static readonly Dictionary<string, string> nombresDeAlteradores;

		private Personalidad m_Personalidad;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update1;

		static AlteracionesDeDeseosSensibilidadesIniciales()
		{
			nombresDeAlteradores = new Dictionary<string, string>();
			nombresDeAlteradores.Add("visuales", GetAlteradorName("visuales"));
			nombresDeAlteradores.Add("verbales", GetAlteradorName("verbales"));
			nombresDeAlteradores.Add("tactiles", GetAlteradorName("tactiles"));
			nombresDeAlteradores.Add("exposicion", GetAlteradorName("exposicion"));
			nombresDeAlteradores.Add("coitales", GetAlteradorName("coitales"));
		}

		public static string GetAlteradorName(string fieldName)
		{
			return "Personalidad_DeseosSensibilidadesIniciales_" + fieldName;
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
			AlteradorGenericoConInicial item = new AlteradorGenericoConInicial(nombresDeAlteradores["visuales"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.deseos.initialSensibilidades.visuales = v;
			}, () => m_Personalidad.currentPersonalidad.deseos.initialSensibilidades.visuales, 0.1f, 10f);
			AlteradorGenericoConInicial item2 = new AlteradorGenericoConInicial(nombresDeAlteradores["verbales"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.deseos.initialSensibilidades.verbales = v;
			}, () => m_Personalidad.currentPersonalidad.deseos.initialSensibilidades.verbales, 0.1f, 10f);
			AlteradorGenericoConInicial item3 = new AlteradorGenericoConInicial(nombresDeAlteradores["tactiles"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.deseos.initialSensibilidades.tactiles = v;
			}, () => m_Personalidad.currentPersonalidad.deseos.initialSensibilidades.tactiles, 0.1f, 10f);
			AlteradorGenericoConInicial item4 = new AlteradorGenericoConInicial(nombresDeAlteradores["exposicion"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.deseos.initialSensibilidades.exposicion = v;
			}, () => m_Personalidad.currentPersonalidad.deseos.initialSensibilidades.exposicion, 0.1f, 10f);
			AlteradorGenericoConInicial item5 = new AlteradorGenericoConInicial(nombresDeAlteradores["coitales"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.deseos.initialSensibilidades.coitales = v;
			}, () => m_Personalidad.currentPersonalidad.deseos.initialSensibilidades.coitales, 0.1f, 10f);
			resultado.ForEach(delegate(AlteradorGenericoConInicial a)
			{
				a.esSensible = true;
			});
			resultado.Add(item);
			resultado.Add(item2);
			resultado.Add(item3);
			resultado.Add(item4);
			resultado.Add(item5);
		}
	}
}
