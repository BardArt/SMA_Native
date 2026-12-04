using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.AI.Holders.Deseos
{
	public sealed class AlteracionesDeDeseosMaxIniciales : HolderDeAlteradores<AlteradorGenericoSingle>
	{
		public const string nombrePrefijo = "Personalidad_DeseosMaxIniciales_";

		public static readonly Dictionary<string, string> nombresDeAlteradores;

		private Personalidad m_Personalidad;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update1;

		static AlteracionesDeDeseosMaxIniciales()
		{
			nombresDeAlteradores = new Dictionary<string, string>();
			nombresDeAlteradores.Add("entrepierna", GetAlteradorName("entrepierna"));
			nombresDeAlteradores.Add("labios", GetAlteradorName("labios"));
			nombresDeAlteradores.Add("senos", GetAlteradorName("senos"));
			nombresDeAlteradores.Add("trasero", GetAlteradorName("trasero"));
		}

		public static string GetAlteradorName(string fieldName)
		{
			return "Personalidad_DeseosMaxIniciales_" + fieldName;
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

		protected override void InstanciarAlteradores(List<AlteradorGenericoSingle> resultado)
		{
			AlteradorGenericoSingle item = new AlteradorGenericoSingle(nombresDeAlteradores["entrepierna"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.deseos.maximosIniciales.entrepierna = v;
			}, () => m_Personalidad.currentPersonalidad.deseos.maximosIniciales.entrepierna, -100f, 100f);
			AlteradorGenericoSingle item2 = new AlteradorGenericoSingle(nombresDeAlteradores["labios"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.deseos.maximosIniciales.labios = v;
			}, () => m_Personalidad.currentPersonalidad.deseos.maximosIniciales.labios, -100f, 100f);
			AlteradorGenericoSingle item3 = new AlteradorGenericoSingle(nombresDeAlteradores["senos"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.deseos.maximosIniciales.senos = v;
			}, () => m_Personalidad.currentPersonalidad.deseos.maximosIniciales.senos, -100f, 100f);
			AlteradorGenericoSingle item4 = new AlteradorGenericoSingle(nombresDeAlteradores["trasero"], this, delegate(float v)
			{
				m_Personalidad.currentPersonalidad.deseos.maximosIniciales.trasero = v;
			}, () => m_Personalidad.currentPersonalidad.deseos.maximosIniciales.trasero, -100f, 100f);
			resultado.ForEach(delegate(AlteradorGenericoSingle a)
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
