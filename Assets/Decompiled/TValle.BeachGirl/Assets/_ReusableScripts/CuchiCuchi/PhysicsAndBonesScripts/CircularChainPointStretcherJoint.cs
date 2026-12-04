using System;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public class CircularChainPointStretcherJoint : ChainPointStretcherJoint
	{
		[Serializable]
		public class DriveFixConfiguracion
		{
			[Tooltip("tamaño de la unidad a trabajar")]
			public float unidad = 0.01f;

			[Range(0f, 10f)]
			[Tooltip("modificara apertura drive")]
			public float modPorUnidadDeApertura = 1.001f;

			[Range(0f, 1000f)]
			[Tooltip("modificara apertura drive")]
			public float expPorUnidadDeApertura = 1000f;

			[Range(0f, 10f)]
			[Tooltip("modificara apertura drive TAMBIEN negativamente")]
			public float modPorUnidadDeProfundidad = 1f;
		}

		[SerializeField]
		[ReadOnlyUI]
		private BoneStretchedChain m_circularChain;

		private Vector3 m_outLocalDirecition;

		[SerializeField]
		[ReadOnlyUI]
		private float m_defaultProfundidad;

		[SerializeField]
		[ReadOnlyUI]
		private float m_defaultApertura;

		[SerializeField]
		[ReadOnlyUI]
		private int m_puntoID;

		[NonSerialized]
		private JointDrivesAdmin.Modificador m_modificador;

		public DriveFixConfiguracion driveFixConfiguracion = new DriveFixConfiguracion();

		public int puntoID => m_puntoID;

		public BoneStretchedChain parent8PointChain => m_circularChain;

		public JointDrivesAdmin.Modificador driveFixModificadores => m_modificador;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_circularChain = parentChain as BoneStretchedChain;
			if (m_circularChain == null)
			{
				throw new ArgumentNullException("m_circularChain", "m_circularChain null reference.");
			}
			m_puntoID = m_circularChain.ObtenerPunto(this);
			m_defaultApertura = m_circularChain.ObtenerApertura(m_puntoID);
			m_defaultProfundidad = m_circularChain.ObtenerProfundidad(m_puntoID);
			m_modificador = base.jointDrivesAdmin.AñadirModificador(123);
			m_outLocalDirecition = base.transform.InverseTransformDirection(base.otherBody.transform.position - m_circularChain.centroDePuntos.position).normalized;
		}

		public void AbrirUnPoquito(float acceleracion)
		{
			Vector3 vector = base.transform.TransformDirection(m_outLocalDirecition);
			base.otherBody.AddForce(vector * acceleracion, ForceMode.Acceleration);
		}

		public void UpdateDrives()
		{
			m_circularChain.ObtenerAperturaYProfundidad(m_puntoID, out var apertura, out var profundidad);
			profundidad = Mathf.Abs(profundidad);
			UpdateDrives(apertura, profundidad, m_defaultApertura);
		}

		public void UpdateDrives(float currentApertura, float currentProfundidad, float minApertura)
		{
			if (driveFixConfiguracion.unidad <= 0f)
			{
				throw new InvalidOperationException();
			}
			try
			{
				float num = currentApertura - minApertura;
				float num2 = currentProfundidad - m_defaultProfundidad;
				num = ((num < 0f) ? 0f : num);
				num2 = ((num2 < 0f) ? 0f : num2);
				float num3 = num / driveFixConfiguracion.unidad;
				float num4 = num2 / driveFixConfiguracion.unidad;
				float f = 1f + num3 * (driveFixConfiguracion.modPorUnidadDeApertura - 1f);
				float num5 = 1f + num4 * (driveFixConfiguracion.modPorUnidadDeProfundidad - 1f);
				driveFixModificadores.z = Mathf.Pow(f, driveFixConfiguracion.expPorUnidadDeApertura) / num5;
				base.jointDrivesAdmin.FixDrivers();
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
