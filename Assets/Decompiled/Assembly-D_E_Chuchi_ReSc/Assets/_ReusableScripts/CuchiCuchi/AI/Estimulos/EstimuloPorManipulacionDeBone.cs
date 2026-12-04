using System;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	public class EstimuloPorManipulacionDeBone : InteracionEstimulanteBasica, IEstimuloPorMovimientoDeBone, IInteracionEstimulanteBasica
	{
		[Serializable]
		private struct DataManipulacion
		{
			public float velocidadRelativaEmulada;
		}

		[SerializeField]
		private DataManipulacion m_DataManipulacion;

		public float velocidadRelativaEmulada
		{
			get
			{
				return m_DataManipulacion.velocidadRelativaEmulada;
			}
			set
			{
				m_DataManipulacion.velocidadRelativaEmulada = value;
			}
		}

		public void AddData(ref ManipulacionDeBoneData data)
		{
			AddParteEstimulada(data.manipulando);
		}

		public override void CopiarA(object resultado, bool convinarPartesEstimuladas)
		{
			base.CopiarA(resultado, convinarPartesEstimuladas);
			if (resultado is EstimuloPorManipulacionDeBone estimuloPorManipulacionDeBone)
			{
				estimuloPorManipulacionDeBone.m_DataManipulacion.velocidadRelativaEmulada = m_DataManipulacion.velocidadRelativaEmulada;
			}
		}

		public override void Clear()
		{
			base.Clear();
			m_DataManipulacion.velocidadRelativaEmulada = 0f;
		}

		protected override bool ConvinableCon(InteracionEstimulanteBasica other)
		{
			if (!(other is EstimuloPorManipulacionDeBone))
			{
				return false;
			}
			return true;
		}
	}
}
