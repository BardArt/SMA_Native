using System;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Holes.Controlladores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.Holes
{
	public abstract class OrganHoleController : AplicableBehaviour, IHoleDesgastable, IHoleDesgastableDebug
	{
		[Serializable]
		protected class OwnModificadores
		{
			public OwnModificadore motion = new OwnModificadore();

			public OwnModificadore profundidad = new OwnModificadore();

			public OwnModificadore anchura = new OwnModificadore();

			public void Init(OrganHoleController owner)
			{
				motion.minimo = owner.m_desgasteDeMotion.modificables.minimo.ObtenerModificadorNotNull(owner);
				motion.sumable = owner.m_desgasteDeMotion.modificables.sumable.ObtenerModificadorNotNull(owner);
				motion.modificable = owner.m_desgasteDeMotion.modificables.modificable.ObtenerModificadorNotNull(owner);
				profundidad.minimo = owner.m_desgasteDeProfundidad.modificables.minimo.ObtenerModificadorNotNull(owner);
				profundidad.sumable = owner.m_desgasteDeProfundidad.modificables.sumable.ObtenerModificadorNotNull(owner);
				profundidad.modificable = owner.m_desgasteDeProfundidad.modificables.modificable.ObtenerModificadorNotNull(owner);
				anchura.minimo = owner.m_desgasteDeAnchura.modificables.minimo.ObtenerModificadorNotNull(owner);
				anchura.sumable = owner.m_desgasteDeAnchura.modificables.sumable.ObtenerModificadorNotNull(owner);
				anchura.modificable = owner.m_desgasteDeAnchura.modificables.modificable.ObtenerModificadorNotNull(owner);
			}

			public void Destroy()
			{
				motion.minimo?.TryRemoverDeOwner();
				motion.sumable?.TryRemoverDeOwner();
				motion.modificable?.TryRemoverDeOwner();
				profundidad.minimo?.TryRemoverDeOwner();
				profundidad.sumable?.TryRemoverDeOwner();
				profundidad.modificable?.TryRemoverDeOwner();
				anchura.minimo?.TryRemoverDeOwner();
				anchura.sumable?.TryRemoverDeOwner();
				anchura.modificable?.TryRemoverDeOwner();
			}
		}

		[Serializable]
		protected class OwnModificadore
		{
			public ModificadorDeFloat minimo;

			public ModificadorDeFloat sumable;

			public ModificadorDeFloat modificable;
		}

		[Serializable]
		public class DesgasteModificable
		{
			[SerializeField]
			private ModificableDeFloat m_minimo = new ModificableDeFloat(0f);

			[SerializeField]
			private ModificableDeFloat m_sumable = new ModificableDeFloat(0f);

			[SerializeField]
			private ModificableDeFloat m_modificable = new ModificableDeFloat(1f);

			public ModificableDeFloat minimo => m_minimo;

			public ModificableDeFloat sumable => m_sumable;

			public ModificableDeFloat modificable => m_modificable;
		}

		[Serializable]
		public class Desgaste : IDesgastable
		{
			[SerializeField]
			[ReadOnlyUI]
			private float m_currentDesgasteMinimo;

			[SerializeField]
			[ReadOnlyUI]
			private float m_currentDesgasteAI;

			[SerializeField]
			[ReadOnlyUI]
			private float m_currentDesgaste;

			public DesgasteModificable modificables = new DesgasteModificable();

			public float currentMinimo => m_currentDesgasteMinimo;

			public float currentAI => m_currentDesgasteAI;

			public float current => m_currentDesgaste;

			public ModificableDeFloat minimo => modificables.minimo;

			public ModificableDeFloat sumable => modificables.sumable;

			public ModificableDeFloat modificable => modificables.modificable;

			public event Action<bool, Desgaste> onDesgasteChanged;

			internal void UpdateDesgaste(bool force = false)
			{
				CalcularDesgastes(out var desgasteMinimo, out var desgasteActual, out var desgasteLimpio);
				if (force || !ExtendedMonoBehaviour.AlmostEqual(desgasteActual, m_currentDesgaste))
				{
					m_currentDesgasteMinimo = desgasteMinimo;
					m_currentDesgasteAI = desgasteLimpio;
					m_currentDesgaste = desgasteActual;
					this.onDesgasteChanged?.Invoke(force, this);
				}
			}

			public void CalcularDesgastes(out float desgasteMinimo, out float desgasteActual, out float desgasteLimpio)
			{
				desgasteMinimo = Mathf.Clamp01(modificables.minimo.AdicinarValorIncluyendo(0f));
				desgasteActual = Mathf.Clamp01(modificables.sumable.AdicinarValorIncluyendo(desgasteMinimo));
				desgasteActual = Mathf.Clamp01(modificables.modificable.ModificarValor(desgasteActual));
				desgasteLimpio = Mathf.InverseLerp(desgasteMinimo, 1f, desgasteActual);
			}
		}

		[SerializeField]
		private Desgaste m_desgasteDeMotion = new Desgaste();

		[SerializeField]
		private Desgaste m_desgasteDeProfundidad = new Desgaste();

		[SerializeField]
		private Desgaste m_desgasteDeAnchura = new Desgaste();

		[SerializeField]
		private HoleDesgasteCalcule m_HoleDesgasteCalcule = new HoleDesgasteCalcule();

		[SerializeField]
		private HoleProfundidadDesgasteCalcule m_HoleProfundidadDesgasteCalcule = new HoleProfundidadDesgasteCalcule();

		[SerializeField]
		private HoleAnchuraDesgasteCalcule m_HoleAnchuraDesgasteCalcule = new HoleAnchuraDesgasteCalcule();

		[SerializeField]
		protected OwnModificadores m_OwnModificadores = new OwnModificadores();

		[Obsolete("", true)]
		private ModificableDeFloat m_minimoSumableDeDesgaste = new ModificableDeFloat(0f);

		[Obsolete("", true)]
		private ModificableDeFloat m_minimoModificableDeDesgaste = new ModificableDeFloat(1f);

		[Obsolete("", true)]
		private ModificableDeFloat m_sumableDeDesgaste = new ModificableDeFloat(0f);

		[Obsolete("", true)]
		private ModificableDeFloat m_modificableDeDesgaste = new ModificableDeFloat(1f);

		[Obsolete("", true)]
		private float m_currentDesgasteMinimo;

		[Obsolete("", true)]
		private float m_currentDesgasteAI;

		[Obsolete("", true)]
		private float m_currentSumaDeDesgaste;

		[Obsolete("", true)]
		private float m_lastSumaDeDesgaste;

		public IDesgastable motion => m_desgasteDeMotion;

		public IDesgastable profundidad => m_desgasteDeProfundidad;

		public IDesgastable anchura => m_desgasteDeAnchura;

		public Desgaste desgasteDeMotion => m_desgasteDeMotion;

		public Desgaste desgasteDeProfundidad => m_desgasteDeProfundidad;

		public Desgaste desgasteDeAnchura => m_desgasteDeAnchura;

		public abstract HoleController holeController { get; }

		public HoleDesgasteCalcule holeDesgasteCalcule => m_HoleDesgasteCalcule;

		public HoleProfundidadDesgasteCalcule holeProfundidadDesgasteCalcule => m_HoleProfundidadDesgasteCalcule;

		public HoleAnchuraDesgasteCalcule holeAnchuraDesgasteCalcule => m_HoleAnchuraDesgasteCalcule;

		public bool penetratedByHero
		{
			get
			{
				if (holeController.hole.isPenetrated)
				{
					return holeController.hole.penetraciones.currentHits.Contiene(MainChar.current);
				}
				return false;
			}
		}

		[Obsolete("", true)]
		public ModificableDeFloat minimoSumableDeDesgaste => m_minimoSumableDeDesgaste;

		[Obsolete("", true)]
		public ModificableDeFloat minimoModificableDeDesgaste => m_minimoModificableDeDesgaste;

		[Obsolete("", true)]
		public ModificableDeFloat sumable => m_sumableDeDesgaste;

		[Obsolete("", true)]
		public ModificableDeFloat modificable => m_modificableDeDesgaste;

		[Obsolete("", true)]
		public float current => desgasteWeight;

		[Obsolete("", true)]
		public float desgasteWeight { get; }

		[Obsolete("", true)]
		public float currentDesgaste => desgasteVisualWeight;

		[Obsolete("", true)]
		public float currentAI => desgasteAIWeight;

		[Obsolete("", true)]
		public float desgasteVisualPorDefectoWeight => m_currentDesgasteMinimo;

		[Obsolete("", true)]
		public float desgasteVisualWeight => m_currentSumaDeDesgaste;

		[Obsolete("", true)]
		public float desgasteAIWeight => m_currentDesgasteAI;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_HoleDesgasteCalcule.Init(this);
			m_HoleProfundidadDesgasteCalcule.Init(this);
			m_HoleAnchuraDesgasteCalcule.Init(this);
			m_OwnModificadores.Init(this);
			m_desgasteDeMotion.onDesgasteChanged += OnDesgasteMotionChanged;
			m_desgasteDeProfundidad.onDesgasteChanged += OnDesgasteProfundidadChanged;
			m_desgasteDeAnchura.onDesgasteChanged += OnDesgasteAnchuraChanged;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_OwnModificadores.Destroy();
		}

		protected virtual void UpdateDesgaste(bool force = false)
		{
			m_desgasteDeMotion.UpdateDesgaste(force);
			m_desgasteDeProfundidad.UpdateDesgaste(force);
			m_desgasteDeAnchura.UpdateDesgaste(force);
		}

		protected abstract void OnDesgasteMotionChanged(bool force, Desgaste desgaste);

		protected abstract void OnDesgasteProfundidadChanged(bool force, Desgaste desgaste);

		protected abstract void OnDesgasteAnchuraChanged(bool force, Desgaste desgaste);

		[Obsolete("", true)]
		public void CalcularDesgastes(out float desgasteMinimo, out float desgaste, out float desgasteLimpio)
		{
			desgasteMinimo = Mathf.Clamp01(m_minimoSumableDeDesgaste.AdicinarValorIncluyendo(0f));
			desgasteMinimo = Mathf.Clamp01(m_minimoModificableDeDesgaste.ModificarValor(desgasteMinimo));
			desgaste = Mathf.Clamp01(m_sumableDeDesgaste.AdicinarValorIncluyendo(desgasteMinimo));
			desgaste = Mathf.Clamp01(m_modificableDeDesgaste.ModificarValor(desgaste));
			desgasteLimpio = Mathf.InverseLerp(desgasteMinimo, 1f, desgaste);
		}

		[Obsolete("", true)]
		protected virtual void OnDesgasteChanged(bool force = false)
		{
		}

		void IHoleDesgastableDebug.SumarMotion(float value)
		{
			m_OwnModificadores.motion.sumable.valor.valor = value;
		}

		void IHoleDesgastableDebug.SumarProfundidad(float value)
		{
			m_OwnModificadores.profundidad.sumable.valor.valor = value;
		}

		void IHoleDesgastableDebug.SumarAnchura(float value)
		{
			m_OwnModificadores.anchura.sumable.valor.valor = value;
		}
	}
}
