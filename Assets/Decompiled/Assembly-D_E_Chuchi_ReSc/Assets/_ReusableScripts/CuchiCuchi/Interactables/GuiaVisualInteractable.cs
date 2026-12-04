using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes;
using Assets._ReusableScripts.Globales.Updater;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Interactables
{
	public abstract class GuiaVisualInteractable : CustomUpdatedMonobehaviourBase, ISostenibleObjetoEvents, ISostenibleObjeto
	{
		public delegate void OnWeigthChangedHandler(float last, float current, bool siendoAgarrada, GuiaVisualInteractable sender);

		[Serializable]
		public class Config
		{
			public bool ignoreCharacterScale;

			public float triggerRaidus = 0.0666f;

			public float guiaRadius = 0.0666f;

			public float guiaVisualRadius = 0.015f;
		}

		[ReadOnlyUI]
		[SerializeField]
		private AgarranteObjeto m_sostenidoPor;

		public Config config = new Config();

		public Transform start;

		public Transform end;

		public List<Transform> puntos = new List<Transform>();

		private SphereCollider m_trigger;

		private Vector3 m_triggerCenter;

		private float m_lastWeigth;

		private CoolDown m_updateGuiaStateCoolDown = new CoolDown();

		[ReadOnlyUI]
		[SerializeField]
		private bool m_siendoAgarrada;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentRecorridoWeigth;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_currentProyectedPoint;

		[ReadOnlyUI]
		[SerializeField]
		private AgarranteObjeto m_currentAgarradoPor;

		[ReadOnlyUI]
		[SerializeField]
		private Renderer m_guiaVisual;

		[ReadOnlyUI]
		[SerializeField]
		private Material m_guiaVisualMat;

		[SerializeReference]
		private ModificadorDeBool m_DrawGuiaVisualOnTop;

		private Coroutine m_interactuando;

		private ICharacter m_character;

		[SerializeField]
		private ModificadorDeBool m_puedeAgarrarObjetoPhysico;

		public bool siendoSostenido => m_sostenidoPor != null;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.beforeFixedUpdates1;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.afterFixedUpdates1;

		public abstract bool interactable { get; }

		public bool isBinded => m_currentAgarradoPor != null;

		public float currentRecorridoWeigth => m_currentRecorridoWeigth;

		public bool siendoAgarrada => m_siendoAgarrada;

		protected abstract bool interactuarDespuesDeSoltar { get; }

		protected abstract float recorridoWeigthToInteract { get; }

		protected abstract float agarradoWeigthToInteract { get; }

		protected abstract bool agarrarObjetoPhysicoToInteract { get; }

		public AgarranteObjeto currentAgarradoPor => m_currentAgarradoPor;

		public ICharacter character => m_character;

		bool ISostenibleObjeto.siendoSostenido
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public event OnWeigthChangedHandler weigthChanged;

		void ISostenibleObjetoEvents.OnSostenido(AgarranteObjeto por)
		{
			m_sostenidoPor = por;
		}

		void ISostenibleObjetoEvents.OnSoltado(AgarranteObjeto por)
		{
			if (m_sostenidoPor == por)
			{
				m_sostenidoPor = null;
			}
		}

		public virtual bool PuedeEfectuarInteraccionPara(AgarranteObjeto agarrante)
		{
			return true;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetManualStart();
		}

		public void Init(Renderer guiaVisualPrefab, Config Config, ModificadorDeBool drawGuiaVisualOnTop, Vector3 triggerCenter, params Transform[] ExtraPuntos)
		{
			if (guiaVisualPrefab == null)
			{
				throw new ArgumentNullException("guiaVisualPrefab", "guiaVisualPrefab null reference.");
			}
			if (drawGuiaVisualOnTop == null)
			{
				throw new ArgumentNullException("drawGuiaVisualOnTop", "drawGuiaVisualOnTop null reference.");
			}
			if (ExtraPuntos == null || ExtraPuntos.Length <= 1)
			{
				throw new InvalidOperationException();
			}
			m_DrawGuiaVisualOnTop = drawGuiaVisualOnTop;
			if (!base.isAwaken)
			{
				ManualAwake();
			}
			m_guiaVisual = UnityEngine.Object.Instantiate(guiaVisualPrefab, base.transform);
			m_guiaVisual.gameObject.SetActive(value: false);
			m_guiaVisual.gameObject.layer = ConfiguracionGlobal.layersStatic.transparentFX;
			m_guiaVisual.transform.localPosition = Vector3.zero;
			m_guiaVisual.transform.localRotation = Quaternion.identity;
			m_guiaVisual.transform.localScale = Vector3.one;
			m_guiaVisualMat = m_guiaVisual.material;
			m_guiaVisual.material = m_guiaVisualMat;
			m_guiaVisualMat.color = Color.red;
			config = Config;
			start = ExtraPuntos.First();
			end = ExtraPuntos.Last();
			puntos.AddRange(ExtraPuntos);
			m_trigger = this.GetComponentNotNull<SphereCollider>();
			m_triggerCenter = triggerCenter;
			base.transform.SetPositionAndRotation(start.position, start.rotation);
			ClearAgarrando();
			ManualStart();
			UpdateTrigger();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_character = this.GetComponentEnRoot<ICharacter>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			ClearAgarrando();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_DrawGuiaVisualOnTop?.TryRemoverDeOwner();
			m_DrawGuiaVisualOnTop = null;
			if (m_guiaVisual != null)
			{
				UnityEngine.Object.Destroy(m_guiaVisual);
			}
			if (m_guiaVisualMat != null)
			{
				UnityEngine.Object.Destroy(m_guiaVisualMat);
			}
		}

		public void UpdateTrigger()
		{
			m_trigger.isTrigger = true;
			m_trigger.radius = config.triggerRaidus * m_character.escala;
			m_trigger.center = m_triggerCenter;
			m_trigger.gameObject.layer = ConfiguracionGlobal.layersStatic.holeExtras;
		}

		protected virtual void ClearAgarrando()
		{
			m_puedeAgarrarObjetoPhysico?.TryRemoverDeOwner();
			m_currentAgarradoPor = null;
			if (start == null)
			{
				m_currentProyectedPoint = Vector3.zero;
			}
			else
			{
				m_currentProyectedPoint = start.position;
			}
			m_currentRecorridoWeigth = 0f;
			m_lastWeigth = 0f;
		}

		private void OnTriggerEnter(Collider other)
		{
			OnTrigger(other);
		}

		private void OnTriggerStay(Collider other)
		{
			OnTrigger(other);
		}

		private void OnTrigger(Collider other)
		{
			if (isBinded || !interactable || other.gameObject.layer != ConfiguracionGlobal.layersStatic.touchingHand || siendoSostenido)
			{
				return;
			}
			m_guiaVisualMat.color = Color.green;
			AgarranteObjeto agarranteObjeto = other.attachedRigidbody?.GetComponent<AgarranteObjeto>();
			if (!(agarranteObjeto == null) && agarranteObjeto.owner != null)
			{
				IAgarranteCharacter owner = agarranteObjeto.owner;
				if (owner.listoParaAgarrar && owner.ListoParaAgarrarCon(agarranteObjeto) && !agarranteObjeto.sosteniendo && agarranteObjeto.EstaAgarrando(agarrarObjetoPhysicoToInteract, incluirSosteniendo: false, agarradoWeigthToInteract) && !(Vector3.Distance(agarranteObjeto.startAgarrandoPosicion, base.transform.position) > config.guiaRadius * m_character.escala))
				{
					m_currentAgarradoPor = agarranteObjeto;
					m_puedeAgarrarObjetoPhysico = m_currentAgarradoPor.puedeAgarrandoPhysicsAND.ObtenerModificadorNotNull(this);
					m_puedeAgarrarObjetoPhysico.valor.valor = false;
				}
			}
		}

		public void ForzarAgarrante(AgarranteObjeto forzado)
		{
			if (isBinded)
			{
				ClearAgarrando();
			}
			m_currentAgarradoPor = forzado;
			m_puedeAgarrarObjetoPhysico = m_currentAgarradoPor.puedeAgarrandoPhysicsAND.ObtenerModificadorNotNull(this);
			m_puedeAgarrarObjetoPhysico.valor.valor = false;
		}

		public override void OnUpdateEvent1()
		{
			if (interactable)
			{
				m_guiaVisualMat.color = Color.red;
			}
		}

		public override void OnUpdateEvent2()
		{
			bool flag = false;
			AgarranteObjeto agarranteObjeto = m_currentAgarradoPor;
			try
			{
				base.transform.SetPositionAndRotation(start.position, start.rotation);
				if (!m_updateGuiaStateCoolDown.isOn)
				{
					IAgarranteCharacter agarranteCharacter = CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character?.GetComponent<IAgarranteCharacter>();
					bool valueOrDefault = agarranteObjeto?.sosteniendo == true;
					if (!siendoSostenido && !valueOrDefault && agarranteCharacter?.listoParaAgarrar == true && interactable)
					{
						if (!m_guiaVisual.gameObject.activeSelf)
						{
							m_guiaVisual.gameObject.SetActive(value: true);
						}
						m_DrawGuiaVisualOnTop.valor.valor = true;
						if (!m_trigger.enabled)
						{
							m_trigger.enabled = true;
						}
					}
					else
					{
						if (m_guiaVisual.gameObject.activeSelf)
						{
							m_guiaVisual.gameObject.SetActive(value: false);
						}
						m_DrawGuiaVisualOnTop.valor.valor = false;
						if (m_trigger.enabled)
						{
							m_trigger.enabled = false;
						}
					}
					m_updateGuiaStateCoolDown.ApplyNext(0.333f.Random(0.25f));
				}
				if (!isBinded || !m_currentAgarradoPor.EstaAgarrando(agarrarObjetoPhysicoToInteract, incluirSosteniendo: false, agarradoWeigthToInteract))
				{
					if (m_currentRecorridoWeigth >= recorridoWeigthToInteract)
					{
						flag = true;
					}
					m_puedeAgarrarObjetoPhysico?.TryRemoverDeOwner();
					m_currentAgarradoPor = null;
					m_currentRecorridoWeigth = Mathf.MoveTowards(m_currentRecorridoWeigth, 0f, Time.deltaTime * 2f);
					m_currentProyectedPoint = Vector3.MoveTowards(m_currentProyectedPoint, start.position, Time.deltaTime * 2f);
					UpdateInteraction();
					if (m_currentRecorridoWeigth <= 0f)
					{
						m_siendoAgarrada = false;
					}
				}
				else
				{
					m_guiaVisualMat.color = Color.cyan;
					float chainLargo = GetChainLargo(puntos);
					GetTrayecto(chainLargo, start, end, m_currentAgarradoPor.currentAgarrandoPosicionCentral, puntos, out var distanciaRecorrida, out var proyectedRecorridoPoint);
					m_currentRecorridoWeigth = ((chainLargo == 0f) ? 1f : Mathf.InverseLerp(0f, chainLargo, distanciaRecorrida));
					m_currentProyectedPoint = proyectedRecorridoPoint;
					m_siendoAgarrada = true;
					UpdateInteraction();
					if (m_currentRecorridoWeigth >= recorridoWeigthToInteract && !interactuarDespuesDeSoltar)
					{
						flag = true;
					}
				}
				m_guiaVisual.transform.position = m_currentProyectedPoint;
				m_guiaVisual.transform.localScale = Vector3.one * config.guiaVisualRadius * (config.ignoreCharacterScale ? 1f : m_character.escala);
				if (flag && m_interactuando == null && PuedeEfectuarInteraccionPara(agarranteObjeto))
				{
					m_interactuando = StartCoroutine(efectuarInteraccion(agarranteObjeto));
				}
			}
			finally
			{
				if (m_lastWeigth != m_currentRecorridoWeigth)
				{
					OnWeigthChanged(m_lastWeigth, m_currentRecorridoWeigth);
				}
				m_lastWeigth = m_currentRecorridoWeigth;
			}
		}

		public IEnumerator EfectuarInteraccion()
		{
			while (m_interactuando != null)
			{
				yield return null;
			}
			yield return efectuarInteraccion(m_currentAgarradoPor);
		}

		private IEnumerator efectuarInteraccion(AgarranteObjeto agarrante)
		{
			yield return EfectuarInteraccion(agarrante);
			m_interactuando = null;
		}

		protected abstract IEnumerator EfectuarInteraccion(AgarranteObjeto agarrante);

		public void SimularPosicion(float weigth, out float totalDistance, out Vector3 posicion, out Vector3 normal, out Vector3 up)
		{
			weigth = Mathf.Clamp01(weigth);
			totalDistance = GetChainLargo(puntos);
			if (weigth == 0f)
			{
				posicion = start.position;
				normal = start.forward;
				up = start.up;
				return;
			}
			if (weigth == 1f)
			{
				posicion = end.position;
				normal = end.forward;
				up = start.up;
				return;
			}
			float num = totalDistance * weigth;
			Transform transform = puntos[0];
			for (int i = 1; i < puntos.Count; i++)
			{
				Transform transform2 = puntos[i];
				float num2 = Vector3.Distance(transform.position, transform2.position);
				if (num2 >= num)
				{
					float t = Mathf.Clamp01(num / num2);
					posicion = Vector3.Lerp(transform.position, transform2.position, t);
					normal = Vector3.Lerp(transform.forward, transform2.forward, t);
					up = Vector3.Lerp(transform.up, transform2.up, t);
					return;
				}
				num -= num2;
				transform = transform2;
			}
			posicion = end.position;
			normal = end.forward;
			up = end.up;
		}

		private void OnWeigthChanged(float last, float current)
		{
			this.weigthChanged?.Invoke(last, current, isBinded && m_currentAgarradoPor.EstaAgarrando(agarrarObjetoPhysicoToInteract, incluirSosteniendo: false, agarradoWeigthToInteract), this);
		}

		public abstract void UpdateInteraction();

		private static void GetTrayecto(float distanciaTotal, Transform start, Transform end, Vector3 currentPosicionAgarrada, IReadOnlyList<Transform> puntos, out float distanciaRecorrida, out Vector3 proyectedRecorridoPoint)
		{
			proyectedRecorridoPoint = Vector3.zero;
			distanciaRecorrida = 0f;
			int num = Math3d.PointOnWhichSideOfLineSegmentProyected(start.position, end.position, currentPosicionAgarrada);
			switch (num)
			{
			case 0:
			{
				Transform transform = puntos[0];
				for (int i = 1; i < puntos.Count; i++)
				{
					Transform transform2 = puntos[i];
					int num2 = Math3d.PointOnWhichSideOfLineSegmentProyected(transform.position, transform2.position, currentPosicionAgarrada);
					if (num2 == 0 || num2 == 1)
					{
						proyectedRecorridoPoint = Math3d.ProjectPointOnLineSegment(transform.position, transform2.position, currentPosicionAgarrada);
						distanciaRecorrida += Vector3.Distance(transform.position, proyectedRecorridoPoint);
						break;
					}
					distanciaRecorrida += Vector3.Distance(transform.position, transform2.position);
					transform = transform2;
				}
				break;
			}
			case 1:
				distanciaRecorrida = 0f;
				proyectedRecorridoPoint = start.position;
				break;
			case 2:
				distanciaRecorrida = distanciaTotal;
				proyectedRecorridoPoint = end.position;
				break;
			default:
				throw new ArgumentOutOfRangeException(num.ToString());
			}
		}

		private static float GetChainLargo(IReadOnlyList<Transform> puntos)
		{
			float num = 0f;
			Transform transform = puntos[0];
			for (int i = 1; i < puntos.Count; i++)
			{
				Transform transform2 = puntos[i];
				num += Vector3.Distance(transform.position, transform2.position);
				transform = transform2;
			}
			return num;
		}

		private void OnDrawGizmosSelected()
		{
			if (isBinded)
			{
				Gizmos.color = Color.blue;
				Gizmos.DrawLine(m_currentAgarradoPor.currentAgarrandoPosicionCentral, m_currentProyectedPoint);
				Gizmos.color = Color.yellow;
				Transform transform = puntos[0];
				for (int i = 1; i < puntos.Count; i++)
				{
					Transform transform2 = puntos[i];
					Gizmos.DrawLine(transform.position, transform2.position);
					transform = transform2;
				}
			}
		}
	}
}
