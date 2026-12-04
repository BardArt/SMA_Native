using System;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public abstract class IKCharacter : AnimatorCharacter
	{
		public bool ik = true;

		public bool ikPhysics = true;

		private IIKUpdater m_IIKUpdater;

		private bool? ikDef;

		private bool? ikPhysicsDef;

		public sealed override int updateEvent6Index => 0;

		protected override GlobalUpdater.UpdateType postProcesadoDeAnimacionresEvento
		{
			get
			{
				switch (GlobalUpdater.instancia.tipoDeFixedUpdate)
				{
				case GlobalUpdater.TipoDeFixedUpdate.normal:
				case GlobalUpdater.TipoDeFixedUpdate.alFinal:
					return GlobalUpdater.UpdateType.afterAnimationConstraints;
				case GlobalUpdater.TipoDeFixedUpdate.despuesDeIKs:
					return GlobalUpdater.UpdateType.afterPhyscisConstraints;
				default:
					throw new ArgumentOutOfRangeException(GlobalUpdater.instancia.tipoDeFixedUpdate.ToString());
				}
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IIKUpdater = GetComponentEnRoot<IIKUpdater>();
		}

		public sealed override void OnUpdateEvent6()
		{
			if (m_IIKUpdater != null)
			{
				if (!ikDef.HasValue)
				{
					ikDef = m_IIKUpdater.ikEnabled;
				}
				if (!ikPhysicsDef.HasValue)
				{
					ikPhysicsDef = m_IIKUpdater.physicsIKEnabled;
				}
				if (ikDef.Value != ik)
				{
					ikDef = ik;
					m_IIKUpdater.ikEnabled = ik;
				}
				if (ikPhysicsDef.Value != ikPhysics)
				{
					ikPhysicsDef = ikPhysics;
					m_IIKUpdater.physicsIKEnabled = ikPhysics;
				}
			}
		}
	}
}
