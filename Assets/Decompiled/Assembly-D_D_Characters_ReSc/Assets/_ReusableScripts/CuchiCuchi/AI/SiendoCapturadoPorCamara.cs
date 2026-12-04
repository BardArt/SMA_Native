using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public sealed class SiendoCapturadoPorCamara : EstimuledBy<EstimuloVisual, AnimatorCharacter, FemaleCapturablePorCamara>
	{
		private Dictionary<Character, List<CapturaPorCamara>> m_dataDeChar = new Dictionary<Character, List<CapturaPorCamara>>();

		private SimplePoolDeCollection<List<CapturaPorCamara>, CapturaPorCamara> m_poolDeListas = new SimplePoolDeCollection<List<CapturaPorCamara>, CapturaPorCamara>();

		private static List<ParteDelCuerpoHumano> m_partesTEMP = new List<ParteDelCuerpoHumano>();

		private static Dictionary<int, int> m_indexDePartesTEMP = new Dictionary<int, int>();

		protected override bool syncUpdate => true;

		protected override float maxTimeWaitingAsyncUpdate => 0f;

		protected override bool soloUnCalculoPorFrame => true;

		protected override bool clearBeforeUpdating => true;

		public SiendoCapturadoPorCamara(FemaleCapturablePorCamara estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado)
			: base(estimulado, PrioridadesDeObjetoEstimulado)
		{
		}

		protected override bool AsyncUpdating()
		{
			return false;
		}

		protected override bool OnUpdating()
		{
			if (base.OnUpdating())
			{
				return base.estimulado.capturasEnFrame.Count > 0;
			}
			return false;
		}

		protected override void LoadEstimulantes(List<AnimatorCharacter> resultado)
		{
			IReadOnlyList<CapturaPorCamara> capturasEnFrame = base.estimulado.capturasEnFrame;
			for (int i = 0; i < capturasEnFrame.Count; i++)
			{
				CapturaPorCamara item = capturasEnFrame[i];
				AnimatorCharacter animatorCharacter = item.camara.inmediateOwner as AnimatorCharacter;
				if (!(animatorCharacter == null))
				{
					resultado.Add(animatorCharacter);
					if (m_dataDeChar.ContainsKey(animatorCharacter))
					{
						m_dataDeChar[animatorCharacter].Add(item);
						continue;
					}
					List<CapturaPorCamara> item2 = m_poolDeListas.GetItem();
					item2.Add(item);
					m_dataDeChar.Add(animatorCharacter, item2);
				}
			}
		}

		protected override bool EstimulanteCargadoEsValido(AnimatorCharacter estimulante, int index)
		{
			return true;
		}

		protected override void OnEstimulanteDuplicado(AnimatorCharacter estimulante, int index)
		{
		}

		protected override void OnEstimulanteIgnorado(AnimatorCharacter estimulante)
		{
		}

		protected override void PoblarEstimuloDeEstimulante(AnimatorCharacter estimulante, EstimuloVisual emptyEstimulo)
		{
			try
			{
				List<CapturaPorCamara> list = m_dataDeChar[estimulante];
				for (int i = 0; i < list.Count; i++)
				{
					CapturaPorCamara capturaPorCamara = list[i];
					m_partesTEMP.Add(capturaPorCamara.capturada);
					m_indexDePartesTEMP.Add((int)capturaPorCamara.capturada, i);
				}
				ParteDelCuerpoHumano key = ParteDelCuerpoHumanoPrioridadesOnlyFixed.instanceFemenina.ObtenerLaDeMayorPrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto.@fixed, m_partesTEMP);
				CapturaPorCamara capturaPorCamara2 = list[m_indexDePartesTEMP[(int)key]];
				EstimuloVisual.PoblarEstimuloDeObservador(emptyEstimulo, base.prioridadesDeObjetoEstimulado, enRango: true, estimulante, capturaPorCamara2.camara, base.estimulado, capturaPorCamara2.skin.boneTarget, capturaPorCamara2.camara.camara.transform.position, capturaPorCamara2.camara.camara.transform.forward, capturaPorCamara2.hit.normal, capturaPorCamara2.hit.point, capturaPorCamara2.capturada, capturaPorCamara2.side, DireccionDeEstimulo.recibida);
				emptyEstimulo.esUnaVez = true;
				emptyEstimulo.AddPartesEstimuladas(m_partesTEMP);
				emptyEstimulo.SetTipoDeEstimuloVisual(TipoDeEstimuloVisual.fotografiada);
			}
			finally
			{
				m_partesTEMP.Clear();
				m_indexDePartesTEMP.Clear();
			}
		}

		protected override object ParceEstimulante(object estimulante)
		{
			return estimulante;
		}

		protected override void FinallyUpdated()
		{
			foreach (KeyValuePair<Character, List<CapturaPorCamara>> item in m_dataDeChar)
			{
				m_poolDeListas.ReturnItem(item.Value);
			}
			m_dataDeChar.Clear();
		}

		protected override bool Clearing()
		{
			return true;
		}

		protected override void Cleared()
		{
		}
	}
}
