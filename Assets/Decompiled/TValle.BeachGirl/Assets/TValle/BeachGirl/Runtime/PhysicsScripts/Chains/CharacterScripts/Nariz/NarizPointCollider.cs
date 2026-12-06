using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Mapas.Runtime;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.SkinningShaping.SystemasLocales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Nariz
{
	public class NarizPointCollider : BodyPartCollider
	{
		[Serializable]
		public class Configuracion
		{
			public PhysicsMaterial material;

			public float initialRadius = 0.0075f;

			public float initialHeight = 0.0085f;
		}

		private CapsuleCollider m_collider;

		private HashSet<Collider> m_misColliders;

		public Configuracion configuracion = new Configuracion();

		[SerializeField]
		[ReadOnlyUI]
		private string m_guiaNameForward;

		[SerializeField]
		[ReadOnlyUI]
		private string m_guiaNameL;

		[SerializeField]
		[ReadOnlyUI]
		private string m_guiaNameR;

		private SysLocSkinShapeVertexTransforms m_guias;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.onAI2;

		protected override HashSet<Collider> misColliders => m_misColliders;

		public override float contactOffset => 0.001f;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_guiaNameForward = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.nariz_F;
			m_guiaNameL = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.nariz_L;
			m_guiaNameR = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.nariz_R;
			Animator bodyAnimator = this.GetRoot().bodyAnimator;
			Renderer renderer = MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerRenderer(bodyAnimator, MapaSingleton<MapaSingletonDeMainSkins>.instance.body);
			m_guias = renderer.GetComponentInChildren<SysLocSkinShapeVertexTransforms>();
			if (m_guias == null)
			{
				throw new ArgumentNullException("m_guias", "m_guias null reference.");
			}
			m_collider = base.transform.CreateChild(base.name + "_Collider").GetComponentNotNull<CapsuleCollider>();
			if (configuracion.material != null)
			{
				m_collider.sharedMaterial = configuracion.material;
			}
			m_collider.radius = configuracion.initialRadius;
			m_misColliders = new HashSet<Collider> { m_collider };
			initColliders();
		}

		public override void OnUpdateEvent1()
		{
			if (m_guias.initiated)
			{
				if (!m_guias.transPorNombre.TryGetValue(m_guiaNameForward, out var value))
				{
					throw new InvalidOperationException();
				}
				if (!m_guias.transPorNombre.TryGetValue(m_guiaNameL, out var value2))
				{
					throw new InvalidOperationException();
				}
				if (!m_guias.transPorNombre.TryGetValue(m_guiaNameR, out var value3))
				{
					throw new InvalidOperationException();
				}
				Vector3 position = value2.position;
				Vector3 position2 = value3.position;
				Vector3 position3 = value.position;
				Vector3 vector = (position + position2) / 2f;
				Vector3 vector2 = position - vector;
				Vector3 vector3 = position3 - vector;
				float magnitude = vector2.magnitude;
				float magnitude2 = vector3.magnitude;
				int direction;
				float num;
				float num2;
				if (magnitude2 >= magnitude)
				{
					direction = 2;
					num = magnitude;
					num2 = magnitude2 * 2f;
				}
				else
				{
					direction = 0;
					num = magnitude2;
					num2 = magnitude * 2f;
				}
				Transform transform = m_collider.transform;
				float num3 = transform.lossyScale.Escala();
				m_collider.center = transform.InverseTransformPoint(vector);
				m_collider.direction = direction;
				m_collider.radius = num / num3;
				m_collider.height = num2 / num3;
				transform.rotation = Quaternion.LookRotation(position3 - vector, base.transform.up);
			}
		}
	}
}
