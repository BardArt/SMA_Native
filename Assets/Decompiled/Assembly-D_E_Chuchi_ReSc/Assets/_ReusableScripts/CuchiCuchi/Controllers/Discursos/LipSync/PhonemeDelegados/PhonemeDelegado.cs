using System;
using Assets.TValle.BeachGirl.Runtime;
using Assets._ReusableScripts.Controllers;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync.PhonemeDelegados
{
	public abstract class PhonemeDelegado : CustomUpdatedMonobehaviourBase, IPhonemeDelegado
	{
		public bool flagForceOnWeightChanded;

		[Range(0f, 1f)]
		public float weight;

		private float? m_LastWeight;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_ordenesCargadas;

		protected ModificadorDeFloat jawOpenOrden;

		protected IControladorDeAnimationBlendShapes m_controlladorShapes;

		protected IControladorDeJaw m_controlladorJaw;

		protected ICharacterGestuable m_Gestuable;

		protected MapaDeCCAnimationBlendShapes m_mapa;

		public sealed override int updateEvent1Index => 2;

		public abstract Phoneme phoneme { get; }

		float IPhonemeDelegado.weight
		{
			get
			{
				return weight;
			}
			set
			{
				weight = value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_mapa = MapaSingleton<MapaDeCCAnimationBlendShapes>.instance;
			m_controlladorShapes = this.GetComponentEnRoot<IControladorDeAnimationBlendShapes>();
			m_Gestuable = this.GetComponentEnRoot<ICharacterGestuable>();
			if (m_Gestuable == null)
			{
				throw new ArgumentNullException("m_Gestuable", "m_Gestuable null reference.");
			}
			if (m_controlladorShapes == null)
			{
				throw new ArgumentNullException("m_controlladorShapes", "m_controlladorShapes null reference.");
			}
			m_controlladorJaw = this.GetComponentEnRoot<IControladorDeJaw>();
			if (m_controlladorJaw == null)
			{
				throw new ArgumentNullException("m_controlladorJaw", "m_controlladorJaw null reference.");
			}
		}

		protected float ModPorBocaApretada()
		{
			if (m_Gestuable.estadoDeBocaReal == CharacterEstadoDeBoca.sellada)
			{
				return 0.15f;
			}
			return 1f;
		}

		protected float ModPorBocaAbierta()
		{
			if (m_Gestuable.estadoDeBocaReal == CharacterEstadoDeBoca.abiertaSinEnergia)
			{
				return 0.1f;
			}
			if (m_Gestuable.estadoDeBocaReal == CharacterEstadoDeBoca.abierta)
			{
				return 0.2f;
			}
			return 1f;
		}

		protected override void OnValidateUnityEvent()
		{
			base.OnValidateUnityEvent();
			if (Application.isPlaying && Application.isEditor && base.isStared)
			{
				flagForceOnWeightChanded = true;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_LastWeight = null;
			RemoverOrdenes();
		}

		public sealed override void OnUpdateEvent1()
		{
			if (!m_controlladorJaw.isStared || !m_controlladorShapes.isStared)
			{
				return;
			}
			weight = Mathf.Clamp01(weight);
			if (!m_LastWeight.HasValue || !ExtendedMonoBehaviour.AlmostEqual(m_LastWeight.Value, weight) || flagForceOnWeightChanded)
			{
				flagForceOnWeightChanded = false;
				if (!m_ordenesCargadas || (weight > 0f && (!m_LastWeight.HasValue || m_LastWeight.Value <= 0f)))
				{
					LoadOrdenes();
				}
				m_LastWeight = weight;
				OnWeightChanded();
				if (weight == 0f && m_ordenesCargadas)
				{
					RemoverOrdenes();
				}
			}
		}

		private void LoadOrdenes()
		{
			try
			{
				m_controlladorJaw.ObtenerOrdenesDeID("x", ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerPromedio).modificable.LoadModificador(ref jawOpenOrden, this);
				LoadOrdenesDeShapeController();
			}
			finally
			{
				m_ordenesCargadas = true;
			}
		}

		private void RemoverOrdenes()
		{
			try
			{
				jawOpenOrden?.TryRemoverDeOwner(limpiarOwner: false);
				RemoverOrdenesDeShapeController();
			}
			finally
			{
				m_ordenesCargadas = false;
			}
		}

		protected abstract void OnWeightChanded();

		protected abstract void LoadOrdenesDeShapeController();

		protected abstract void RemoverOrdenesDeShapeController();
	}
}
