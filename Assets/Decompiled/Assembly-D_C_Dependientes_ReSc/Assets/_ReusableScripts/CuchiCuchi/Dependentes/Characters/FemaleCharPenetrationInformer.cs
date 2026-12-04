using System;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Ai;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Holes;
using Assets._ReusableScripts.CuchiCuchi.Holes.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	public class FemaleCharPenetrationInformer : FemaleInformer, ICharPenetrationInformer, ICharPenetrationData<IPenetrationInformer>, IDataSet<IPenetrationInformer>, ICharPenetrationInformerV2, ICharPenetrationData<IPenetrationInformerV2>, IDataSet<IPenetrationInformerV2>
	{
		public class BaseInformer : IPenetrationInformer, IPenetrationInformerV2
		{
			private IParteDelCuerpoHumanoPrioridades m_PrioridadesDeObjetoEstimulado;

			private FemalePenetracionTipo m_enum;

			protected HoleController m_holeController;

			protected BoneStretchedChain.EstadoDePuntos estadoDePuntos => hole.estadoDePuntos;

			public BoneStretchedChain hole => m_holeController.hole;

			protected HolePointsDataCollector collector => m_holeController.collector;

			public bool isPenetrated => hole.isPenetrated;

			public Penetrador penetradoPor
			{
				get
				{
					if (isPenetrated)
					{
						return hole.penetraciones.currentHits.primero.penis;
					}
					return null;
				}
			}

			public PenetrationInfoLocal estadoActual => new PenetrationInfoLocal
			{
				aperturaLocal = estadoDePuntos.actualLocal.maxLocalInternals,
				centroDePuntosLocal = estadoDePuntos.centroDePuntos.movimientoLocal,
				profundidadHoleLocal = estadoDePuntos.actualLocal.penetratedDepthLocalInternals,
				profundidadPeneLocal = estadoDePuntos.actualLocal.penisPenetratedDepthLocalInternals
			};

			public PenetrationInfoLocal cambiosEnElUltimoFrame => new PenetrationInfoLocal
			{
				aperturaLocal = collector.stepData.localApertureChange,
				centroDePuntosLocal = collector.stepData.localCenterMovement,
				profundidadHoleLocal = collector.stepData.localHoleDeepMovement,
				profundidadPeneLocal = collector.stepData.localPenisDeepMovementV2
			};

			public PenetrationInfoLocal velocidadDeCambios => new PenetrationInfoLocal
			{
				aperturaLocal = collector.stepData.localApertureVelocity,
				centroDePuntosLocal = collector.stepData.localCenterVelocity,
				profundidadHoleLocal = collector.stepData.localHoleDeepVelocity,
				profundidadPeneLocal = collector.stepData.localPenisDeepVelocityV2
			};

			public FemalePenetracionTipo @enum => m_enum;

			IPeneConPartes IPenetrationInformerV2.penetradoPor
			{
				get
				{
					if (isPenetrated)
					{
						return hole.penetraciones.currentHits.primero.penis;
					}
					return null;
				}
			}

			public virtual void Init(IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, HoleController holeController, FemalePenetracionTipo @enum)
			{
				if (PrioridadesDeObjetoEstimulado == null)
				{
					throw new ArgumentNullException("PrioridadesDeObjetoEstimulado", "PrioridadesDeObjetoEstimulado null reference.");
				}
				if (holeController == null)
				{
					throw new ArgumentNullException("holeController", "holeController null reference.");
				}
				m_holeController = holeController;
				if (m_holeController.hole == null)
				{
					throw new ArgumentNullException("m_holeController.hole", "m_holeController.hole null reference.");
				}
				m_enum = @enum;
				m_PrioridadesDeObjetoEstimulado = PrioridadesDeObjetoEstimulado;
			}

			public bool CargarPenetracionAEstimulo(ICharacter penetrando, EstimuloPenetrante resultado)
			{
				if (resultado == null)
				{
					return false;
				}
				if (penetrando == null)
				{
					return false;
				}
				Penetrador penetrador = penetradoPor;
				if (penetrador == null)
				{
					return false;
				}
				if (penetrador.inmediateOwner != penetrando)
				{
					return false;
				}
				resultado.cambiosEnElUltimoFrame = cambiosEnElUltimoFrame;
				resultado.velocidadDeCambios = velocidadDeCambios;
				resultado.desgasteVisualActualMotion = m_holeController.motionDesgaste.desgasteVisual.percent;
				resultado.desgasteAIActualMotion = m_holeController.motionDesgaste.desgasteAI.percent;
				resultado.desgasteVisualActualProfundidad = m_holeController.profundidadDesgaste.desgasteVisual.percent;
				resultado.desgasteAIActualProfundidad = m_holeController.profundidadDesgaste.desgasteAI.percent;
				resultado.desgasteVisualActualAnchura = m_holeController.anchuraDesgaste.desgasteVisual.percent;
				resultado.desgasteAIActualAnchura = m_holeController.anchuraDesgaste.desgasteAI.percent;
				resultado.estadoActual = estadoActual;
				resultado.justPenetrated = collector.stepData.justEntered;
				resultado.DefinirReferencias(m_holeController.hole, m_PrioridadesDeObjetoEstimulado, penetrador, penetrador.punta.physicBone.transform, null);
				resultado.DefinirTransformsYVectores(m_holeController.hole.entrada, m_holeController.hole.worldOutHoleDirection, m_holeController.hole.entrada.position);
				switch (m_enum)
				{
				case FemalePenetracionTipo.anus:
					resultado.AddParteEstimulada(ParteDelCuerpoHumano.ano);
					break;
				case FemalePenetracionTipo.vag:
					resultado.AddParteEstimulada(ParteDelCuerpoHumano.vag);
					break;
				case FemalePenetracionTipo.facial:
					resultado.AddParteEstimulada(ParteDelCuerpoHumano.bocaInterno);
					break;
				default:
					throw new ArgumentOutOfRangeException(m_enum.ToString());
				}
				resultado.penetradoPor = penetrador;
				resultado.holePenetrado = hole;
				resultado.side = Side.none;
				resultado.tipoDeEstimulo = TipoDeEstimulo.coital;
				((IInteracionEstimulanteReutilizable)resultado).GenerateNewID();
				return true;
			}

			public bool CargarPenetracionAEstimuloInvertido(ICharacter penetrando, EstimuloPenetrante resultado, EstimuloPenetrante original, ParteQuePuedeEstimular estimulanteParteOriginal)
			{
				if (resultado == null)
				{
					return false;
				}
				if (penetrando == null)
				{
					return false;
				}
				Penetrador penetrador = penetradoPor;
				if (penetrador == null)
				{
					return false;
				}
				if (penetrador.inmediateOwner != penetrando)
				{
					return false;
				}
				resultado.tipo = DireccionDeEstimulo.dada;
				resultado.cambiosEnElUltimoFrame = cambiosEnElUltimoFrame;
				resultado.velocidadDeCambios = velocidadDeCambios;
				resultado.desgasteVisualActualMotion = m_holeController.motionDesgaste.desgasteVisual.percent;
				resultado.desgasteAIActualMotion = m_holeController.motionDesgaste.desgasteAI.percent;
				resultado.desgasteVisualActualProfundidad = m_holeController.profundidadDesgaste.desgasteVisual.percent;
				resultado.desgasteAIActualProfundidad = m_holeController.profundidadDesgaste.desgasteAI.percent;
				resultado.desgasteVisualActualAnchura = m_holeController.anchuraDesgaste.desgasteVisual.percent;
				resultado.desgasteAIActualAnchura = m_holeController.anchuraDesgaste.desgasteAI.percent;
				resultado.estadoActual = estadoActual;
				resultado.justPenetrated = collector.stepData.justEntered;
				Transform transform = penetrador.punta.physicBone.transform;
				resultado.DefinirReferencias(penetrador, m_PrioridadesDeObjetoEstimulado, m_holeController.hole, m_holeController.hole.entrada, null);
				resultado.DefinirTransformsYVectores(transform, transform.forward, transform.position);
				switch (estimulanteParteOriginal)
				{
				case ParteQuePuedeEstimular.manos:
				case ParteQuePuedeEstimular.propSexToy:
					resultado.AddParteEstimulada(ParteDelCuerpoHumano.manos);
					break;
				case ParteQuePuedeEstimular.noEspecificada:
				case ParteQuePuedeEstimular.pene:
				case ParteQuePuedeEstimular.semen:
					resultado.AddParteEstimulada(ParteDelCuerpoHumano.pene);
					break;
				case ParteQuePuedeEstimular.lengua:
					resultado.AddParteEstimulada(ParteDelCuerpoHumano.lengua);
					break;
				case ParteQuePuedeEstimular.boca:
					resultado.AddParteEstimulada(ParteDelCuerpoHumano.bocaInterno);
					break;
				case ParteQuePuedeEstimular.dedo:
					resultado.AddParteEstimulada(ParteDelCuerpoHumano.manos);
					break;
				default:
					throw new ArgumentOutOfRangeException(estimulanteParteOriginal.ToString());
				}
				resultado.penetradoPor = penetrador;
				resultado.holePenetrado = hole;
				resultado.side = Side.none;
				resultado.tipoDeEstimulo = TipoDeEstimulo.coital;
				((IInteracionEstimulanteReutilizable)resultado).GenerateNewID();
				((IInteracionEstimulanteInversible)resultado).SetAsInvertedCopy((IInteracionEstimulanteBasica)original);
				return true;
			}
		}

		public class EmptyInformer : IPenetrationInformer, IPenetrationInformerV2
		{
			private static EmptyInformer m_instance;

			public static EmptyInformer instance
			{
				get
				{
					if (m_instance == null)
					{
						m_instance = new EmptyInformer();
					}
					return m_instance;
				}
			}

			public PenetrationInfoLocal cambiosEnElUltimoFrame => default(PenetrationInfoLocal);

			public Percentage desgasteActual => default(Percentage);

			public FemalePenetracionTipo @enum => FemalePenetracionTipo.anus;

			public PenetrationInfoLocal estadoActual => default(PenetrationInfoLocal);

			public BoneStretchedChain hole => null;

			public bool isPenetrated => false;

			public Penetrador penetradoPor => null;

			public float profundidadDelHole => 0f;

			public Percentage desgasteVisualActual => default(Percentage);

			public Percentage desgasteAIActual => default(Percentage);

			IPeneConPartes IPenetrationInformerV2.penetradoPor => null;

			public bool CargarPenetracionAEstimulo(ICharacter penetrando, EstimuloPenetrante resultado)
			{
				return false;
			}

			public bool CargarPenetracionAEstimuloInvertido(ICharacter penetrando, EstimuloPenetrante resultado, EstimuloPenetrante original, ParteQuePuedeEstimular estimulanteParteOriginal)
			{
				return false;
			}

			public float UnClampPenetrationMod()
			{
				return 0f;
			}
		}

		[SerializeField]
		private BaseInformer m_vagInformer = new BaseInformer();

		[SerializeField]
		private BaseInformer m_anusInformer = new BaseInformer();

		[SerializeField]
		private BaseInformer m_bocaInformer = new BaseInformer();

		private IParteDelCuerpoHumanoPrioridades m_PrioridadesDeObjetoEstimulado;

		public IPenetrationInformer anus => m_anusInformer;

		public IPenetrationInformer facial => m_bocaInformer;

		public IPenetrationInformer vag => m_vagInformer;

		IPenetrationInformerV2 ICharPenetrationData<IPenetrationInformerV2>.anus => m_anusInformer;

		IPenetrationInformerV2 ICharPenetrationData<IPenetrationInformerV2>.vag => m_vagInformer;

		IPenetrationInformerV2 ICharPenetrationData<IPenetrationInformerV2>.facial => m_bocaInformer;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_PrioridadesDeObjetoEstimulado = this.GetComponentEnRoot<IParteDelCuerpoHumanoPrioridades>();
			if (m_PrioridadesDeObjetoEstimulado == null)
			{
				throw new ArgumentNullException("m_PrioridadesDeObjetoEstimulado", "m_PrioridadesDeObjetoEstimulado null reference.");
			}
			VagController componentInChildren = m_FemaleChar.GetComponentInChildren<VagController>();
			if (componentInChildren == null)
			{
				throw new ArgumentNullException("vagController", "vagController null reference.");
			}
			m_vagInformer.Init(m_PrioridadesDeObjetoEstimulado, componentInChildren.vagHoleController, FemalePenetracionTipo.vag);
			AnusController componentInChildren2 = m_FemaleChar.GetComponentInChildren<AnusController>();
			if (componentInChildren2 == null)
			{
				throw new ArgumentNullException("aController", "aController null reference.");
			}
			m_anusInformer.Init(m_PrioridadesDeObjetoEstimulado, componentInChildren2.anusHoleController, FemalePenetracionTipo.anus);
			BocaSexController componentInChildren3 = m_FemaleChar.GetComponentInChildren<BocaSexController>();
			if (componentInChildren3 == null)
			{
				throw new ArgumentNullException("bocaController", "bocaController null reference.");
			}
			m_bocaInformer.Init(m_PrioridadesDeObjetoEstimulado, componentInChildren3.bocaHoleController, FemalePenetracionTipo.facial);
		}
	}
}
