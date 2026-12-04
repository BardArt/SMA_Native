using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public abstract class HolderDeAlteradores<T_Alterador> : HolderDeAlteradores where T_Alterador : Alterador
	{
		[SerializeField]
		private List<T_Alterador> m_alteradores = new List<T_Alterador>();

		public IReadOnlyList<T_Alterador> alteradores => m_alteradores;

		protected abstract GlobalUpdater.UpdateType updateType { get; }

		public sealed override int updateEvent1Index => (int)updateType;

		public override void OnUpdateEvent1()
		{
			UpdateAlteradores(m_alteradores);
		}

		protected override void AwakeUnityEvent()
		{
			m_alteradores.Clear();
			base.AwakeUnityEvent();
		}

		public override void ObtenerAlteradores(List<Alterador> resultado)
		{
			foreach (T_Alterador alteradore in m_alteradores)
			{
				resultado.Add(alteradore);
			}
		}

		public override Alterador FindAlterador(string nombre)
		{
			return m_alteradores.FirstOrDefault((T_Alterador a) => a.nombre == nombre);
		}

		protected override void InstanciarAlteradores()
		{
			if (!m_instanciando || m_instanciado)
			{
				throw new InvalidOperationException();
			}
			InstanciarAlteradores(m_alteradores);
		}

		protected abstract void InstanciarAlteradores(List<T_Alterador> resultado);
	}
	public abstract class HolderDeAlteradores : CustomUpdatedMonobehaviourBase
	{
		[NonSerialized]
		protected bool m_instanciando;

		[NonSerialized]
		protected bool m_instanciado;

		private List<Alterador> temp = new List<Alterador>();

		public bool instanciado => m_instanciado;

		public abstract void ObtenerAlteradores(List<Alterador> resultado);

		public abstract Alterador FindAlterador(string nombre);

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (quitting)
			{
				return;
			}
			try
			{
				ObtenerAlteradores(temp);
				for (int i = 0; i < temp.Count; i++)
				{
					((IAlteradorEventsInterface)temp[i])?.Destroyed(quitting);
				}
			}
			finally
			{
				temp.Clear();
			}
		}

		public void ForzarAlteradoresToStart()
		{
			if (!m_instanciado)
			{
				throw new InvalidOperationException("no se puede forzar star en alteradores si nestos ser instanciados, y estos son instanciados segun los eventos de load apariencia del character");
			}
			try
			{
				ObtenerAlteradores(temp);
				for (int i = 0; i < temp.Count; i++)
				{
					IAlteradorEventsInterface alteradorEventsInterface = temp[i];
					if (!alteradorEventsInterface.stared)
					{
						alteradorEventsInterface.Start();
					}
				}
			}
			finally
			{
				temp.Clear();
			}
		}

		public void Instanciar()
		{
			if (!m_instanciado)
			{
				m_instanciando = true;
				InstanciarAlteradores();
				m_instanciado = true;
				m_instanciando = false;
			}
		}

		protected void UpdateAlteradores<T_Alterador>(IList<T_Alterador> alteradores) where T_Alterador : Alterador
		{
			UpdatingAlteradores();
			for (int i = 0; i < alteradores.Count; i++)
			{
				IAlteradorEventsInterface alteradorEventsInterface = alteradores[i];
				if (!alteradorEventsInterface.stared)
				{
					alteradorEventsInterface.Start();
				}
				alteradorEventsInterface.Update();
			}
		}

		protected virtual void UpdatingAlteradores()
		{
		}

		protected abstract void InstanciarAlteradores();

		[Obsolete("", true)]
		public static string GetAlteradorName(Side side, string nameBase)
		{
			switch (side)
			{
			case Side.none:
				return nameBase;
			case Side.L:
			case Side.R:
			case Side.F:
			case Side.B:
				return nameBase + side;
			default:
				throw new ArgumentOutOfRangeException(side.ToString());
			}
		}

		public virtual void OnMissingInMap(IReadOnlyDictionary<string, Alterador> missing)
		{
		}
	}
}
