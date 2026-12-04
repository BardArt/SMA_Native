using System;
using System.Collections.Generic;
using Assets.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.Abstracts
{
	public abstract class LinearBoneChainBase : ChainStretched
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

				public ActualLocal(LinearBoneChainBase owner)
					: base(owner)
				{
				}

				public void Actializar()
				{
					m_centroDePuntos = Vector3.zero;
					for (int i = 0; i < m_owner.puntosBase.Count; i++)
					{
						RecalculableJointBase recalculableJointBase = m_owner.puntosBase[i];
						m_centroDePuntos += recalculableJointBase.targetBodyTransform.localPosition;
					}
					m_centroDePuntos /= (float)m_owner.puntosBase.Count;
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

				public InicialesLocal(LinearBoneChainBase owner)
					: base(owner)
				{
				}

				[Obsolete]
				public Vector3 ObtenerCentroDePuntosInicialActual()
				{
					Vector3 zero = Vector3.zero;
					for (int i = 0; i < m_owner.puntosBase.Count; i++)
					{
						RecalculableJointBase recalculableJointBase = m_owner.puntosBase[i];
						zero += recalculableJointBase.distancesAdmin.WorldSpaceJointTargetPoint();
					}
					zero /= (float)m_owner.puntosBase.Count;
					return m_owner.transform.InverseTransformPoint(zero);
				}

				public void Actializar()
				{
					Vector3 zero = Vector3.zero;
					for (int i = 0; i < m_owner.puntosBase.Count; i++)
					{
						RecalculableJointBase recalculableJointBase = m_owner.puntosBase[i];
						zero += recalculableJointBase.distancesAdmin.WorldSpaceJointTargetPoint();
					}
					zero /= (float)m_owner.puntosBase.Count;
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
				protected LinearBoneChainBase m_owner;

				public Base(LinearBoneChainBase owner)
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

			private LinearBoneChainBase m_owner;

			[SerializeField]
			private ActualLocal m_posicionesLocales;

			[SerializeField]
			private InicialesLocal m_posicionesLocalesIniciales;

			public bool initiated => m_owner != null;

			public ActualLocal posicionesLocales => m_posicionesLocales;

			public InicialesLocal posicionesLocalesIniciales => m_posicionesLocalesIniciales;

			public LinearBoneChainBase owner => m_owner;

			public EstadoDePuntos(LinearBoneChainBase owner)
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
		protected EstadoDePuntos m_EstadoDePuntos;

		public abstract IReadOnlyList<RecalculableJointBase> puntosBase { get; }

		public int Count => puntosBase.Count;

		public EstadoDePuntos estadoDePuntos => m_EstadoDePuntos;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_EstadoDePuntos = new EstadoDePuntos(this);
		}

		public sealed override void OnUpdateEvent1()
		{
			estadoDePuntos.posicionesLocales.Actializar();
		}

		private void OnDrawGizmosSelected()
		{
			if (Application.isPlaying)
			{
				EstadoDePuntos estadoDePuntos = m_EstadoDePuntos;
				if (estadoDePuntos.initiated)
				{
					Vector3 centroDePuntos = estadoDePuntos.posicionesLocales.centroDePuntos;
					Vector3 centroDePuntos2 = estadoDePuntos.posicionesLocalesIniciales.centroDePuntos;
					Gizmos.color = Color.green;
					Gizmos.matrix = base.transform.localToWorldMatrix;
					Gizmos.DrawSphere(centroDePuntos, 0.002f);
					Gizmos.color = Color.red;
					Gizmos.DrawSphere(centroDePuntos2, 0.001f);
				}
			}
		}
	}
}
