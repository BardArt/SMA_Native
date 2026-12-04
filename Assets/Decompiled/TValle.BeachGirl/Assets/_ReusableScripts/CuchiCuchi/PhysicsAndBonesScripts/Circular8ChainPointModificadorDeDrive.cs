using System;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[Obsolete]
	[RequireComponent(typeof(CircularChainPointStretcherJoint))]
	public class Circular8ChainPointModificadorDeDrive : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Configuracion
		{
			[Tooltip("tamaño de la unidad a trabajar")]
			public float unidad = 0.01f;

			[Range(0f, 10f)]
			[Tooltip("modificara apertura drive")]
			public float modPorUnidadDeApertura = 1.01f;

			[Range(0f, 10f)]
			[Tooltip("modificara apertura drive")]
			public float expPorUnidadDeApertura = 1.5f;

			[Range(0f, 10f)]
			[Tooltip("modificara apertura drive TAMBIEN")]
			public float modPorUnidadDeProfundidad = 1.005f;
		}

		[SerializeField]
		protected GlobalUpdater.UpdateType m_UpdateEvent2 = GlobalUpdater.UpdateType.fixedUpdate2;

		[SerializeField]
		[ReadOnlyUI]
		private Circular8BoneChain m_circularChain;

		[SerializeField]
		[ReadOnlyUI]
		private float m_defaultProfundidad;

		[SerializeField]
		[ReadOnlyUI]
		private float m_defaultApertura;

		[SerializeField]
		[ReadOnlyUI]
		private Circular8BoneChain.Punto m_puntoEnum;

		private JointDrivesAdmin.Modificador m_modificador;

		private CircularChainPointStretcherJoint m_point;

		public Configuracion configuracion = new Configuracion();

		public new GlobalUpdater.UpdateType updateEvent2
		{
			get
			{
				return m_UpdateEvent2;
			}
			set
			{
				m_UpdateEvent2 = value;
			}
		}

		public sealed override int updateEvent2Index => (int)m_UpdateEvent2;

		public JointDrivesAdmin.Modificador driveModificadores => m_modificador;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_point = GetComponent<CircularChainPointStretcherJoint>();
			if (m_point == null)
			{
				throw new ArgumentNullException("m_point", "m_point null reference.");
			}
			m_circularChain = m_point.parentChain as Circular8BoneChain;
			if (m_circularChain == null)
			{
				throw new ArgumentNullException("m_circularChain", "m_circularChain null reference.");
			}
			m_puntoEnum = m_circularChain.ObtenerPuntoEnum(m_point);
			m_defaultApertura = m_circularChain.ObtenerApertura(m_puntoEnum);
			m_defaultProfundidad = m_circularChain.ObtenerProfundidad(m_puntoEnum);
			m_modificador = m_point.jointDrivesAdmin.AñadirModificador(GetInstanceID());
		}

		public override void OnUpdateEvent2()
		{
			base.OnUpdateEvent2();
			UpdateDrive();
		}

		public void UpdateDrive()
		{
			m_circularChain.ObtenerAperturaYProfundidad(m_puntoEnum, out var apertura, out var profundidad);
			profundidad = Mathf.Abs(profundidad);
			UpdateDrive(apertura, profundidad, m_defaultApertura, m_defaultProfundidad);
		}

		public void UpdateDrive(float currentApertura, float currentProfundidad, float minApertura, float minProfundidad)
		{
			if (configuracion.unidad <= 0f)
			{
				throw new InvalidOperationException();
			}
			float num = currentApertura - minApertura;
			float num2 = currentProfundidad - minProfundidad;
			num = ((num < 0f) ? 0f : num);
			num2 = ((num2 < 0f) ? 0f : num2);
			float num3 = num / configuracion.unidad;
			float num4 = num2 / configuracion.unidad;
			float f = 1f + num3 * configuracion.modPorUnidadDeApertura;
			float num5 = 1f + num4 * configuracion.modPorUnidadDeProfundidad;
			driveModificadores.z = Mathf.Pow(f, configuracion.expPorUnidadDeApertura) * num5;
			m_point.jointDrivesAdmin.FixDrivers();
		}
	}
}
