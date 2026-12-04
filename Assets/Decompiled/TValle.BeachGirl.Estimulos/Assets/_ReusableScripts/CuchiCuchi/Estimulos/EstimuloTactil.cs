using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos
{
	[Serializable]
	public class EstimuloTactil : InteracionEstimulanteBasica
	{
		[Serializable]
		private struct DataTactilBase
		{
			public TipoDeEstimuloTactil tipoDeEstimuloTactil;

			public TipoDeEstimuloTactilInvertido tipoDeEstimuloTactilInvertido;

			public int cantidadDeContanctos;

			public Vector3 velocidadEstimuladoEmulada;

			public Vector3 velocidadEstimulanteEmulada;

			public Vector3 velocidadRelativaEmulada;

			public float velocidadRelativaEmuladaMaxima;

			public float velocidadRelativaEmuladaTotal;

			public bool esDePhysicsEngine;

			public Vector3 velocidadRelativaPhysics;

			public float velocidadRelativaPhysicsMagnitud;

			public Vector3 impulsoPhysics;
		}

		[SerializeField]
		private DataTactilBase m_DataTactilBase;

		public TipoDeEstimuloTactil tipoDeEstimuloTactil => m_DataTactilBase.tipoDeEstimuloTactil;

		public TipoDeEstimuloTactilInvertido tipoDeEstimuloTactilInvertido => m_DataTactilBase.tipoDeEstimuloTactilInvertido;

		public int cantidadDeContanctos
		{
			get
			{
				return m_DataTactilBase.cantidadDeContanctos;
			}
			set
			{
				m_DataTactilBase.cantidadDeContanctos = value;
			}
		}

		public Vector3 velocidadEstimuladoEmulada
		{
			get
			{
				return m_DataTactilBase.velocidadEstimuladoEmulada;
			}
			set
			{
				m_DataTactilBase.velocidadEstimuladoEmulada = value;
			}
		}

		public Vector3 velocidadEstimulanteEmulada
		{
			get
			{
				return m_DataTactilBase.velocidadEstimulanteEmulada;
			}
			set
			{
				m_DataTactilBase.velocidadEstimulanteEmulada = value;
			}
		}

		public Vector3 velocidadRelativaEmulada
		{
			get
			{
				return m_DataTactilBase.velocidadRelativaEmulada;
			}
			set
			{
				m_DataTactilBase.velocidadRelativaEmulada = value;
			}
		}

		public float velocidadRelativaEmuladaMaxima
		{
			get
			{
				return m_DataTactilBase.velocidadRelativaEmuladaMaxima;
			}
			set
			{
				m_DataTactilBase.velocidadRelativaEmuladaMaxima = value;
			}
		}

		public float velocidadRelativaEmuladaTotal
		{
			get
			{
				return m_DataTactilBase.velocidadRelativaEmuladaTotal;
			}
			set
			{
				m_DataTactilBase.velocidadRelativaEmuladaTotal = value;
			}
		}

		public bool esDePhysicsEngine
		{
			get
			{
				return m_DataTactilBase.esDePhysicsEngine;
			}
			set
			{
				m_DataTactilBase.esDePhysicsEngine = value;
			}
		}

		public Vector3 velocidadRelativaPhysics
		{
			get
			{
				return m_DataTactilBase.velocidadRelativaPhysics;
			}
			set
			{
				m_DataTactilBase.velocidadRelativaPhysics = value;
			}
		}

		public float velocidadRelativaPhysicsMagnitud
		{
			get
			{
				return m_DataTactilBase.velocidadRelativaPhysicsMagnitud;
			}
			set
			{
				m_DataTactilBase.velocidadRelativaPhysicsMagnitud = value;
			}
		}

		public Vector3 impulsoPhysics
		{
			get
			{
				return m_DataTactilBase.impulsoPhysics;
			}
			set
			{
				m_DataTactilBase.impulsoPhysics = value;
			}
		}

		public override void CopiarA(object resultado, bool convinarPartesEstimuladas)
		{
			base.CopiarA(resultado, convinarPartesEstimuladas);
			if (resultado is EstimuloTactil estimuloTactil)
			{
				estimuloTactil.m_DataTactilBase = m_DataTactilBase;
			}
		}

		public override void Clear()
		{
			base.Clear();
			m_DataTactilBase = default(DataTactilBase);
		}

		protected override bool ConvinableCon(InteracionEstimulanteBasica other)
		{
			if (!(other is EstimuloTactil estimuloTactil))
			{
				return false;
			}
			return estimuloTactil.m_DataTactilBase.tipoDeEstimuloTactil == m_DataTactilBase.tipoDeEstimuloTactil;
		}

		public void SetTipoDeEstimuloTactil(TipoDeEstimuloTactil tipo)
		{
			m_DataTactilBase.tipoDeEstimuloTactil = tipo;
		}

		public void SetTipoDeEstimuloTactil(TipoDeEstimuloTactilInvertido tipoInvertido)
		{
			m_DataTactilBase.tipoDeEstimuloTactilInvertido = tipoInvertido;
		}
	}
}
