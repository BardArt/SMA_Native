using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public abstract class HolderHexaDeAlteradores<T_Alterador_a, T_Alterador_b, T_Alterador_c, T_Alterador_d, T_Alterador_e, T_Alterador_f> : HolderPentaDeAlteradores<T_Alterador_a, T_Alterador_b, T_Alterador_c, T_Alterador_d, T_Alterador_e> where T_Alterador_a : Alterador where T_Alterador_b : Alterador where T_Alterador_c : Alterador where T_Alterador_d : Alterador where T_Alterador_e : Alterador where T_Alterador_f : Alterador
	{
		[CoolArrayItem(false, false)]
		[SerializeField]
		private List<T_Alterador_f> m_alteradoresF = new List<T_Alterador_f>();

		public List<T_Alterador_f> alteradoresF => m_alteradoresF;

		protected abstract GlobalUpdater.UpdateType? updateTypeF { get; }

		public sealed override int updateEvent6Index
		{
			get
			{
				if (updateTypeF.HasValue)
				{
					return (int)updateTypeF.Value;
				}
				return -1;
			}
		}

		public override void ObtenerAlteradores(List<Alterador> resultado)
		{
			base.ObtenerAlteradores(resultado);
			foreach (T_Alterador_f item in m_alteradoresF)
			{
				resultado.Add(item);
			}
		}

		public override Alterador FindAlterador(string nombre)
		{
			Alterador alterador = base.FindAlterador(nombre);
			if (alterador != null)
			{
				return alterador;
			}
			return m_alteradoresF.FirstOrDefault((T_Alterador_f a) => a.nombre == nombre);
		}

		protected override void InstanciarAlteradores()
		{
			base.InstanciarAlteradores();
			InstanciarAlteradoresF(m_alteradoresF);
		}

		protected abstract void InstanciarAlteradoresF(List<T_Alterador_f> resultado);

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			if (!updateTypeF.HasValue || updateTypeF == updateType)
			{
				UpdateAlteradores(m_alteradoresF);
			}
		}

		public override void OnUpdateEvent6()
		{
			base.OnUpdateEvent6();
			UpdateAlteradores(m_alteradoresF);
		}
	}
}
