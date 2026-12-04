using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous
{
	public abstract class MatrixFollowerGlobalUpdaterEvents : MatrixFollowerBase
	{
		[SerializeField]
		protected bool m_CustomUpdate;

		[SerializeField]
		protected GlobalUpdater.UpdateType m_Update = GlobalUpdater.UpdateType.afterAnimationConstraints;

		public sealed override string aplicarButtonString => "Aplicar UpdateType";

		public sealed override int updateEvent1Index
		{
			get
			{
				if (!m_CustomUpdate)
				{
					return (int)m_Update;
				}
				return -1;
			}
		}

		public sealed override void OnUpdateEvent1()
		{
			Follow();
		}

		protected sealed override void OnAplicar()
		{
			base.OnAplicar();
			ActualizarEventos();
		}

		public virtual void ActualizarEventos()
		{
			ReSubscribeToGlobalUpdater();
		}
	}
}
