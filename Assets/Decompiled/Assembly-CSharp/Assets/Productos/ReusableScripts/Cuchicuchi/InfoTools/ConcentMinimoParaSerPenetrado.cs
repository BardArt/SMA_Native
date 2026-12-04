using System.Collections;
using System.Collections.Generic;
using Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools
{
	public class ConcentMinimoParaSerPenetrado : ConcentMinimoPara
	{
		[SerializeField]
		private bool m_Log;

		protected override DireccionDeEstimulo direccion => DireccionDeEstimulo.recibida;

		protected override IEnumerable<ParteQuePuedeEstimular> estimulamtes => new ParteQuePuedeEstimular[3]
		{
			ParteQuePuedeEstimular.dedo,
			ParteQuePuedeEstimular.pene,
			ParteQuePuedeEstimular.propSexToy
		};

		protected override string estimuloTag => null;

		protected override TipoDeEstimulo tipo => TipoDeEstimulo.coital;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_Log)
			{
				StartCoroutine(LogRutine());
			}
		}

		private IEnumerator LogRutine()
		{
			WaitForSeconds w = new WaitForSeconds(5f);
			while (true)
			{
				yield return w;
				OnAplicar();
				foreach (Trio minimo in m_Minimos)
				{
					Debug.LogError(minimo.GetLogString());
				}
			}
		}

		protected override bool Ignorando(ParteDelCuerpoHumano estimulada)
		{
			if (estimulada == ParteDelCuerpoHumano.bocaInterno || (uint)(estimulada - 31) <= 1u)
			{
				return false;
			}
			return true;
		}
	}
}
