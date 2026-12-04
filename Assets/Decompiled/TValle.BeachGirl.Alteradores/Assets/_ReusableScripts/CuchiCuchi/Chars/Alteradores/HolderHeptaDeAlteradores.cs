using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	[Obsolete]
	public abstract class HolderHeptaDeAlteradores<T_Alterador_a, T_Alterador_b, T_Alterador_c, T_Alterador_d, T_Alterador_e, T_Alterador_f, T_Alterador_g> : HolderHexaDeAlteradores<T_Alterador_a, T_Alterador_b, T_Alterador_c, T_Alterador_d, T_Alterador_e, T_Alterador_f> where T_Alterador_a : Alterador where T_Alterador_b : Alterador where T_Alterador_c : Alterador where T_Alterador_d : Alterador where T_Alterador_e : Alterador where T_Alterador_f : Alterador where T_Alterador_g : Alterador
	{
		[CoolArrayItem(false, false)]
		[SerializeField]
		private List<T_Alterador_g> m_alteradoresG = new List<T_Alterador_g>();

		public List<T_Alterador_g> alteradoresG => m_alteradoresG;

		public override void ObtenerAlteradores(List<Alterador> resultado)
		{
			base.ObtenerAlteradores(resultado);
			foreach (T_Alterador_g item in m_alteradoresG)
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
			return m_alteradoresG.FirstOrDefault((T_Alterador_g a) => a.nombre == nombre);
		}

		protected override void InstanciarAlteradores()
		{
			base.InstanciarAlteradores();
			InstanciarAlteradoresF(m_alteradoresG);
		}

		protected abstract void InstanciarAlteradoresF(List<T_Alterador_g> resultado);

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			UpdateAlteradores(m_alteradoresG);
		}
	}
}
