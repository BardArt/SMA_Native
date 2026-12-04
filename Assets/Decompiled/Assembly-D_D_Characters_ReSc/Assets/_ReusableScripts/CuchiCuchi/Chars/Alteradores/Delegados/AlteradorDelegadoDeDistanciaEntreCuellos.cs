using System;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Delegados
{
	public sealed class AlteradorDelegadoDeDistanciaEntreCuellos : CustomUpdatedMonobehaviourBase
	{
		public float mod = 1f;

		private IIKUpdater m_IIKUpdater;

		private Transform m_cuello1;

		private Transform m_cuello2;

		private Vector3 m_posicionInicialDeNeck2;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IIKUpdater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_IIKUpdater == null)
			{
				throw new ArgumentNullException("m_IIKUpdater", "m_IIKUpdater null reference.");
			}
			Animator bodyAnimator = this.GetRoot().bodyAnimator;
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			m_cuello1 = instance.ObtenerHueso(instance.NeckTwist01, bodyAnimator);
			m_cuello2 = instance.ObtenerHueso(instance.NeckTwist02, bodyAnimator);
			if (m_cuello1 == null)
			{
				throw new ArgumentNullException("m_cuello1", "m_cuello1 null reference.");
			}
			if (m_cuello2 == null)
			{
				throw new ArgumentNullException("m_cuello2", "m_cuello2 null reference.");
			}
			m_posicionInicialDeNeck2 = m_cuello2.localPosition;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_IIKUpdater.onFixedTransforms += M_IIKUpdater_iKsFixedTransforms;
			m_IIKUpdater.onAllIKsUpdating += M_IIKUpdater_iKsUpdating;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_IIKUpdater != null)
			{
				m_IIKUpdater.onFixedTransforms -= M_IIKUpdater_iKsFixedTransforms;
				m_IIKUpdater.onAllIKsUpdating -= M_IIKUpdater_iKsUpdating;
			}
		}

		private void M_IIKUpdater_iKsFixedTransforms(IIKUpdater obj)
		{
			m_cuello2.localPosition = m_posicionInicialDeNeck2;
		}

		private void M_IIKUpdater_iKsUpdating(IIKUpdater obj)
		{
			if (mod != 1f)
			{
				Vector3 vector = m_cuello2.position - m_cuello1.position;
				_ = vector.magnitude;
				m_cuello2.position = m_cuello1.position + vector * mod;
			}
		}
	}
}
