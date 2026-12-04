using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime
{
	[RequireComponent(typeof(Character))]
	public sealed class AgarranteCharacter : CustomUpdatedMonobehaviourBase, IAgarranteCharacter
	{
		[ReadOnlyUI]
		[SerializeField]
		private AgarranteObjeto[] m_agarrantes;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_listoParaAgarrar;

		[ReadOnlyUI]
		[SerializeField]
		private HandControllerV2 m_HandControllerV2;

		[ReadOnlyUI]
		[SerializeField]
		private HandPickController m_HandPickController;

		private Character m_Character;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public Character character => m_Character;

		public IReadOnlyList<AgarranteObjeto> agarrantes => m_agarrantes;

		public bool listoParaAgarrar => m_listoParaAgarrar;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = GetComponent<Character>();
			m_HandControllerV2 = GetComponentInChildren<HandControllerV2>();
			if (m_HandControllerV2 == null)
			{
				throw new ArgumentNullException("m_HandControllerV2", "m_HandControllerV2 null reference.");
			}
			m_HandPickController = GetComponentInChildren<HandPickController>();
			if (m_HandPickController == null)
			{
				throw new ArgumentNullException("m_HandPickController", "m_HandPickController null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_agarrantes = GetComponentsInChildren<AgarranteObjeto>();
			m_agarrantes.ForEach(delegate(AgarranteObjeto a)
			{
				a.Init(this);
			});
		}

		public override void OnUpdateEvent1()
		{
			m_listoParaAgarrar = m_HandControllerV2.isActiveAndEnabled && m_HandControllerV2.tipoDePose == HandTipoDePose.massage && m_HandPickController.isActiveAndEnabled && m_HandPickController.r.w > 0f;
		}

		public bool ListoParaAgarrarCon(AgarranteObjeto agarrante)
		{
			if (listoParaAgarrar && !agarrante.sosteniendo)
			{
				return agarrantes.Contains(agarrante);
			}
			return false;
		}
	}
}
