using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public abstract class HolderTetraDeAlteradores<T_Alterador_a, T_Alterador_b, T_Alterador_c, T_Alterador_d> : HolderTrialDeAlteradores<T_Alterador_a, T_Alterador_b, T_Alterador_c> where T_Alterador_a : Alterador where T_Alterador_b : Alterador where T_Alterador_c : Alterador where T_Alterador_d : Alterador
	{
		[CoolArrayItem(false, false)]
		[SerializeField]
		private List<T_Alterador_d> m_alteradoresD = new List<T_Alterador_d>();

		public List<T_Alterador_d> alteradoresD => m_alteradoresD;

		protected abstract GlobalUpdater.UpdateType? updateTypeD { get; }

		public sealed override int updateEvent4Index
		{
			get
			{
				if (updateTypeD.HasValue)
				{
					return (int)updateTypeD.Value;
				}
				return -1;
			}
		}

		public override void ObtenerAlteradores(List<Alterador> resultado)
		{
			base.ObtenerAlteradores(resultado);
			foreach (T_Alterador_d item in m_alteradoresD)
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
			return m_alteradoresD.FirstOrDefault((T_Alterador_d a) => a.nombre == nombre);
		}

		protected override void InstanciarAlteradores()
		{
			base.InstanciarAlteradores();
			InstanciarAlteradoresD(m_alteradoresD);
		}

		protected abstract void InstanciarAlteradoresD(List<T_Alterador_d> resultado);

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			if (!updateTypeD.HasValue || updateTypeD == updateType)
			{
				UpdateAlteradores(m_alteradoresD);
			}
		}

		public override void OnUpdateEvent4()
		{
			base.OnUpdateEvent4();
			UpdateAlteradores(m_alteradoresD);
		}
	}
}
