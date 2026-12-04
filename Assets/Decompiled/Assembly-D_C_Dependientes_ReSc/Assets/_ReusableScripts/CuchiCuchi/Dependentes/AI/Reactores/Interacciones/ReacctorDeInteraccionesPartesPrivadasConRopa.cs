using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Interacciones
{
	public abstract class ReacctorDeInteraccionesPartesPrivadasConRopa<TCalculo> : ReacctorDeInteraccionesPartesPrivadasConPersonalidad<TCalculo> where TCalculo : class, ICalculoDeInteracionEstimulante
	{
		[Header("Con Ropa Config")]
		[ReadOnlyUI]
		[SerializeField]
		protected bool m_currentParteEstimuladaEstaCubierta;

		[ReadOnlyUI]
		[SerializeField]
		protected int m_currentCantidadDePiezasCubriendo;

		[ReadOnlyUI]
		[SerializeField]
		protected float m_currentModDeRequerimientoPorVestidura;

		[ReadOnlyUI]
		[SerializeField]
		protected float m_currentModDePudorPorVestidura;

		[ReadOnlyUI]
		[SerializeField]
		protected float m_currentModDePudorPorVestiduraInvertido;

		private IRopaManager m_ropa;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ropa = this.GetComponentEnRoot<IRopaManager>();
		}

		private bool CubirendoConRopaParteEstimulada(ICalculoDeInteracionEstimulante calculo, out int cantidadCubriendo)
		{
			cantidadCubriendo = -1;
			ParteDelCuerpoHumano parte = ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false);
			if (!parte.TryParce(out var cubre))
			{
				throw new NotSupportedException("no se pudo convertir parte estimulada a parte siendo cubierta: " + parte);
			}
			bool num = m_ropa.Cubriendo(cubre);
			if (num)
			{
				cantidadCubriendo = m_ropa.CantidadPiezasCubriendo(cubre, ignorarOcultas: true);
			}
			return num;
		}

		protected abstract float ModDeRequerimientoPorVestidura(int cantidadDePiezasCubriendo);

		protected abstract float ModDePudorPorVestidura(int cantidadDePiezasCubriendo);

		protected override void OnCalculoEnEnPartePrivada(TCalculo calculo)
		{
			m_currentParteEstimuladaEstaCubierta = CubirendoConRopaParteEstimulada(calculo, out m_currentCantidadDePiezasCubriendo);
			if (m_currentParteEstimuladaEstaCubierta && m_currentCantidadDePiezasCubriendo <= 0)
			{
				throw new InvalidOperationException();
			}
			if (m_currentParteEstimuladaEstaCubierta)
			{
				m_currentModDeRequerimientoPorVestidura = ModDeRequerimientoPorVestidura(m_currentCantidadDePiezasCubriendo);
				m_currentModDePudorPorVestidura = ModDePudorPorVestidura(m_currentCantidadDePiezasCubriendo);
				m_currentModDePudorPorVestiduraInvertido = 1f / m_currentModDePudorPorVestidura;
			}
			else
			{
				m_currentModDeRequerimientoPorVestidura = 1f;
				m_currentModDePudorPorVestidura = 1f;
				m_currentModDePudorPorVestiduraInvertido = 1f;
			}
		}
	}
}
