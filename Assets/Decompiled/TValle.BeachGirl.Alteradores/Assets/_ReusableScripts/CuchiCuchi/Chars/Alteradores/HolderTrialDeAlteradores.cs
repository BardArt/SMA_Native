using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public abstract class HolderTrialDeAlteradores<T_Alterador_a, T_Alterador_b, T_Alterador_c> : HolderDualDeAlteradores<T_Alterador_a, T_Alterador_b> where T_Alterador_a : Alterador where T_Alterador_b : Alterador where T_Alterador_c : Alterador
	{
		[CoolArrayItem(false, false)]
		[SerializeField]
		private List<T_Alterador_c> m_alteradoresC = new List<T_Alterador_c>();

		public List<T_Alterador_c> alteradoresC => m_alteradoresC;

		protected abstract GlobalUpdater.UpdateType? updateTypeC { get; }

		public sealed override int updateEvent3Index
		{
			get
			{
				if (updateTypeC.HasValue)
				{
					return (int)updateTypeC.Value;
				}
				return -1;
			}
		}

		protected override void InstanciarAlteradores()
		{
			base.InstanciarAlteradores();
			InstanciarAlteradoresC(m_alteradoresC);
		}

		public override void ObtenerAlteradores(List<Alterador> resultado)
		{
			base.ObtenerAlteradores(resultado);
			foreach (T_Alterador_c item in m_alteradoresC)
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
			return m_alteradoresC.FirstOrDefault((T_Alterador_c a) => a.nombre == nombre);
		}

		protected abstract void InstanciarAlteradoresC(List<T_Alterador_c> resultado);

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			if (!updateTypeC.HasValue || updateTypeC == updateType)
			{
				UpdateAlteradores(m_alteradoresC);
			}
		}

		public override void OnUpdateEvent3()
		{
			UpdateAlteradores(m_alteradoresC);
		}
	}
}
