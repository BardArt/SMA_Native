using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.Globales.Updater;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands
{
	public sealed class HandPickController : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			public float velocidadPosicion = 6f;

			public float velocidadRotacion = 999f;
		}

		[Serializable]
		public class Hand
		{
			public const int dedosTomandoMinCount = 3;

			[Range(0f, 1f)]
			public float w;

			[ReadOnlyUI]
			[SerializeField]
			private float m_LastW;

			[ReadOnlyUI]
			[SerializeField]
			private float m_wPulgar;

			[ReadOnlyUI]
			[SerializeField]
			private float m_wIndex;

			[ReadOnlyUI]
			[SerializeField]
			private float m_wMiddle;

			[ReadOnlyUI]
			[SerializeField]
			private float m_wAngular;

			[ReadOnlyUI]
			[SerializeField]
			private float m_wLittle;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_TomandoObjetoPhysico;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_dedosCollisionandoContraObjetoPhysico;

			[ReadOnlyUI]
			[SerializeField]
			private Vector3 m_startWorldPresionPoint;

			[ReadOnlyUI]
			[SerializeField]
			private Vector3 m_currentWorldPresionPointCentral;

			[ReadOnlyUI]
			[SerializeField]
			private Vector3 m_currentWorldPresionPointA;

			[ReadOnlyUI]
			[SerializeField]
			private Vector3 m_currentWorldPresionPointB;

			[ReadOnlyUI]
			[SerializeField]
			private Vector3 m_currentWorldPresionPointC;

			[ReadOnlyUI]
			[SerializeField]
			private Vector3 m_currentWorldPresionPointD;

			public bool canPick = true;

			public bool useCollision = true;

			public LayerMask? overrideLayerMask;

			[SerializeField]
			private ModificableDeBool m_cerrandoManoOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

			[SerializeField]
			private ModificableDeFloat m_dedosTomandoMinCountMod = new ModificableDeFloat(1f);

			[SerializeField]
			private ModificableDeBool m_puedeTomarObjetoPhysicoAnd = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

			private bool m_lastTmandoState;

			private bool m_lastTmandoDedosState;

			[SerializeField]
			[ReadOnlyUI]
			private CurrentHandler m_CurrentHandler;

			private List<(Collider, Vector3, Vector3)> m_collidersTomando = new List<(Collider, Vector3, Vector3)>();

			private BufferedCoolDown m_dedosTomandoBuffer = new BufferedCoolDown();

			[ReadOnlyUI]
			[SerializeField]
			private Side m_side;

			[ReadOnlyUI]
			[SerializeField]
			private HandPickController m_owner;

			public bool tomando
			{
				get
				{
					if (w != 1f)
					{
						return m_TomandoObjetoPhysico;
					}
					return true;
				}
			}

			public bool tomandoObjetoPhysico => m_TomandoObjetoPhysico;

			public bool dedosCollisionandoContraObjetoPhysico => m_dedosCollisionandoContraObjetoPhysico;

			public HandPickHandlerBase currentHandler => m_CurrentHandler?.handPickHandler;

			public IReadOnlyList<(Collider tomando, Vector3 punto, Vector3 normal)> collidersTomando => m_collidersTomando;

			public Vector3 currentWorldPresionPointCentral => m_currentWorldPresionPointCentral;

			public Vector3 currentWorldPresionPointA => m_currentWorldPresionPointA;

			public Vector3 currentWorldPresionPointB => m_currentWorldPresionPointB;

			public Vector3 currentWorldPresionPointC => m_currentWorldPresionPointC;

			public Vector3 currentWorldPresionPointD => m_currentWorldPresionPointD;

			public Vector3 startWorldPresionPoint => m_startWorldPresionPoint;

			public ModificableDeBool cerrandoManoOR => m_cerrandoManoOR;

			public ModificableDeFloat dedosTomandoMinCountMod => m_dedosTomandoMinCountMod;

			public ModificableDeBool puedeTomarObjetoPhysicoAnd => m_puedeTomarObjetoPhysicoAnd;

			public HandPickController owner => m_owner;

			public void Init(Side Side, HandPickController Owner)
			{
				m_owner = Owner;
				m_side = Side;
			}

			internal void OnEnable()
			{
				m_CurrentHandler = new CurrentHandler();
			}

			internal void OnDisable()
			{
				m_lastTmandoState = false;
				m_CurrentHandler = null;
			}

			internal void OInterComienza(InteraccionDeCharacter obj, HandPickHandlerBase handler)
			{
				if (handler.side == m_side)
				{
					m_CurrentHandler.interaccionDeCharacter = obj;
					m_CurrentHandler.handPickHandler = handler;
					m_CurrentHandler.dedosIK = handler?.GetComponent<DedosIK>();
					if (!m_CurrentHandler.isValid)
					{
						m_CurrentHandler.Clear();
					}
				}
			}

			internal void OInterTermina(InteraccionDeCharacter obj)
			{
				if (m_CurrentHandler.interaccionDeCharacter == obj)
				{
					m_CurrentHandler.SetDedosEnable(enabled: false);
					m_CurrentHandler.Clear();
				}
			}

			internal void Update(HandPickController controller)
			{
				if (!canPick || !m_CurrentHandler.isValid)
				{
					m_lastTmandoState = false;
					m_currentWorldPresionPointCentral = Vector3.zero;
					m_TomandoObjetoPhysico = false;
					w = 0f;
					m_wPulgar = (m_wIndex = (m_wMiddle = (m_wAngular = (m_wLittle = 0f))));
					m_dedosCollisionandoContraObjetoPhysico = false;
					m_collidersTomando.Clear();
					return;
				}
				m_CurrentHandler.SetDedosEnable(enabled: true);
				int num = 0;
				if (UpdateFinger(controller, m_CurrentHandler.handPickHandler.pulgar, m_CurrentHandler.dedosIK.pulgar, out var currentWorldPresionPoint, out var chocando, out var collisionPoint, out var collisionNormal, out m_wPulgar))
				{
					num++;
				}
				if (UpdateFinger(controller, m_CurrentHandler.handPickHandler.indice, m_CurrentHandler.dedosIK.indice, out var currentWorldPresionPoint2, out var chocando2, out var collisionPoint2, out var collisionNormal2, out m_wIndex))
				{
					num++;
				}
				if (UpdateFinger(controller, m_CurrentHandler.handPickHandler.medio, m_CurrentHandler.dedosIK.medio, out var currentWorldPresionPoint3, out var chocando3, out var collisionPoint3, out var collisionNormal3, out m_wMiddle))
				{
					num++;
				}
				if (UpdateFinger(controller, m_CurrentHandler.handPickHandler.angular, m_CurrentHandler.dedosIK.angular, out var currentWorldPresionPoint4, out var chocando4, out var collisionPoint4, out var collisionNormal4, out m_wAngular))
				{
					num++;
				}
				if (UpdateFinger(controller, m_CurrentHandler.handPickHandler.menique, m_CurrentHandler.dedosIK.menique, out var currentWorldPresionPoint5, out var chocando5, out var collisionPoint5, out var collisionNormal5, out m_wLittle))
				{
					num++;
				}
				m_currentWorldPresionPointA = currentWorldPresionPoint;
				m_currentWorldPresionPointB = currentWorldPresionPoint2;
				m_currentWorldPresionPointC = currentWorldPresionPoint5;
				m_currentWorldPresionPointD = m_CurrentHandler.handPickHandler.GetHandColliders().colliders.handCenter.boneCollider.bounds.center;
				currentWorldPresionPoint3 = Vector3.Lerp(currentWorldPresionPoint3, currentWorldPresionPoint2, 0.8f);
				currentWorldPresionPoint4 = Vector3.Lerp(currentWorldPresionPoint4, currentWorldPresionPoint2, 0.8f);
				currentWorldPresionPoint5 = Vector3.Lerp(currentWorldPresionPoint5, currentWorldPresionPoint2, 0.8f);
				Vector3 vector = (currentWorldPresionPoint2 + currentWorldPresionPoint3 + currentWorldPresionPoint4 + currentWorldPresionPoint5) / 4f;
				m_currentWorldPresionPointCentral = (vector + currentWorldPresionPoint) / 2f;
				int num2 = Mathf.Clamp(Mathf.CeilToInt(m_dedosTomandoMinCountMod.ModificarValor(3f)), 1, 5);
				bool flag = (m_lastTmandoDedosState = num >= num2);
				if (!m_dedosTomandoBuffer.IsBuffered(flag != m_lastTmandoDedosState, out var _) || flag)
				{
					m_lastTmandoDedosState = flag;
				}
				if (m_lastTmandoDedosState != flag)
				{
					Debug.LogWarning(Time.frameCount + " valor was bufered, valor real: " + flag + " pero se retorno: " + m_lastTmandoDedosState);
				}
				if (flag || !m_lastTmandoDedosState)
				{
					m_collidersTomando.Clear();
				}
				if (flag)
				{
					if (chocando != null)
					{
						m_collidersTomando.Add((chocando, collisionPoint, collisionNormal));
					}
					if (chocando2 != null)
					{
						m_collidersTomando.Add((chocando2, collisionPoint2, collisionNormal2));
					}
					if (chocando3 != null)
					{
						m_collidersTomando.Add((chocando3, collisionPoint3, collisionNormal3));
					}
					if (chocando4 != null)
					{
						m_collidersTomando.Add((chocando4, collisionPoint4, collisionNormal4));
					}
					if (chocando5 != null)
					{
						m_collidersTomando.Add((chocando5, collisionPoint5, collisionNormal5));
					}
				}
				bool flag2 = m_cerrandoManoOR.Or(valor: false);
				m_TomandoObjetoPhysico = flag2 && m_lastTmandoDedosState && m_collidersTomando.Count > 0;
				m_TomandoObjetoPhysico = m_puedeTomarObjetoPhysicoAnd.And(m_TomandoObjetoPhysico);
				m_dedosCollisionandoContraObjetoPhysico = m_TomandoObjetoPhysico && m_wPulgar < 1f && m_wIndex < 1f && m_wMiddle < 1f && m_wAngular < 1f && m_wLittle < 1f;
				if (m_lastTmandoState != tomando && tomando)
				{
					m_startWorldPresionPoint = m_currentWorldPresionPointCentral;
				}
				m_lastTmandoState = tomando;
				m_LastW = w;
			}

			private bool UpdateFinger(HandPickController controller, HandPickHandlerBase.Par par, DedosIK.Par parIK, out Vector3 currentWorldPresionPoint, out Collider chocando, out Vector3 collisionPoint, out Vector3 collisionNormal, out float fingerW)
			{
				float num = parIK.hand.transform.lossyScale.Escala();
				par.MoveTowardsPosePhysics(w, w, m_CurrentHandler.handPickHandler.config.outPowerPosicion, m_CurrentHandler.handPickHandler.config.outPowerRotacion, w > m_LastW || w == 1f || w == 0f, useCollision ? ((LayerMask?)null) : new LayerMask?(overrideLayerMask.HasValue ? overrideLayerMask.Value : controller.m_castingLayer), num, out var collisionando, out currentWorldPresionPoint, controller.config.velocidadPosicion * controller.velocidadMod * num, controller.config.velocidadRotacion * controller.velocidadMod, out var handSpacePosicion, out var handSpaceRotacion, out chocando, out collisionPoint, out collisionNormal, out fingerW);
				par.tipTarget.SetPositionAndRotation(handSpacePosicion, handSpaceRotacion);
				return collisionando;
			}

			internal void OnDrawGizmosSelected()
			{
				if (tomando)
				{
					Gizmos.color = Color.green;
					Gizmos.DrawSphere(m_startWorldPresionPoint, 0.01f);
					Gizmos.color = Color.red;
					Gizmos.DrawSphere(m_currentWorldPresionPointCentral, 0.01f);
				}
			}
		}

		[Serializable]
		private class CurrentHandler
		{
			[SerializeReference]
			public InteraccionDeCharacter interaccionDeCharacter;

			public HandPickHandlerBase handPickHandler;

			public DedosIK dedosIK;

			public bool isValid
			{
				get
				{
					if (interaccionDeCharacter != null && handPickHandler != null)
					{
						return handPickHandler.isValid;
					}
					return false;
				}
			}

			public void SetDedosEnable(bool enabled)
			{
				if (dedosIK != null && dedosIK.enabled != enabled)
				{
					dedosIK.enabled = enabled;
				}
			}

			public void Clear()
			{
				interaccionDeCharacter = null;
				handPickHandler = null;
				if (dedosIK != null && dedosIK.enabled)
				{
					dedosIK.enabled = false;
				}
				dedosIK = null;
			}
		}

		public float velocidadMod = 1f;

		public Config config = new Config();

		private IInteraccionesDeCharacter m_Interacciones;

		[SerializeField]
		private int m_handColliderLayer;

		[SerializeField]
		private Hand m_r = new Hand();

		[SerializeField]
		private Hand m_l = new Hand();

		private Character m_Character;

		[ReadOnlyUI]
		[SerializeField]
		private LayerMask m_castingLayer;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.afterFixedUpdates1;

		public Hand r => m_r;

		public Hand l => m_l;

		public LayerMask castingLayer => m_castingLayer;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Interacciones = this.GetComponentEnRoot<IInteraccionesDeCharacter>();
			if (m_Interacciones == null)
			{
				throw new ArgumentNullException("m_InteraccionesBasicasDeMale", "m_InteraccionesBasicasDeMale null reference.");
			}
			m_Character = this.GetComponentEnRoot<Character>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			if (!m_Interacciones.isAwaken)
			{
				m_Interacciones.ManualAwake();
			}
			m_r.Init(Side.R, this);
			m_l.Init(Side.L, this);
			int num = 0;
			for (int i = 0; i < 32; i++)
			{
				if (!Physics.GetIgnoreLayerCollision(m_handColliderLayer, i))
				{
					num |= i.ToLayerMask();
				}
			}
			m_castingLayer = num;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Interacciones.comenzada += M_InteraccionesBasicasDeMale_comenzada;
			m_Interacciones.terminada += M_InteraccionesBasicasDeMale_terminada;
			m_r.OnEnable();
			m_l.OnEnable();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_Interacciones != null)
			{
				m_Interacciones.comenzada -= M_InteraccionesBasicasDeMale_comenzada;
				m_Interacciones.terminada -= M_InteraccionesBasicasDeMale_terminada;
			}
			m_r.OnDisable();
			m_l.OnDisable();
		}

		private void M_InteraccionesBasicasDeMale_comenzada(InteraccionDeCharacter obj)
		{
			HandPickHandlerBase componentInChildren = obj.instancia.GetComponentInChildren<HandPickHandlerBase>();
			if (!(componentInChildren == null))
			{
				m_l.OInterComienza(obj, componentInChildren);
				m_r.OInterComienza(obj, componentInChildren);
			}
		}

		private void M_InteraccionesBasicasDeMale_terminada(InteraccionDeCharacter obj)
		{
			m_l.OInterTermina(obj);
			m_r.OInterTermina(obj);
		}

		public override void OnUpdateEvent1()
		{
			m_l.Update(this);
			m_r.Update(this);
		}

		private void OnDrawGizmosSelected()
		{
			m_l.OnDrawGizmosSelected();
			m_r.OnDrawGizmosSelected();
		}
	}
}
