using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public abstract class HolderPentaDeAlteradores<T_Alterador_a, T_Alterador_b, T_Alterador_c, T_Alterador_d, T_Alterador_e> : HolderTetraDeAlteradores<T_Alterador_a, T_Alterador_b, T_Alterador_c, T_Alterador_d> where T_Alterador_a : Alterador where T_Alterador_b : Alterador where T_Alterador_c : Alterador where T_Alterador_d : Alterador where T_Alterador_e : Alterador
	{
		[CoolArrayItem(false, false)]
		[SerializeField]
		private List<T_Alterador_e> m_alteradoresE = new List<T_Alterador_e>();

		public List<T_Alterador_e> alteradoresE => m_alteradoresE;

		protected abstract GlobalUpdater.UpdateType? updateTypeE { get; }

		public sealed override int updateEvent5Index
		{
			get
			{
				if (updateTypeE.HasValue)
				{
					return (int)updateTypeE.Value;
				}
				return -1;
			}
		}

		public override void ObtenerAlteradores(List<Alterador> resultado)
		{
			base.ObtenerAlteradores(resultado);
			foreach (T_Alterador_e item in m_alteradoresE)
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
			return m_alteradoresE.FirstOrDefault((T_Alterador_e a) => a.nombre == nombre);
		}

		protected override void InstanciarAlteradores()
		{
			base.InstanciarAlteradores();
			InstanciarAlteradoresE(m_alteradoresE);
		}

		protected abstract void InstanciarAlteradoresE(List<T_Alterador_e> resultado);

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			if (!updateTypeE.HasValue || updateTypeE == updateType)
			{
				UpdateAlteradores(m_alteradoresE);
			}
		}

		public override void OnUpdateEvent5()
		{
			base.OnUpdateEvent5();
			UpdateAlteradores(m_alteradoresE);
		}
	}
}
