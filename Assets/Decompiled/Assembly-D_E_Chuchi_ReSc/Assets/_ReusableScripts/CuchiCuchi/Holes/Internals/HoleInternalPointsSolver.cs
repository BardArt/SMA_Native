using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Sistemas;
using Assets._ReusableScripts.Globales.Updater;
using Unity.Profiling;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals
{
	public class HoleInternalPointsSolver : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		[Obsolete]
		public class ConfigElastic
		{
			[Range(1f, 10f)]
			public int loops = 4;

			public float rootSmoothTime = 0.1f;

			public float previusSmoothTime = 0.1f;

			public float nextSmoothTime = 0.1f;

			public float collisionForce = 20f;
		}

		[Obsolete]
		public ConfigElastic configElastic = new ConfigElastic();

		[SerializeReference]
		private List<HoleInternal> m_users = new List<HoleInternal>();

		private SistemaLocalDePuntosElasticosDeInternal m_sistema;

		private static ProfilerMarker PRESOLVE = new ProfilerMarker("HoleInternalPointsSolver.PreSolving");

		private static ProfilerMarker SOLVE = new ProfilerMarker("HoleInternalPointsSolver.Solve");

		private static ProfilerMarker POSTSOLVE = new ProfilerMarker("HoleInternalPointsSolver.PostSolve");

		private static ProfilerMarker ELASTICS = new ProfilerMarker("HoleInternalPointsSolver.Elastics");

		private static ProfilerMarker PENETRATIONS = new ProfilerMarker("HoleInternalPointsSolver.Penetraciones");

		public sealed override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.yieldFixedUpdate1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_sistema = this.GetComponentNotNull<SistemaLocalDePuntosElasticosDeInternal>();
			m_sistema.FastInitiate();
			m_sistema.OnIteration += M_sistema_OnIteration;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_sistema != null)
			{
				m_sistema.OnIteration -= M_sistema_OnIteration;
			}
		}

		public void Add(HoleInternal user)
		{
			if (!base.isAwaken)
			{
				throw new InvalidOperationException();
			}
			m_users.Add(user);
			for (int i = 0; i < user.elasticPuntos.Count; i++)
			{
				HoleInternal.ElasticInternalPoint user2 = user.elasticPuntos[i];
				m_sistema.AddUser(user2);
			}
		}

		public void Remove(HoleInternal user)
		{
			if (!base.isAwaken)
			{
				throw new InvalidOperationException();
			}
			m_users.Remove(user);
		}

		public override void OnUpdateEvent1()
		{
			for (int i = 0; i < m_users.Count; i++)
			{
				m_users[i].PreSolving();
			}
			SystemSolve();
			for (int j = 0; j < m_users.Count; j++)
			{
				m_users[j].PostSolve();
			}
		}

		private void SystemSolve()
		{
			for (int i = 0; i < m_users.Count; i++)
			{
				m_users[i].SolvePuntoPenetration();
			}
			m_sistema.ScheduleAndCompleteIterations();
		}

		private void M_sistema_OnIteration()
		{
			for (int i = 0; i < m_users.Count; i++)
			{
				m_users[i].SolveElasticPuntoPenetration(m_sistema.configElastic.loops);
			}
		}
	}
}
