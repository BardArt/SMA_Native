using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	public class EstimuloPorCambiarPose : InteracionEstimulanteBasica, IEstimuloPorCambiarPose, IInteracionEstimulanteBasica
	{
		[Serializable]
		private struct DataCambiarPose
		{
			public int poseIDPrincipal;

			[SerializeField]
			private List<int> m_posesID;

			public Estado orden;

			public bool cambioManualmente;

			public float velocidadRelativaEmulada;

			public List<int> posesID
			{
				get
				{
					if (m_posesID == null)
					{
						m_posesID = new List<int>();
					}
					return m_posesID;
				}
			}
		}

		public enum Estado
		{
			None,
			ejecutada,
			detenida
		}

		[SerializeField]
		private DataCambiarPose m_DataCambiarPose;

		public bool cambioManualmente
		{
			get
			{
				return m_DataCambiarPose.cambioManualmente;
			}
			set
			{
				m_DataCambiarPose.cambioManualmente = value;
			}
		}

		public float velocidadRelativaEmulada
		{
			get
			{
				return m_DataCambiarPose.velocidadRelativaEmulada;
			}
			set
			{
				m_DataCambiarPose.velocidadRelativaEmulada = value;
			}
		}

		public int poseIDPrincipal => m_DataCambiarPose.poseIDPrincipal;

		public Estado orden
		{
			get
			{
				return m_DataCambiarPose.orden;
			}
			set
			{
				m_DataCambiarPose.orden = value;
			}
		}

		public IReadOnlyList<int> posesID => m_DataCambiarPose.posesID;

		public TipoDeEstimuloCambiarPose tipoDeEstimuloCambiarPose
		{
			get
			{
				return TipoDeEstimuloCambiarPose.None;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		public void AddPose(ref CambioDePoseData data)
		{
			try
			{
				int poseID = data.poseID;
				if (poseID == 0)
				{
					Debug.LogWarning("fallo adicion de pose con id " + poseID, base.estimulado);
					Debug.LogException(new InvalidOperationException());
					return;
				}
				for (int i = 0; i < data.referenciaDeExponiendoPartes.Count; i++)
				{
					AddParteEstimulada(data.referenciaDeExponiendoPartes[i]);
				}
				int value = (int)PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor);
				if (data.referenciaDeExponiendoPartesSet.Contains(value))
				{
					m_DataCambiarPose.poseIDPrincipal = poseID;
				}
			}
			finally
			{
				if (m_DataCambiarPose.poseIDPrincipal == 0)
				{
					throw new InvalidOperationException();
				}
			}
		}

		[Obsolete("", true)]
		public void ActualizarPartePrincipal()
		{
		}

		public override void CopiarA(object resultado, bool convinarPartesEstimuladas)
		{
			base.CopiarA(resultado, convinarPartesEstimuladas);
			if (resultado is EstimuloPorCambiarPose estimuloPorCambiarPose)
			{
				estimuloPorCambiarPose.m_DataCambiarPose.orden = m_DataCambiarPose.orden;
				if (!convinarPartesEstimuladas)
				{
					estimuloPorCambiarPose.m_DataCambiarPose.posesID.Clear();
				}
				estimuloPorCambiarPose.m_DataCambiarPose.posesID.AddRange(m_DataCambiarPose.posesID);
				estimuloPorCambiarPose.m_DataCambiarPose.poseIDPrincipal = m_DataCambiarPose.poseIDPrincipal;
				estimuloPorCambiarPose.m_DataCambiarPose.cambioManualmente = m_DataCambiarPose.cambioManualmente;
				estimuloPorCambiarPose.m_DataCambiarPose.velocidadRelativaEmulada = m_DataCambiarPose.velocidadRelativaEmulada;
			}
		}

		public override void Clear()
		{
			base.Clear();
			m_DataCambiarPose.posesID.Clear();
			m_DataCambiarPose.poseIDPrincipal = 0;
			m_DataCambiarPose.orden = Estado.None;
			m_DataCambiarPose.cambioManualmente = false;
			m_DataCambiarPose.velocidadRelativaEmulada = 0f;
		}

		protected override bool ConvinableCon(InteracionEstimulanteBasica other)
		{
			if (!(other is EstimuloPorCambiarPose estimuloPorCambiarPose))
			{
				return false;
			}
			return estimuloPorCambiarPose.m_DataCambiarPose.orden == m_DataCambiarPose.orden;
		}
	}
}
