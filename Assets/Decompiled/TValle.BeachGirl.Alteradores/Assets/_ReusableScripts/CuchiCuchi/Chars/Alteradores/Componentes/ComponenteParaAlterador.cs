using System;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes
{
	public abstract class ComponenteParaAlterador<TAlterador> : ComponenteParaAlterador where TAlterador : Alterador
	{
		protected readonly TAlterador alterador;

		protected ComponenteParaAlterador(TAlterador alterador)
		{
			if (alterador == null)
			{
				throw new ArgumentNullException("alterador", "alterador null reference.");
			}
			this.alterador = alterador;
			alterador.AddComponente(this);
			Init(alterador);
		}

		protected abstract void Init(TAlterador alterador);
	}
	public abstract class ComponenteParaAlterador : IComponenteParaAlteradorEventos
	{
		[NonSerialized]
		private bool m_flagResetedToStart;

		void IComponenteParaAlteradorEventos.OnStart()
		{
			OnStart();
		}

		bool IComponenteParaAlteradorEventos.IsChanged()
		{
			if (m_flagResetedToStart)
			{
				m_flagResetedToStart = false;
				return true;
			}
			return IsChanged();
		}

		bool IComponenteParaAlteradorEventos.Updating()
		{
			return Updating();
		}

		void IComponenteParaAlteradorEventos.Apply()
		{
			Apply();
		}

		void IComponenteParaAlteradorEventos.Applyed()
		{
			Applyed();
		}

		void IComponenteParaAlteradorEventos.Updated()
		{
			Updated();
		}

		void IComponenteParaAlteradorEventos.SaveChanges()
		{
			SaveChanges();
		}

		void IComponenteParaAlteradorEventos.ResetToStart()
		{
			ResetToStart();
			m_flagResetedToStart = true;
		}

		void IComponenteParaAlteradorEventos.Destroyed(bool quitting)
		{
			Destroyed(quitting);
		}

		protected abstract void OnStart();

		protected abstract bool Updating();

		protected abstract bool IsChanged();

		protected abstract void Apply();

		protected abstract void Applyed();

		protected abstract void SaveChanges();

		protected abstract void Updated();

		protected abstract void ResetToStart();

		protected abstract void Destroyed(bool quitting);
	}
}
