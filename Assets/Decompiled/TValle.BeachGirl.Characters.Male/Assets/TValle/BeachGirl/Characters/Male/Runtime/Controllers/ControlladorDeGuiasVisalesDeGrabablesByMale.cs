using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers.Interacciones;
using Assets.TValle.BeachGirl.Runtime.Guias;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands.GrabingScripts;
using Assets._ReusableScripts.CuchiCuchi.Interactables;
using Assets._ReusableScripts.Globales.Updater;
using InterfaceFields;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers
{
	public sealed class ControlladorDeGuiasVisalesDeGrabablesByMale : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		internal class GrabPoses
		{
			[ConstraintType(typeof(IGrabPose), true)]
			[SerializeField]
			private UnityEngine.Object m_grabOwnPenis;

			public IGrabPose grabOwnPenis
			{
				get
				{
					return m_grabOwnPenis as IGrabPose;
				}
				private set
				{
					m_grabOwnPenis = value as UnityEngine.Object;
				}
			}

			public bool IsValid()
			{
				return grabOwnPenis != null;
			}
		}

		[SerializeField]
		private GameObject m_DrawOnTopVolumes;

		[SerializeField]
		private ModificableDeBool m_DrawOnTopOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		private GuiasParaInteraccionesMaleHelper m_GuiasParaInteraccionesMaleHelper;

		private HandMaleGrabPenisHandler m_HandMaleGrabPenisHandler;

		[SerializeField]
		private GrabPoses m_poses = new GrabPoses();

		public GameObject guiaPrefab;

		public GuiaVisualInteractable.Config config = new GuiaVisualInteractable.Config();

		[ReadOnlyUI]
		public GuiaVisualDeGrabableByMale grabOwnPenis;

		private GuiaVisualDeGrabableByMale[] m_guias;

		private Dictionary<IGrabPose, GuiaVisualDeGrabableByMale> m_dic;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			ICharacter componentEnRoot = this.GetComponentEnRoot<ICharacter>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			if (!componentEnRoot.isAwaken)
			{
				componentEnRoot.ManualAwake();
			}
			if (m_DrawOnTopVolumes == null)
			{
				throw new ArgumentNullException("m_DrawOnTopVolumes", "m_DrawOnTopVolumes null reference.");
			}
			m_GuiasParaInteraccionesMaleHelper = this.GetComponentEnRoot<GuiasParaInteraccionesMaleHelper>();
			if (m_GuiasParaInteraccionesMaleHelper == null)
			{
				throw new ArgumentNullException("m_GuiasParaInteraccionesMaleHelper", "m_GuiasParaInteraccionesMaleHelper null reference.");
			}
			m_HandMaleGrabPenisHandler = this.GetComponentEnRoot<HandMaleGrabPenisHandler>();
			if (m_HandMaleGrabPenisHandler == null)
			{
				throw new ArgumentNullException("m_HandMaleGrabPenisHandler", "m_HandMaleGrabPenisHandler null reference.");
			}
			if (guiaPrefab == null)
			{
				throw new ArgumentNullException("guiaPrefab", "guiaPrefab null reference.");
			}
			if (!m_poses.IsValid())
			{
				throw new NullReferenceException("Faltan Referencias de poses.");
			}
			grabOwnPenis = base.transform.FindChildNotNull("grabOwnPenis").GetComponentNotNull<GuiaVisualDeGrabableByMale>();
			Renderer component = guiaPrefab.GetComponent<Renderer>();
			grabOwnPenis.Init(m_poses.grabOwnPenis, m_HandMaleGrabPenisHandler, component, config, m_DrawOnTopOR.ObtenerModificadorNotNull(grabOwnPenis), m_GuiasParaInteraccionesMaleHelper.guias.holdPenisHand, m_GuiasParaInteraccionesMaleHelper.guias.holdPenisHand);
			List<GuiaVisualDeGrabableByMale> source = new List<GuiaVisualDeGrabableByMale> { grabOwnPenis };
			m_guias = source.Distinct().ToArray();
			m_dic = m_guias.ToDictionary((GuiaVisualDeGrabableByMale guia) => guia.grabPose);
		}

		public override void OnUpdateEvent1()
		{
			bool activeSelf = m_DrawOnTopVolumes.activeSelf;
			bool flag = m_DrawOnTopOR.Or(valor: false);
			if (activeSelf != flag)
			{
				m_DrawOnTopVolumes.SetActive(flag);
			}
		}
	}
}
