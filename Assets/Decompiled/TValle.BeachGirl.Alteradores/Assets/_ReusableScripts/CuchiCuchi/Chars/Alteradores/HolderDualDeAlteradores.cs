using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public abstract class HolderDualDeAlteradores<T_Alterador_a, T_Alterador_b> : HolderDeAlteradores<T_Alterador_a> where T_Alterador_a : Alterador where T_Alterador_b : Alterador
	{
		[CoolArrayItem(false, false)]
		[SerializeField]
		private List<T_Alterador_b> m_alteradoresB = new List<T_Alterador_b>();

		public List<T_Alterador_b> alteradoresB => m_alteradoresB;

		protected abstract GlobalUpdater.UpdateType? updateTypeB { get; }

		public sealed override int updateEvent2Index
		{
			get
			{
				if (updateTypeB.HasValue)
				{
					return (int)updateTypeB.Value;
				}
				return -1;
			}
		}

		public override void ObtenerAlteradores(List<Alterador> resultado)
		{
			base.ObtenerAlteradores(resultado);
			foreach (T_Alterador_b item in m_alteradoresB)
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
			return m_alteradoresB.FirstOrDefault((T_Alterador_b a) => a.nombre == nombre);
		}

		protected override void InstanciarAlteradores()
		{
			base.InstanciarAlteradores();
			InstanciarAlteradoresB(m_alteradoresB);
		}

		protected abstract void InstanciarAlteradoresB(List<T_Alterador_b> resultado);

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			if (!updateTypeB.HasValue || updateTypeB == updateType)
			{
				UpdateAlteradores(m_alteradoresB);
			}
		}

		public override void OnUpdateEvent2()
		{
			UpdateAlteradores(m_alteradoresB);
		}
	}
}
