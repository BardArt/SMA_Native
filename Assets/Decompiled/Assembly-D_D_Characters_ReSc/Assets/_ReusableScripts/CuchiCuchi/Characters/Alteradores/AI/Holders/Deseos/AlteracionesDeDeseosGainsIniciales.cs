using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.AI.Holders.Deseos
{
	public sealed class AlteracionesDeDeseosGainsIniciales : HolderDeAlteradores<AlteradorGenericoConInicial>
	{
		public const string nombrePrefijo = "Personalidad_DeseosGainsIniciales_";

		public static readonly Dictionary<string, string> nombresDeAlteradores;

		private Personalidad m_Personalidad;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update1;

		static AlteracionesDeDeseosGainsIniciales()
		{
			nombresDeAlteradores = new Dictionary<string, string>();
			nombresDeAlteradores.Add("entrepierna", GetAlteradorName("entrepierna"));
			nombresDeAlteradores.Add("labios", GetAlteradorName("labios"));
			nombresDeAlteradores.Add("senos", GetAlteradorName("senos"));
			nombresDeAlteradores.Add("trasero", GetAlteradorName("trasero"));
		}

		public static string GetAlteradorName(string fieldName)
		{
			return "Personalidad_DeseosGainsIniciales_" + fieldName;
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
			AlteradorGenericoConInicial item = new AlteradorGenericoConInicial(nombresDeAlteradores["entrepierna"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.deseos.initialAumentoMods.entrepierna = v;
			}, () => m_Personalidad.currentPersonalidad.deseos.initialAumentoMods.entrepierna, 0.1f, 10f);
			AlteradorGenericoConInicial item2 = new AlteradorGenericoConInicial(nombresDeAlteradores["labios"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.deseos.initialAumentoMods.labios = v;
			}, () => m_Personalidad.currentPersonalidad.deseos.initialAumentoMods.labios, 0.1f, 10f);
			AlteradorGenericoConInicial item3 = new AlteradorGenericoConInicial(nombresDeAlteradores["senos"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.deseos.initialAumentoMods.senos = v;
			}, () => m_Personalidad.currentPersonalidad.deseos.initialAumentoMods.senos, 0.1f, 10f);
			AlteradorGenericoConInicial item4 = new AlteradorGenericoConInicial(nombresDeAlteradores["trasero"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.deseos.initialAumentoMods.trasero = v;
			}, () => m_Personalidad.currentPersonalidad.deseos.initialAumentoMods.trasero, 0.1f, 10f);
			resultado.ForEach(delegate(AlteradorGenericoConInicial a)
			{
				a.esSensible = true;
			});
			resultado.Add(item);
			resultado.Add(item2);
			resultado.Add(item3);
			resultado.Add(item4);
		}
	}
}
