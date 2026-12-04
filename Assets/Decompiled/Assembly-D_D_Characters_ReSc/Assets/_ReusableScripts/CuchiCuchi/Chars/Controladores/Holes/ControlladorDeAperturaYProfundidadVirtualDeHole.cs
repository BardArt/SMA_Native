using System;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Controladores.Holes
{
	public abstract class ControlladorDeAperturaYProfundidadVirtualDeHole : CustomUpdatedMonobehaviourBase
	{
		public float ownMotionModificador = 1f;

		[NonSerialized]
		[Obsolete("controlado por internals", true)]
		public float ownProfundidadModificador = 1f;

		public float ownAnchuraModificador = 1f;

		[SerializeField]
		private ModificableDeFloat m_promedioDeMotion = new ModificableDeFloat(0f);

		[Obsolete("controlado por internals", true)]
		private ModificableDeFloat m_promedioDeProfundidad = new ModificableDeFloat(0f);

		[SerializeField]
		private ModificableDeFloat m_promedioDeAnchura = new ModificableDeFloat(0f);

		[SerializeField]
		private ModificableDeFloat m_modificableDeMotion = new ModificableDeFloat(1f);

		[Obsolete("controlado por internals", true)]
		private ModificableDeFloat m_modificableDeProfundidad = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_modificableDeAnchura = new ModificableDeFloat(1f);

		protected abstract BoneStretchedChain hole { get; }

		public ModificableDeFloat promedioDeMotion => m_promedioDeMotion;

		[Obsolete("controlado por internals", true)]
		public ModificableDeFloat promedioDeProfundidad => m_promedioDeProfundidad;

		public ModificableDeFloat promedioDeAnchura => m_promedioDeAnchura;

		public ModificableDeFloat modificableDeMotion => m_modificableDeMotion;

		[Obsolete("controlado por internals", true)]
		public ModificableDeFloat modificableDeProfundidad => m_modificableDeProfundidad;

		public ModificableDeFloat modificableDeAnchura => m_modificableDeAnchura;

		public override int updateEvent1Index => 2;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (hole == null)
			{
				throw new ArgumentNullException("hole", "hole null reference.");
			}
		}

		public override void OnUpdateEvent1()
		{
			float maxMotionPerSecVirtual = m_promedioDeMotion.PromediarSinValor() * m_modificableDeMotion.ModificarValor(ownMotionModificador);
			float maxAnchuraVirtual = m_promedioDeAnchura.PromediarSinValor() * m_modificableDeAnchura.ModificarValor(ownAnchuraModificador);
			hole.holeConfig.maxAnchuraVirtual = maxAnchuraVirtual;
			hole.holeConfig.maxMotionPerSecVirtual = maxMotionPerSecVirtual;
		}
	}
}
