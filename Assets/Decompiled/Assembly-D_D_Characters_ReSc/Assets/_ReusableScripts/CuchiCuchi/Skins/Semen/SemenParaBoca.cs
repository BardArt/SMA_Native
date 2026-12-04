using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita;
using Assets.TValle.BeachGirl.Runtime.Semens;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos;
using Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Semen.Abstracts;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Respiracion;
using Assets._ReusableScripts.Sonidos;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Semen
{
	[RequireComponent(typeof(BocaHole))]
	public sealed class SemenParaBoca : AplicableBehaviour, ISemenAcumulable
	{
		[SerializeField]
		private EmisorDeSemenChain.NextEmisionConfig m_defaultEmisionToTongleConfig;

		[SerializeField]
		private EmisorDeSemenChain.NextEmisionConfig m_defaultEmisionConfig;

		private EmisorDeSemenChain m_emisorToTongue;

		private EmisorDeSemenChain m_emisor;

		private AnimatorCharacter m_owner;

		private BocaHole m_BocaHole;

		private ISemenRegistrable m_semenRegistrable;

		private ICharacterGestuable m_characterGestuable;

		[ReadOnlyUI]
		[SerializeField]
		private int m_acumulado;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_esperandoTocerPorOrden;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_listoTocerPorOrden;

		private RespiracionEngine m_RespiracionEngine;

		[SerializeReference]
		private ModificadorDeBool m_puedeRespirarBoca;

		[SerializeReference]
		private ModificadorDeBool m_puedeGestuarBoca;

		private TocerControllador m_TocerControllador;

		private CoolDown m_EsperarUnMomento = new CoolDown(7f);

		private CoolDown m_duracionDeExpulsion = new CoolDown(1.5f);

		private SonidosDeFemaleHoles m_SonidosDeFemaleHoles;

		private SonidoProductor m_SonidoProductor;

		private IOrgasmoBuffer m_orgasmoBuffer;

		private CharAi m_CharAi;

		private ICharacterConversador m_conversador;

		private List<(GameObject go, Transform bone1, Transform bone2)> m_particulasAcumuladas = new List<(GameObject, Transform, Transform)>();

		private const int maxAcumulado = 150;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.afterPhyscisConstraints;

		public bool acumulado => m_acumulado > 0;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_defaultEmisionToTongleConfig = EmisorDeSemenChain.NextEmisionConfig.@default;
			m_defaultEmisionToTongleConfig.scale *= 0.5f;
			m_defaultEmisionToTongleConfig.maxVelocity /= 2.5f;
			m_defaultEmisionToTongleConfig.minVelocity /= 2.5f;
			m_defaultEmisionToTongleConfig.impulseOutPower = 1f;
			m_defaultEmisionToTongleConfig.minScale = m_defaultEmisionToTongleConfig.maxScale * 0.8f;
			m_defaultEmisionToTongleConfig.scaleOutPower = 1f;
			m_defaultEmisionToTongleConfig.maxWaitToBind = (m_defaultEmisionToTongleConfig.minWaitToBind = m_defaultEmisionToTongleConfig.maxWaitToBind * 0.1f);
			m_defaultEmisionToTongleConfig.scaleRandomization = 0.1f;
			m_defaultEmisionToTongleConfig.velocityRandomization = (m_defaultEmisionToTongleConfig.velocityDirectionRandomization = 1f);
			m_defaultEmisionToTongleConfig.velocityDirectionRandomizationMaxAngle = 150f;
			m_defaultEmisionToTongleConfig.velocityDirectionRandomizationMinAngle = 60f;
			m_defaultEmisionToTongleConfig.distanceToBreakMod = 4f;
			m_defaultEmisionToTongleConfig.count = 3;
			m_defaultEmisionToTongleConfig.corregirTrayectoria = false;
			m_defaultEmisionConfig = EmisorDeSemenChain.NextEmisionConfig.@default;
			m_defaultEmisionConfig.scale = 1.25f;
			m_defaultEmisionConfig.maxVelocity /= 5f;
			m_defaultEmisionConfig.minVelocity /= 5f;
			m_defaultEmisionConfig.maxWaitToBind = 0.3f;
			m_defaultEmisionConfig.minWaitToBind = 0.2f;
			m_defaultEmisionConfig.waitToBindOutPower = 0.333f;
			m_defaultEmisionConfig.scaleRandomization = 1f;
			m_defaultEmisionConfig.velocityRandomization = 1f;
			m_defaultEmisionConfig.velocityDirectionRandomization = 1f;
			m_defaultEmisionConfig.waitToBindRandomization = 1f;
			m_defaultEmisionConfig.velocityDirectionRandomizationMaxAngle = 12f;
			m_defaultEmisionConfig.velocityDirectionRandomizationMinAngle = 0f;
			m_defaultEmisionConfig.distanceToBreakMod = 0.5f;
			m_defaultEmisionConfig.count = 10;
			m_defaultEmisionConfig.corregirTrayectoria = true;
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
			m_BocaHole = this.GetComponentEnRoot<BocaHole>();
			if (m_BocaHole == null)
			{
				throw new ArgumentNullException("m_BocaHole", "m_BocaHole null reference.");
			}
			m_TocerControllador = this.GetComponentEnRoot<TocerControllador>();
			if (m_TocerControllador == null)
			{
				throw new ArgumentNullException("m_TocerControllador", "m_TocerControllador null reference.");
			}
			m_SonidosDeFemaleHoles = this.GetComponentEnRoot<SonidosDeFemaleHoles>();
			if (m_SonidosDeFemaleHoles == null)
			{
				throw new ArgumentNullException("m_SonidosDeFemaleHoles", "m_SonidosDeFemaleHoles null reference.");
			}
			m_CharAi = this.GetComponentEnRoot<CharAi>();
			if (m_CharAi == null)
			{
				throw new ArgumentNullException("m_CharAi", "m_CharAi null reference.");
			}
			SetYieldStart();
			m_characterGestuable = this.GetComponentEnRoot<ICharacterGestuable>();
			if (m_characterGestuable == null)
			{
				throw new ArgumentNullException("m_characterGestuable", "m_characterGestuable null reference.");
			}
			m_orgasmoBuffer = this.GetComponentEnRoot<IOrgasmoBuffer>();
			if (m_orgasmoBuffer == null)
			{
				throw new ArgumentNullException("m_orgasmoBuffer", "m_orgasmoBuffer null reference.");
			}
			m_conversador = this.GetComponentEnRoot<ICharacterConversador>();
			if (m_conversador == null)
			{
				throw new ArgumentNullException("m_conversador", "m_conversador null reference.");
			}
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (!m_RespiracionEngine.isStared)
			{
				yield return null;
			}
			while (!m_BocaHole.isStared)
			{
				yield return null;
			}
			while (!m_TocerControllador.isStared)
			{
				yield return null;
			}
			while (!m_SonidosDeFemaleHoles.isStared)
			{
				yield return null;
			}
			m_SonidoProductor = m_BocaHole.entrada.GetComponent<SonidoProductor>();
			if (m_SonidoProductor == null)
			{
				throw new ArgumentNullException("m_SonidoProductor", "m_SonidoProductor null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_puedeRespirarBoca = m_RespiracionEngine.puedeRespirarPorBocaAND.ObtenerModificadorNotNull(this);
			m_puedeGestuarBoca = m_characterGestuable.bocaSelladaOverrideOR.ObtenerModificadorNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_puedeRespirarBoca?.TryRemoverDeOwner();
			m_puedeRespirarBoca = null;
			m_puedeGestuarBoca?.TryRemoverDeOwner();
			m_characterGestuable = null;
		}

		public void SetReferences(AnimatorCharacter Owner, EmisorDeSemenChain EmisorToTongue, EmisorDeSemenChain Emisor, ISemenRegistrable semenRegistrable)
		{
			if (Emisor == null)
			{
				throw new ArgumentNullException("Emisor", "Emisor null reference.");
			}
			if (EmisorToTongue == null)
			{
				throw new ArgumentNullException("EmisorToTongue", "EmisorToTongue null reference.");
			}
			if (Owner == null)
			{
				throw new ArgumentNullException("Owner", "Owner null reference.");
			}
			if (semenRegistrable == null)
			{
				throw new ArgumentNullException("semenRegistrable", "semenRegistrable null reference.");
			}
			m_owner = Owner;
			m_emisor = Emisor;
			m_emisorToTongue = EmisorToTongue;
			m_semenRegistrable = semenRegistrable;
		}

		public float MililitrosAcumulados(TipoDeSemen tipo, out float maxMililitros, out float weight)
		{
			throw new NotImplementedException();
		}

		public float MililitrosAcumuladosTotal(out float maxMililitros, out float weight)
		{
			throw new NotImplementedException();
		}

		public float? GetParticleVolumenAproxMililiters(TipoDeSemen tipo)
		{
			return EmisorDeSemenChain.GetParticleVolumenAproxV2(m_BocaHole, ref m_defaultEmisionConfig, m_emisor);
		}

		public void Acumular(IPene from, TipoDeSemen tipo, int cantidad, float particleVolumeInMililiters, Vector3 velocity)
		{
			acumular(from, tipo, cantidad, velocity);
		}

		private void acumular(IPene pene, TipoDeSemen tipo, int cantidad, Vector3 velocity)
		{
			if (pene != null)
			{
				m_semenRegistrable.RegistrarContacto(pene, tipo, m_BocaHole.entradaTransform.position, m_BocaHole.worldOutHoleDirection, velocity, null);
			}
			if (tipo != TipoDeSemen.water)
			{
				m_acumulado += cantidad;
				m_acumulado = Mathf.Clamp(m_acumulado, 0, 150);
				if (!m_esperandoTocerPorOrden && m_acumulado > 0)
				{
					m_puedeRespirarBoca.valor.valor = false;
					m_puedeGestuarBoca.valor.valor = true;
				}
			}
		}

		public void AcumularParticleToDestroy(GameObject go, Transform bone1, Transform bone2)
		{
			m_particulasAcumuladas.Add((go, bone1, bone2));
		}

		public void Emitir(int cantidad = -1)
		{
			cantidad = ((cantidad < 0) ? (m_defaultEmisionToTongleConfig.count + m_defaultEmisionConfig.count) : cantidad);
			if (!m_BocaHole.isPenetrated && cantidad != 0)
			{
				emitir(cantidad);
				if (m_particulasAcumuladas.Count > 0)
				{
					(GameObject, Transform, Transform)[] particles = m_particulasAcumuladas.ToArray();
					m_particulasAcumuladas.Clear();
					GlobalUpdater.instancia.StartCoroutine(SemenParaHole.DestruirParticlesAcumuladasRutina(particles, 3f));
				}
			}
		}

		private void emitir(int cantidad)
		{
			List<SemenPunto> list = new List<SemenPunto>();
			int num = Mathf.CeilToInt((float)cantidad / 5f / (float)m_defaultEmisionToTongleConfig.count);
			for (int i = 0; i < num; i++)
			{
				emitirToTongue(list);
			}
			int num2 = Mathf.CeilToInt((float)(cantidad - num) / (float)m_defaultEmisionConfig.count);
			for (int j = 0; j < num2; j++)
			{
				emitirString(list);
			}
			int num3 = m_CharAi.SemenSobreCantidad(ParteDelCuerpoHumano.bocaInterno, TipoDeSemen.semen, Side.none);
			m_CharAi.UnRegistrarSemenSobre(ParteDelCuerpoHumano.bocaInterno, TipoDeSemen.semen, Side.none, Mathf.FloorToInt((float)num3 * 0.75f));
			SphereCollider[] array = list.Select((SemenPunto p) => p.semenCollider).ToArray();
			ExtendedMonoBehaviour.IgnorarCollisionesV2(array);
			if (m_BocaHole.isPenetrated)
			{
				List<Collider> list2 = new List<Collider>();
				m_BocaHole.PenetradoPor()?.GetColliders(list2);
				if (list2.Count > 0)
				{
					ExtendedMonoBehaviour.IgnorarCollisionesV2(list2, array);
				}
			}
			m_SonidosDeFemaleHoles.gargantaExplosionLiberada.fuertes.RegistrarPedido(m_SonidoProductor, m_SonidoProductor.transform.position, m_SonidosDeFemaleHoles.gargantaExplosionLiberada.fuertes.config.minInput);
		}

		private void emitirToTongue(List<SemenPunto> puntosEmitidos)
		{
			m_emisorToTongue.next = m_defaultEmisionToTongleConfig;
			SemenChain semenChain = m_emisorToTongue.EmitirDesdeHole(m_owner, this, m_BocaHole);
			Vector3 posicionFinal = m_owner.bones.bocaEntrada.posicionFinal;
			for (int i = 0; i < semenChain.semenPuntos.Count; i++)
			{
				SemenPunto semenPunto = semenChain.semenPuntos[i];
				puntosEmitidos.Add(semenPunto);
				semenPunto.bodyTransform.position = posicionFinal;
			}
		}

		private void emitirString(List<SemenPunto> puntosEmitidos)
		{
			m_emisor.next = m_defaultEmisionConfig;
			SemenChain semenChain = m_emisor.EmitirDesdeHole(m_owner, this, m_BocaHole);
			for (int i = 0; i < semenChain.semenPuntos.Count; i++)
			{
				SemenPunto item = semenChain.semenPuntos[i];
				puntosEmitidos.Add(item);
			}
		}

		private void OnTocerBeforeStarting()
		{
			m_EsperarUnMomento.ApplyRandomMod(0.5f);
		}

		private bool OnTocerStarting()
		{
			if (m_EsperarUnMomento.isOn)
			{
				return true;
			}
			if (m_orgasmoBuffer.enOrgasmo)
			{
				return true;
			}
			return m_BocaHole.isPenetrated;
		}

		private void OnTocerStarted()
		{
			m_puedeRespirarBoca.valor.valor = true;
		}

		private void OnTocer()
		{
			m_listoTocerPorOrden = true;
			m_duracionDeExpulsion.Apply();
		}

		private bool OnTociendo()
		{
			if (m_orgasmoBuffer.enOrgasmo)
			{
				return true;
			}
			return m_duracionDeExpulsion.isOn;
		}

		private void OnTocido()
		{
			m_listoTocerPorOrden = false;
			m_puedeGestuarBoca.valor.valor = false;
		}

		public override void OnUpdateEvent1()
		{
			if (m_listoTocerPorOrden)
			{
				int cantidad = m_acumulado;
				m_acumulado = 0;
				emitir(cantidad);
				m_esperandoTocerPorOrden = false;
				m_listoTocerPorOrden = false;
			}
			else if (m_acumulado > 0 && !m_esperandoTocerPorOrden && !m_BocaHole.isPenetrated && !m_conversador.estaConversando && m_TocerControllador.TryTocer(OnTocerBeforeStarting, OnTocerStarting, OnTocerStarted, OnTocer, OnTociendo, OnTocido, TocerControllador.TipoDeTocer.expulsionSexy, puedeRespirarPorBoca: false, 1, ControllerPrioridadConfig.prioridad))
			{
				m_esperandoTocerPorOrden = true;
			}
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			Acumular(null, TipoDeSemen.semen, 70, 1f, Vector3.zero);
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Acumular"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Emitir();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Emitir"
			};
		}
	}
}
