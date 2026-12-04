using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Puntos;
using UnityEngine;

namespace Assets.Base.Joints.Runtime.Chains
{
	public class SingleInvertedPointChain : AplicableCustomMonobehaviour
	{
		[ReadOnlyUI]
		[SerializeField]
		private Rigidbody m_kinematic;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_dinamic;

		[ReadOnlyUI]
		[SerializeField]
		private PuntoGenerico m_punto;

		[SerializeField]
		private PuntoGenerico.Configuracion m_config = PuntoGenerico.Configuracion.defaultInverted();

		public PuntoGenerico.Configuracion config => m_config;

		public PuntoGenerico punto => m_punto;

		public void Init(Transform dinamic, Transform kinematic, Transform scaler = null)
		{
			m_kinematic = kinematic.GetComponentNotNull<Rigidbody>();
			m_dinamic = dinamic;
			m_punto = GetPoint(m_kinematic.transform, m_dinamic, scaler, m_config);
			m_punto.SetManualStart();
			Initialize();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_punto.ManualStart();
		}

		public void FixPoint()
		{
			m_punto?.FixAdmins();
		}

		private static PuntoGenerico GetPoint(Transform jointTransform, Transform targetTransform, Transform scalerBone, PuntoGenerico.Configuracion config)
		{
			PuntoGenerico puntoGenerico = jointTransform.gameObject.AddComponent<PuntoGenerico>();
			puntoGenerico.isInverted = true;
			puntoGenerico.configuracion = config;
			puntoGenerico.jointTransform = jointTransform;
			puntoGenerico.targetBodyTransform = targetTransform;
			puntoGenerico.scalerBone = scalerBone;
			return puntoGenerico;
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "ReAplicar Configuracion",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			FixPoint();
		}
	}
}
