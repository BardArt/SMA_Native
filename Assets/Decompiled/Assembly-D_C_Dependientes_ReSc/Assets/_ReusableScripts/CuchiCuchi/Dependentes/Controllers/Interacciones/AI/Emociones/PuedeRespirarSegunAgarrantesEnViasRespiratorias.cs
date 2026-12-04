using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Respiracion;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones
{
	public sealed class PuedeRespirarSegunAgarrantesEnViasRespiratorias : CustomUpdatedMonobehaviourBase, ICharacterPuedeHablar
	{
		public bool narizBlokeadaFrame;

		public bool bocaBlokeadaFrame;

		public bool narizBlokeada;

		public bool bocaBlokeada;

		private CoolDown m_CoolDown = new CoolDown();

		private FemaleSkins m_FemaleSkins;

		private RespiracionEngine m_RespiracionEngine;

		private ICharacterGestuable m_ICharacterGestuable;

		[SerializeReference]
		private ModificadorDeBool m_puedeRespirarPorNariz;

		[SerializeReference]
		private ModificadorDeBool m_puedeRespirarPorBoca;

		[SerializeReference]
		private ModificadorDeBool m_bocaSellada;

		[SerializeReference]
		private ModificadorDeFloat m_demandaDeOxigenoMod;

		private EmulatedHitSkin.OnColliderFound m_onFoundDelegate;

		[SerializeField]
		private BufferedCoolDown m_narizBuffer = new BufferedCoolDown();

		[SerializeField]
		private BufferedCoolDown m_bocaBuffer = new BufferedCoolDown();

		private HashSetList<AgarranteObjeto> m_agarrantesEncontrados = new HashSetList<AgarranteObjeto>();

		private static Collider[] m_results = new Collider[100];

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.onAI0;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			m_narizBuffer.bufferTime = 2f;
			m_narizBuffer.bufferResetTime = 0.5f;
			m_bocaBuffer.bufferTime = 2f;
			m_bocaBuffer.bufferResetTime = 0.5f;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_FemaleSkins = this.GetComponentEnRoot<FemaleSkins>();
			if (m_FemaleSkins == null)
			{
				throw new ArgumentNullException("m_FemaleSkins", "m_FemaleSkins null reference.");
			}
			m_onFoundDelegate = OnColliderFound;
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
			m_ICharacterGestuable = this.GetComponentEnRoot<ICharacterGestuable>();
			if (m_ICharacterGestuable == null)
			{
				throw new ArgumentNullException("m_ICharacterGestuable", "m_ICharacterGestuable null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_puedeRespirarPorNariz = m_RespiracionEngine.puedeRespirarPorNarizAND.ObtenerModificadorNotNull(this);
			m_puedeRespirarPorBoca = m_RespiracionEngine.puedeRespirarPorBocaAND.ObtenerModificadorNotNull(this);
			m_bocaSellada = m_ICharacterGestuable.bocaSelladaOverrideOR.ObtenerModificadorNotNull(this);
			m_demandaDeOxigenoMod = m_RespiracionEngine.demandaDeOxigenoModificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_puedeRespirarPorNariz?.TryRemoverDeOwner();
			m_puedeRespirarPorBoca?.TryRemoverDeOwner();
			m_bocaSellada?.TryRemoverDeOwner();
			m_demandaDeOxigenoMod?.TryRemoverDeOwner();
			m_puedeRespirarPorNariz = null;
			m_puedeRespirarPorBoca = null;
			m_bocaSellada = null;
			m_demandaDeOxigenoMod = null;
		}

		public override void OnUpdateEvent1()
		{
			if (m_CoolDown.isOn)
			{
				return;
			}
			m_demandaDeOxigenoMod.valor.valor = 1f;
			try
			{
				SingleCapsuleProxyHitSkin nariz = m_FemaleSkins.hitSkins.partes.nariz;
				nariz.DoCheckPublic(m_onFoundDelegate, m_agarrantesEncontrados, 3f);
				MultipleSphereProxyHitSkin labios = m_FemaleSkins.hitSkins.partes.labios;
				nariz.DoCheckPublic(m_onFoundDelegate, m_agarrantesEncontrados, 8f);
				narizBlokeadaFrame = SkinEsBlokeada(m_agarrantesEncontrados, nariz);
				bocaBlokeadaFrame = SkinEsBlokeada(m_agarrantesEncontrados, labios);
				bool signalExiste = narizBlokeadaFrame != narizBlokeada;
				if (!m_narizBuffer.IsBuffered(signalExiste, out var _))
				{
					narizBlokeada = narizBlokeadaFrame;
				}
				bool signalExiste2 = bocaBlokeadaFrame != bocaBlokeada;
				if (!m_narizBuffer.IsBuffered(signalExiste2, out var _))
				{
					bocaBlokeada = bocaBlokeadaFrame;
				}
				m_puedeRespirarPorNariz.valor.valor = !narizBlokeada;
				m_puedeRespirarPorBoca.valor.valor = !bocaBlokeada;
				m_bocaSellada.valor.valor = bocaBlokeada;
				if (narizBlokeada)
				{
					m_demandaDeOxigenoMod.valor.valor = m_demandaDeOxigenoMod.valor.valor * 2f;
				}
				if (bocaBlokeada)
				{
					m_demandaDeOxigenoMod.valor.valor = m_demandaDeOxigenoMod.valor.valor * 2f;
				}
			}
			finally
			{
				m_CoolDown.ApplyNext(0.25f.Random(0.5f));
				m_agarrantesEncontrados.Clear();
			}
		}

		private void OnColliderFound(Collider collider, object data, EmulatedHitSkin sender)
		{
			AgarranteObjeto agarranteObjeto = collider.attachedRigidbody?.GetComponent<AgarranteObjeto>();
			if (agarranteObjeto != null && agarranteObjeto.agarrando)
			{
				m_agarrantesEncontrados.Add(agarranteObjeto);
			}
		}

		private static bool SkinEsBlokeada(IReadOnlyList<AgarranteObjeto> agarrantesEncontrados, HitSkinBasica skin)
		{
			for (int i = 0; i < agarrantesEncontrados.Count; i++)
			{
				AgarranteObjeto agarrante = agarrantesEncontrados[i];
				GetCastFromAgarrante(out var point, out var radius, agarrante);
				if (DoOverlap(point, radius, skin))
				{
					return true;
				}
			}
			return false;
		}

		private static void GetCastFromAgarrante(out Vector3 point, out float radius, AgarranteObjeto agarrante)
		{
			Vector3 currentAgarrandoPosicionA = agarrante.currentAgarrandoPosicionA;
			Vector3 currentAgarrandoPosicionB = agarrante.currentAgarrandoPosicionB;
			Vector3 currentAgarrandoPosicionC = agarrante.currentAgarrandoPosicionC;
			Vector3 currentAgarrandoPosicionD = agarrante.currentAgarrandoPosicionD;
			point = (currentAgarrandoPosicionA + currentAgarrandoPosicionB + currentAgarrandoPosicionC + currentAgarrandoPosicionD) / 4f;
			radius = Mathf.Max(Vector3.Distance(point, currentAgarrandoPosicionA), Mathf.Max(Vector3.Distance(point, currentAgarrandoPosicionB), Mathf.Max(Vector3.Distance(point, currentAgarrandoPosicionC), Vector3.Distance(point, currentAgarrandoPosicionD))));
		}

		private static bool DoOverlap(Vector3 point, float radius, HitSkinBasica skin)
		{
			int num = 0;
			try
			{
				LayerMask layerMask = default(LayerMask);
				for (int i = 0; i < skin.skinColliders.Count; i++)
				{
					layerMask = (int)layerMask | (1 << skin.skinColliders[i].gameObject.layer);
				}
				num = Physics.OverlapSphereNonAlloc(point, radius, m_results, layerMask, QueryTriggerInteraction.Ignore);
				int num2 = 0;
				for (int j = 0; j < num; j++)
				{
					Collider item = m_results[j];
					if (skin.skinCollidersSet.Contains(item))
					{
						num2++;
					}
				}
				return num2 >= skin.skinColliders.Count;
			}
			finally
			{
				Array.Clear(m_results, 0, num);
			}
		}

		public bool PuedeIntentarHablar(out bool duracionEsIndefinida)
		{
			duracionEsIndefinida = true;
			return true;
		}

		public bool PuedeHablarConClaridad(out bool duracionEsIndefinida)
		{
			duracionEsIndefinida = true;
			return !bocaBlokeada;
		}
	}
}
