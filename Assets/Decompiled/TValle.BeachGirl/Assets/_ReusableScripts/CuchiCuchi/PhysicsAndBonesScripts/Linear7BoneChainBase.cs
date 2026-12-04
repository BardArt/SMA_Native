using System;
using System.Collections.Generic;
using Assets.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public abstract class Linear7BoneChainBase : ChainStretched
	{
		[Serializable]
		public class EstadoDePuntos
		{
			[Serializable]
			public class ActualLocal : Base
			{
				[SerializeField]
				private Vector3 m_centroDePuntos;

				public Vector3 centroDePuntos => m_centroDePuntos;

				public ActualLocal(Linear7BoneChainBase owner)
					: base(owner)
				{
				}

				public void Actializar()
				{
					m_centroDePuntos = Vector3.zero;
					m_centroDePuntos += m_owner._000Base.otherBody.transform.localPosition;
					m_centroDePuntos += m_owner._001Base.otherBody.transform.localPosition;
					m_centroDePuntos += m_owner._002Base.otherBody.transform.localPosition;
					m_centroDePuntos += m_owner._003Base.otherBody.transform.localPosition;
					m_centroDePuntos += m_owner._004Base.otherBody.transform.localPosition;
					m_centroDePuntos += m_owner._005Base.otherBody.transform.localPosition;
					m_centroDePuntos += m_owner._006Base.otherBody.transform.localPosition;
					m_centroDePuntos /= 7f;
				}

				public override void CopiarA(Base other)
				{
					((ActualLocal)other).m_centroDePuntos = m_centroDePuntos;
				}
			}

			[Serializable]
			public class InicialesLocal : Base
			{
				[SerializeField]
				private Vector3 m_centroDePuntos;

				public Vector3 centroDePuntos => m_centroDePuntos;

				public InicialesLocal(Linear7BoneChainBase owner)
					: base(owner)
				{
				}

				[Obsolete]
				public Vector3 ObtenerCentroDePuntosInicialActual()
				{
					Vector3 zero = Vector3.zero;
					zero += m_owner._000Base.jointDistancesAdmin.WorldSpaceJointTargetPoint();
					zero += m_owner._001Base.jointDistancesAdmin.WorldSpaceJointTargetPoint();
					zero += m_owner._002Base.jointDistancesAdmin.WorldSpaceJointTargetPoint();
					zero += m_owner._003Base.jointDistancesAdmin.WorldSpaceJointTargetPoint();
					zero += m_owner._004Base.jointDistancesAdmin.WorldSpaceJointTargetPoint();
					zero += m_owner._005Base.jointDistancesAdmin.WorldSpaceJointTargetPoint();
					zero += m_owner._006Base.jointDistancesAdmin.WorldSpaceJointTargetPoint();
					zero /= 7f;
					return m_owner.transform.InverseTransformPoint(zero);
				}

				public void Actializar()
				{
					Vector3 zero = Vector3.zero;
					zero += m_owner._000Base.jointDistancesAdmin.WorldSpaceJointTargetPoint();
					zero += m_owner._001Base.jointDistancesAdmin.WorldSpaceJointTargetPoint();
					zero += m_owner._002Base.jointDistancesAdmin.WorldSpaceJointTargetPoint();
					zero += m_owner._003Base.jointDistancesAdmin.WorldSpaceJointTargetPoint();
					zero += m_owner._004Base.jointDistancesAdmin.WorldSpaceJointTargetPoint();
					zero += m_owner._005Base.jointDistancesAdmin.WorldSpaceJointTargetPoint();
					zero += m_owner._006Base.jointDistancesAdmin.WorldSpaceJointTargetPoint();
					zero /= 7f;
					m_centroDePuntos = m_owner.transform.InverseTransformPoint(zero);
				}

				public override void CopiarA(Base other)
				{
					((InicialesLocal)other).m_centroDePuntos = m_centroDePuntos;
				}
			}

			[Serializable]
			public abstract class Base
			{
				protected Linear7BoneChainBase m_owner;

				public Base(Linear7BoneChainBase owner)
				{
					if (owner == null)
					{
						throw new ArgumentNullException("owner", "owner null reference.");
					}
					m_owner = owner;
					OnInit();
				}

				protected virtual void OnInit()
				{
				}

				public abstract void CopiarA(Base other);
			}

			private Linear7BoneChainBase m_owner;

			[SerializeField]
			private ActualLocal m_posicionesLocales;

			[SerializeField]
			private InicialesLocal m_posicionesLocalesIniciales;

			public ActualLocal posicionesLocales => m_posicionesLocales;

			public InicialesLocal posicionesLocalesIniciales => m_posicionesLocalesIniciales;

			public Linear7BoneChainBase owner => m_owner;

			public EstadoDePuntos(Linear7BoneChainBase owner)
			{
				if (owner == null)
				{
					throw new ArgumentNullException("owner", "owner null reference.");
				}
				m_owner = owner;
				m_posicionesLocales = new ActualLocal(owner);
				m_posicionesLocalesIniciales = new InicialesLocal(owner);
			}

			public void CopiarA(EstadoDePuntos other)
			{
				try
				{
					m_posicionesLocales.CopiarA(other.m_posicionesLocales);
					m_posicionesLocalesIniciales.CopiarA(other.m_posicionesLocalesIniciales);
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

		[SerializeField]
		private EstadoDePuntos m_EstadoDePuntos;

		public abstract ChainPointStretcherJoint _000Base { get; }

		public abstract ChainPointStretcherJoint _001Base { get; }

		public abstract ChainPointStretcherJoint _002Base { get; }

		public abstract ChainPointStretcherJoint _003Base { get; }

		public abstract ChainPointStretcherJoint _004Base { get; }

		public abstract ChainPointStretcherJoint _005Base { get; }

		public abstract ChainPointStretcherJoint _006Base { get; }

		public abstract IList<ChainPointStretcherJoint> puntosBase { get; }

		public EstadoDePuntos estadoDePuntos => m_EstadoDePuntos;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_EstadoDePuntos = new EstadoDePuntos(this);
			m_EstadoDePuntos.posicionesLocalesIniciales.Actializar();
		}

		public override void OnUpdateEvent1()
		{
			estadoDePuntos.posicionesLocales.Actializar();
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
