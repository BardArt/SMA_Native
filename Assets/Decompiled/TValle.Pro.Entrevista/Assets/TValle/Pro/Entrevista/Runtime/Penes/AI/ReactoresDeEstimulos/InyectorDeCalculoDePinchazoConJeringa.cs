using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Penes.AI.ReactoresDeEstimulos
{
	public class InyectorDeCalculoDePinchazoConJeringa : CustomMonobehaviour, ICalculadorDeEstimulo, IComponentAwakeable
	{
		[Serializable]
		public struct CollisionData
		{
			public Vector3 collisionPoint;

			public Vector3 collisionNormal;

			public Vector3 collisionVelocity;

			public float collisionVelocityMag;

			public Vector3 agujaVelocity;

			public Vector3 skinVelocity;

			public Vector3 agujaPos;

			public Vector3 skinPos;
		}

		public class PinchazoPenetrante
		{
			private List<BodyPartEnum> PartPinchadas = new List<BodyPartEnum>();

			private PinchazoCalculoInyectado m_calculo;

			private InyectorDeCalculoDePinchazoConJeringa m_inyector;

			private IReactorInyectable m_reactor;

			private HitSkinBasica m_victimSkin;

			private IParteDelCuerpoHumanoPrioridades m_PrioridadesDeObjetoEstimulado;

			private Collider m_victimCollider;

			private CollisionData m_CollisionData;

			private float m_angleScore;

			private float m_pumpScore;

			private float m_zoneScore;

			private Dolor m_dolor;

			[NonSerialized]
			private bool m_firstTime = true;

			[NonSerialized]
			private bool m_volatil = true;

			public void Start(bool volatil, InyectorDeCalculoDePinchazoConJeringa inyector, PinchazoCalculoInyectado calculo, IReactorInyectable reactor, HitSkinBasica skin, Collider colliderChocandonos, ref CollisionData collisionData, IParteDelCuerpoHumanoPrioridades prioridadesDeObjetoEstimulado, float angleScore, float pumpScore, float zoneScore)
			{
				m_volatil = volatil;
				m_calculo = calculo;
				m_reactor = reactor;
				m_victimSkin = skin;
				m_inyector = inyector;
				m_victimCollider = colliderChocandonos;
				m_CollisionData = collisionData;
				m_PrioridadesDeObjetoEstimulado = prioridadesDeObjetoEstimulado;
				m_angleScore = angleScore;
				m_pumpScore = pumpScore;
				m_zoneScore = zoneScore;
				if (!m_victimSkin.TryCalcularPartesImpactadasDeCollision(m_CollisionData.collisionPoint, m_CollisionData.collisionNormal, m_victimCollider, out var _, PartPinchadas))
				{
					Debug.LogError("no se pudo calcular la parte impactada por jeringa, parte: " + m_victimSkin.name, m_victimSkin);
				}
				m_dolor = (reactor as Component)?.GetComponentEnRoot<Dolor>();
				if (m_dolor == null)
				{
					Debug.LogError("victim as no Dolor Emotion");
					return;
				}
				reactor.reaccionando -= OnReaccionando;
				reactor.reaccionando += OnReaccionando;
				if (volatil)
				{
					reactor.reaccionado -= OnReaccionado;
					reactor.reaccionado += OnReaccionado;
				}
			}

			public void Update(ref CollisionData collisionData, float pumpScore)
			{
				m_CollisionData = collisionData;
				m_pumpScore = pumpScore;
			}

			private void OnReaccionando(IList<ICalculoDeEstimulo> calculos, IReactorInyectable reactor)
			{
				TocanteObjeto tipTocante = m_inyector.m_jeringa.tipTocante;
				_ = tipTocante.transform;
				if (PartPinchadas.Count == 0)
				{
					Debug.LogError("no se pudo calcular la parte impactada por jeringa, parte: " + m_victimSkin.name, m_victimSkin);
					return;
				}
				PinchazoCalculoInyectado calculo = m_calculo;
				_ = calculo.estimulo;
				float scoreByVel = Mathf.InverseLerp(m_inyector.dolorConfig.maxVelPenetracion, m_inyector.dolorConfig.minVelPenetracion, m_CollisionData.collisionVelocityMag);
				SetPinchazoCalculo(calculo, m_dolor, m_inyector, PartPinchadas, m_victimSkin, m_PrioridadesDeObjetoEstimulado, tipTocante, ref m_CollisionData, m_firstTime, m_inyector.dolorConfig, Time.deltaTime, m_angleScore, scoreByVel, m_pumpScore, m_zoneScore);
				calculos.Insert(0, calculo);
				m_firstTime = false;
			}

			private void OnReaccionado(IReactorInyectable reactor)
			{
				if (m_volatil)
				{
					Detener();
					return;
				}
				throw new NotSupportedException("si es volvatil no deberia recibir este evento");
			}

			public void Detener()
			{
				m_calculo?.Clear();
				if (m_reactor != null)
				{
					m_reactor.reaccionado -= OnReaccionado;
					m_reactor.reaccionando -= OnReaccionando;
				}
			}
		}

		[Serializable]
		public class DolorConfig
		{
			public float penetracionAngleParaIgnorar = 85f;

			public float maxPenetracionAngle = 45f;

			public float minPenetracionAngle = 10f;

			public float minVelPenetracion = 0.0333f;

			public float maxVelPenetracion = 0.6666f;

			public float maxDolorPorSegundoPorZonaErrada = 100f;

			public float maxDolorPorSegundoPorAnguloV2 = 50f;

			public float maxDolorPorSegundoPorVelocidadV2 = 15f;

			public float maxDolorPorSegundoBombeoV2 = 25f;

			public float minDolorPorSegundoV2 = 0.001f;
		}

		[Serializable]
		public class PinchazoCalculoInyectado : ICalculoDeEstimulo, ICalculoDeEstimuloBuffeador, ICalculoDeEstimuloReaccionable, ICalculoDeEstimuloTactil, ICalculoDeEstimulo<EstimuloTactil>, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante
		{
			private ICalculadorDeEstimulo m_calculador;

			private ICalculadorDeEstimulo m_calculadorSec;

			public Emocion emocion;

			public double prioridad;

			public EstimuloTactil estimulo = new EstimuloTactil();

			public UmbralBasico.Estado estado;

			public ParteQuePuedeEstimular estimulante;

			public bool causoMaxValue { get; set; }

			public bool canProduceBuff { get; set; } = true;

			Emocion ICalculoDeEstimulo.emocion
			{
				get
				{
					return emocion;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			double ICalculoDeEstimulo.prioridad => prioridad;

			public ICalculadorDeEstimulo producidoPor
			{
				get
				{
					return m_calculador;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public string tag
			{
				get
				{
					return null;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public TipoDeCalculoDeEstimulo tipo
			{
				get
				{
					return TipoDeCalculoDeEstimulo.frame;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public ICalculadorDeEstimulo producidoPorSegundario
			{
				get
				{
					return m_calculadorSec;
				}
				set
				{
					m_calculadorSec = value;
				}
			}

			public InteracionEstimulanteBasica estimuloBasico => estimulo;

			public InteracionEstimulanteBasica estimuloInvertidoBasico => null;

			public bool reaccionable { get; set; } = true;

			public bool ignorarCoolDown { get; set; } = true;

			public bool ignorarProbabilidad { get; set; } = true;

			UmbralBasico.Estado ICalculoDeEstimuloTactil.estado => estado;

			EstimuloTactil ICalculoDeEstimulo<EstimuloTactil>.estimulo => estimulo;

			public EstimuloTactil estimuloInvertido => null;

			public bool esSingleEstado => true;

			public int cantidadDeEstados => 1;

			public float estimuloGeneradoEnFrame => estado.estimulacionGeneradaEnFrame;

			public ParteQuePuedeEstimular estimulanteParte
			{
				get
				{
					return estimulante;
				}
				set
				{
					estimulante = value;
				}
			}

			public ParteQuePuedeEstimular estimulanteParteInvertido
			{
				get
				{
					return ParteQuePuedeEstimular.None;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public void Set(ICalculadorDeEstimulo Calculador)
			{
				if (Calculador == null)
				{
					throw new ArgumentNullException("Calculador", "Calculador null reference.");
				}
				m_calculador = Calculador;
			}

			public void Clear()
			{
				estado = default(UmbralBasico.Estado);
				estimulo.Clear();
				m_calculador = null;
				m_calculadorSec = null;
				emocion = null;
			}

			public void FixEstimuloInstanceTypes(EstimuloTactil instance, EstimuloTactil instanceInverted)
			{
				estimulo = instance;
				if (instanceInverted != null)
				{
					throw new NotSupportedException();
				}
			}

			public void SetEstimuloInstance(EstimuloTactil instance, EstimuloTactil instanceInverted)
			{
				estimulo = instance;
				if (instanceInverted != null)
				{
					throw new NotSupportedException();
				}
			}

			public void GetSingleEstado(out UmbralBasico.Estado estado)
			{
				estado = this.estado;
			}

			public void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado)
			{
				this.estado = estado;
			}

			public void GetEstadoCopia(int index, out UmbralBasico.Estado estado)
			{
				estado = default(UmbralBasico.Estado);
				if (index == 0)
				{
					estado = this.estado;
				}
			}

			public void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
			{
				if (index == 0)
				{
					this.estado = estado;
				}
			}

			public UmbralBasico.Estado EstadoMasFuerte()
			{
				return estado;
			}

			public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
			{
				estado = masFuerte;
			}
		}

		public DolorConfig dolorConfig = new DolorConfig();

		[ReadOnlyUI]
		[SerializeField]
		private PinchazoCalculoInyectado m_inyectadoExito = new PinchazoCalculoInyectado();

		[ReadOnlyUI]
		[SerializeField]
		private PinchazoCalculoInyectado m_inyectadoFallido = new PinchazoCalculoInyectado();

		[NonSerialized]
		private PinchazoPenetrante m_currentPinchazo;

		private Jeringa m_jeringa;

		public TipoDeCalculadorDeEstimulo tipo => TipoDeCalculadorDeEstimulo.frame;

		public Emocion emo => m_inyectadoFallido.emocion ?? m_inyectadoExito.emocion;

		public double prioridad => 9999.0 * Emocion.APrioridad(emo);

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_jeringa = GetComponent<Jeringa>();
			if (m_jeringa == null)
			{
				throw new ArgumentNullException("m_jeringa", "m_jeringa null reference.");
			}
		}

		public void OneTimePinchazo(ICharacter victim, HitSkinBasica victimSkin, Collider colliderChocandonos, ref CollisionData collisionData, float angleScore, float pumpScore, float zoneScore)
		{
			IReactorInyectable componentEnRoot = victim.GetComponentEnRoot<IReactorInyectable>();
			if (componentEnRoot == null)
			{
				Debug.LogError("victim has no Reactor");
				return;
			}
			IParteDelCuerpoHumanoPrioridades componentEnRoot2 = victim.GetComponentEnRoot<IParteDelCuerpoHumanoPrioridades>();
			if (componentEnRoot2 == null)
			{
				Debug.LogError("victim has no ParteDelCuerpoHumanoPrioridades");
				return;
			}
			DetenerPinchazo();
			new PinchazoPenetrante().Start(volatil: true, this, m_inyectadoFallido, componentEnRoot, victimSkin, colliderChocandonos, ref collisionData, componentEnRoot2, angleScore, pumpScore, zoneScore);
		}

		public void StartPinchazo(ICharacter victim, HitSkinBasica victimSkin, Collider colliderChocandonos, ref CollisionData collisionData, float angleScore, float pumpScore, float zoneScore)
		{
			IReactorInyectable componentEnRoot = victim.GetComponentEnRoot<IReactorInyectable>();
			if (componentEnRoot == null)
			{
				Debug.LogError("victim has no Reactor");
				return;
			}
			IParteDelCuerpoHumanoPrioridades componentEnRoot2 = victim.GetComponentEnRoot<IParteDelCuerpoHumanoPrioridades>();
			if (componentEnRoot2 == null)
			{
				Debug.LogError("victim has no ParteDelCuerpoHumanoPrioridades");
				return;
			}
			DetenerPinchazo();
			m_currentPinchazo = new PinchazoPenetrante();
			m_currentPinchazo.Start(volatil: false, this, m_inyectadoExito, componentEnRoot, victimSkin, colliderChocandonos, ref collisionData, componentEnRoot2, angleScore, pumpScore, zoneScore);
		}

		public void UpdatePinchazo(ref CollisionData collisionData, float pumpScore)
		{
			if (m_currentPinchazo == null)
			{
				Debug.LogError("tratando de dar update a pinchazo pero no ha sido pinchada", this);
			}
			else
			{
				m_currentPinchazo.Update(ref collisionData, pumpScore);
			}
		}

		public void DetenerPinchazo()
		{
			m_currentPinchazo?.Detener();
			m_currentPinchazo = null;
		}

		public bool IgnorarPinchazoPenetracionPorAngulo(float penetrationAngle, out float angleScore)
		{
			angleScore = 0f;
			if (penetrationAngle > dolorConfig.penetracionAngleParaIgnorar)
			{
				return true;
			}
			angleScore = Mathf.InverseLerp(dolorConfig.maxPenetracionAngle, dolorConfig.minPenetracionAngle, penetrationAngle).OutPow(2f);
			return false;
		}

		private static void SetPinchazoCalculo(PinchazoCalculoInyectado inyectado, Emocion emocion, ICalculadorDeEstimulo calculador, IReadOnlyList<BodyPartEnum> PartPinchadas, HitSkinBasica victimSkin, IParteDelCuerpoHumanoPrioridades prioridadesDeObjetoEstimulado, TocanteObjeto tocador, ref CollisionData collisionData, bool esPinchazoInicial, DolorConfig config, float deltaTime, float scoreByAngle, float scoreByVel, float scoreByPumpVel, float scoreByZone)
		{
			inyectado.Clear();
			inyectado.Set(calculador);
			inyectado.emocion = emocion;
			inyectado.prioridad = 1000000000.0 / calculador.prioridad;
			if (esPinchazoInicial)
			{
				inyectado.ignorarCoolDown = true;
				inyectado.ignorarProbabilidad = true;
			}
			else
			{
				inyectado.ignorarCoolDown = false;
				inyectado.ignorarProbabilidad = false;
			}
			EstimuloTactil estimulo = inyectado.estimulo;
			estimulo.DefinirReferencias(victimSkin, prioridadesDeObjetoEstimulado, tocador, tocador.transform, null);
			estimulo.DefinirTransformsYVectores(victimSkin.boneTarget, collisionData.collisionNormal, collisionData.collisionPoint);
			scoreByAngle = scoreByAngle.OutPow(2f);
			scoreByVel = scoreByVel.OutPow(2f);
			scoreByPumpVel = scoreByPumpVel.OutPow(2f);
			scoreByZone = scoreByZone.OutPow(2f);
			estimulo.side = Side.none;
			for (int i = 0; i < PartPinchadas.Count; i++)
			{
				estimulo.AddParteEstimulada(PartPinchadas[i].ParseAParteHumana());
			}
			estimulo.tipoDeEstimulo = TipoDeEstimulo.tactil;
			estimulo.tipo = DireccionDeEstimulo.recibida;
			estimulo.SetTipoDeEstimuloTactil(TipoDeEstimuloTactil.poking);
			estimulo.velocidadRelativaEmuladaMaxima = collisionData.collisionVelocityMag;
			estimulo.velocidadRelativaEmuladaTotal = collisionData.collisionVelocityMag;
			estimulo.velocidadEstimuladoEmulada = collisionData.skinVelocity;
			estimulo.velocidadEstimulanteEmulada = collisionData.agujaVelocity;
			estimulo.velocidadRelativaEmulada = collisionData.collisionVelocity;
			estimulo.velocidadRelativaPhysics = collisionData.collisionVelocity;
			estimulo.velocidadRelativaPhysicsMagnitud = collisionData.collisionVelocityMag;
			estimulo.impulsoPhysics = collisionData.collisionVelocity;
			estimulo.esDePhysicsEngine = false;
			estimulo.cantidadDeContanctos = 1;
			estimulo.esUnaVez = esPinchazoInicial;
			UmbralBasico.Estado estado = new UmbralBasico.Estado(ForcedUpdateId.current);
			if (esPinchazoInicial)
			{
				estado.rango = UmbralBasico.RangoEstado.enRango;
				estado.offsetMod = 1f;
				estado.spotScore = SpotScore.enSpot;
				estado.spotRango = UmbralBasico.RangoEstado.enRango;
				float num = config.maxDolorPorSegundoPorAnguloV2 * (1f - scoreByAngle);
				float num2 = config.maxDolorPorSegundoPorVelocidadV2 * (1f - scoreByVel);
				float num3 = config.maxDolorPorSegundoBombeoV2 * (1f - scoreByPumpVel);
				float num4 = config.maxDolorPorSegundoPorZonaErrada * (1f - scoreByZone);
				float num5 = config.minDolorPorSegundoV2 + num + num2 + num3 + num4;
				estado.SobreEscribirEstimulacionGeneradaEnFrame(num5, num5, 100f);
			}
			else
			{
				estado.rango = UmbralBasico.RangoEstado.enRango;
				estado.offsetMod = 1f;
				estado.spotScore = SpotScore.enSpot;
				estado.spotRango = UmbralBasico.RangoEstado.enRango;
				float num6 = Mathf.Lerp(config.maxDolorPorSegundoPorAnguloV2, config.minDolorPorSegundoV2, scoreByAngle);
				float num7 = Mathf.Lerp(config.maxDolorPorSegundoPorVelocidadV2, config.minDolorPorSegundoV2, scoreByVel);
				float num8 = Mathf.Lerp(config.maxDolorPorSegundoBombeoV2, config.minDolorPorSegundoV2, scoreByPumpVel);
				float num9 = Mathf.Lerp(config.maxDolorPorSegundoPorZonaErrada, config.minDolorPorSegundoV2, scoreByZone.OutPow(6f));
				float num10 = (num6 + num7 + num8 + num9) * deltaTime;
				estado.SobreEscribirEstimulacionGeneradaEnFrame(num10, num10, 1f);
			}
			inyectado.estado = estado;
			inyectado.estimulante = ParteQuePuedeEstimular.propSexToy;
			emocion.ChangeValueNextUpdateModified(estado.estimulacionGeneradaEnFrame);
		}

		bool ICalculadorDeEstimulo.isActiveAndEnabled => base.isActiveAndEnabled;

		bool ICalculadorDeEstimulo.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

		string ICalculadorDeEstimulo.name => base.name;

		bool IComponentAwakeable.isAwaken => base.isAwaken;

		void IComponentAwakeable.ManualAwake()
		{
			ManualAwake();
		}
	}
}
