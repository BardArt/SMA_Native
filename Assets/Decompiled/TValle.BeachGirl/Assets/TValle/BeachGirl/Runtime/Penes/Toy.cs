using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Penes
{
	[RequireComponent(typeof(PenisLinearChain))]
	public class Toy : Penetrador, IPropPeneConPartes, IPeneConPartes, IPene, IPertenecibleDeCharacter, IComponentStartable, IPeneSimple, IPenetrableProp
	{
		public const float disminucionDeMasa = 10f;

		public const float pointsDistance = 0.02f;

		public TipoDeProp tipoDeProp;

		private List<IPenisBlocker> m_blokers = new List<IPenisBlocker>();

		[ReadOnlyUI]
		[SerializeField]
		private Material[] m_materials;

		private PenetradorRenderers m_renders;

		private ModificableDeBool m_isBlockedOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		private IGrabableToy m_grabableLogic;

		public override Renderer mainRenderer => m_renders.main;

		public override IReadOnlyList<Renderer> allRenderer => m_renders.all;

		public override Transform lookAtTarget => m_skinSurfaceTransform;

		public ModificableDeBool isBlockedOR => m_isBlockedOR;

		public bool propEstaActivo
		{
			get
			{
				if (base.isActiveAndEnabled)
				{
					if (m_grabableLogic.estado != GrabbablePropEstado.NotGrabbedButActivated)
					{
						return m_grabableLogic.estado == GrabbablePropEstado.Grabbed;
					}
					return true;
				}
				return false;
			}
		}

		public Transform baseDeProp => m_grabableLogic.sensorBase;

		public float worldRadiusDeBaseDeProp => m_grabableLogic.sensorBaseWorldRadius;

		TipoDeProp IPenetrableProp.tipoDeProp => tipoDeProp;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_inmediateOwner.GetComponentsInChildren(m_blokers);
			if (m_blokers.Count == 0)
			{
				Debug.LogWarning("Ningun blokeador de pene ha sido encontrado", this);
			}
			Transform transform = base.penisLinearChain.skeletonRoot.parent;
			if (transform == null)
			{
				transform = base.penisLinearChain.skeletonRoot;
			}
			m_renders = transform.GetComponentInChildren<PenetradorRenderers>();
			if (m_renders == null)
			{
				throw new ArgumentNullException("m_renders", "m_renders null reference.");
			}
			m_materials = allRenderer?.SelectMany((Renderer r) => r.materials).ToArray();
			ModificadorDeMasaDeContactosUser componentNotNull = this.GetComponentNotNull<ModificadorDeMasaDeContactosUser>();
			componentNotNull.InitializedIgnoring();
			componentNotNull.GetAgaintsLayerModificable(12).ObtenerModificadorNotNull(this).valor.valor = 0.1f;
			componentNotNull.GetAgaintsLayerModificable(14).ObtenerModificadorNotNull(this).valor.valor = 0.2f;
			componentNotNull.GetAgaintsLayerModificable(18).ObtenerModificadorNotNull(this).valor.valor = 0.2f;
			componentNotNull.GetAgaintsLayerModificable(24).ObtenerModificadorNotNull(this).valor.valor = 1f / 3f;
			m_grabableLogic = GetComponentInParent<IGrabableToy>();
			if (m_grabableLogic == null)
			{
				throw new ArgumentNullException("m_grabableLogic", "m_grabableLogic null reference.");
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_materials == null)
			{
				return;
			}
			for (int i = 0; i < m_materials.Length; i++)
			{
				if (m_materials[i] != null)
				{
					UnityEngine.Object.Destroy(m_materials[i]);
				}
			}
		}

		public override bool IsBlocked()
		{
			bool valor = false;
			for (int i = 0; i < m_blokers.Count; i++)
			{
				if (m_blokers[i]?.blocked == true)
				{
					valor = true;
					break;
				}
			}
			return m_isBlockedOR.Or(valor);
		}

		bool IPene.isDestroyed => base.isDestroyed;

		bool IPene.isActiveAndEnabled => base.isActiveAndEnabled;

		string IPene.name => base.name;
	}
}
