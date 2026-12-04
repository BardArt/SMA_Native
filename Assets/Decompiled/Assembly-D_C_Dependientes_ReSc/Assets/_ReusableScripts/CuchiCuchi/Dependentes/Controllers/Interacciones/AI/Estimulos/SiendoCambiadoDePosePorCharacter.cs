using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Estimulos
{
	public abstract class SiendoCambiadoDePosePorCharacter<T_Estimulado> : EstimuledBy<EstimuloPorCambiarPose, Character, T_Estimulado> where T_Estimulado : MonoBehaviour, ICambioDePoseEnFrameDataCollector
	{
		private Dictionary<Character, List<CambioDePoseData>> m_dataDeChar = new Dictionary<Character, List<CambioDePoseData>>();

		private SimplePoolDeCollection<List<CambioDePoseData>, CambioDePoseData> m_poolDeListas = new SimplePoolDeCollection<List<CambioDePoseData>, CambioDePoseData>();

		protected override bool clearBeforeUpdating => true;

		protected override float maxTimeWaitingAsyncUpdate => 0f;

		protected override bool soloUnCalculoPorFrame => true;

		protected override bool syncUpdate => true;

		protected abstract EstimuloPorCambiarPose.Estado paraEstado { get; }

		protected IReadOnlyList<CambioDePoseData> enFrameData => paraEstado switch
		{
			EstimuloPorCambiarPose.Estado.None => throw new InvalidOperationException(), 
			EstimuloPorCambiarPose.Estado.ejecutada => base.estimulado.ejecutadasEnFrame, 
			EstimuloPorCambiarPose.Estado.detenida => base.estimulado.detenidasEnFrame, 
			_ => throw new ArgumentOutOfRangeException(paraEstado.ToString()), 
		};

		public SiendoCambiadoDePosePorCharacter(T_Estimulado estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado)
			: base(estimulado, PrioridadesDeObjetoEstimulado)
		{
		}

		protected override bool AsyncUpdating()
		{
			return false;
		}

		protected override bool EstimulanteCargadoEsValido(Character estimulante, int index)
		{
			return true;
		}

		protected override void OnEstimulanteIgnorado(Character estimulante)
		{
		}

		protected override void OnEstimulanteDuplicado(Character estimulante, int index)
		{
		}

		protected override object ParceEstimulante(object estimulante)
		{
			return estimulante;
		}

		protected override bool OnUpdating()
		{
			if (base.OnUpdating())
			{
				return enFrameData.Count > 0;
			}
			return false;
		}

		protected abstract bool DataEsValida(ref CambioDePoseData data);

		protected override void LoadEstimulantes(List<Character> resultado)
		{
			IReadOnlyList<CambioDePoseData> readOnlyList = enFrameData;
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				CambioDePoseData data = readOnlyList[i];
				if (!(data.por == null) && DataEsValida(ref data))
				{
					resultado.Add(data.por);
					if (m_dataDeChar.ContainsKey(data.por))
					{
						m_dataDeChar[data.por].Add(data);
						continue;
					}
					List<CambioDePoseData> item = m_poolDeListas.GetItem();
					item.Add(data);
					m_dataDeChar.Add(data.por, item);
				}
			}
		}

		protected abstract TipoDeEstimulo ObtenerEstimulo(Character estimulante);

		protected abstract Transform ObtenerTransformEstimulante(Character estimulante);

		protected override void PoblarEstimuloDeEstimulante(Character estimulante, EstimuloPorCambiarPose emptyEstimulo)
		{
			emptyEstimulo.tipoDeEstimulo = ObtenerEstimulo(estimulante);
			emptyEstimulo.DefinirReferencias(base.estimulado, base.prioridadesDeObjetoEstimulado, estimulante, ObtenerTransformEstimulante(estimulante), null);
			emptyEstimulo.side = Side.none;
			emptyEstimulo.tipo = DireccionDeEstimulo.recibida;
			emptyEstimulo.orden = paraEstado;
			Acumular(m_dataDeChar[estimulante], estimulante, emptyEstimulo);
		}

		private void Acumular(List<CambioDePoseData> lista, Character estimulante, EstimuloPorCambiarPose result)
		{
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			Vector3 position = result.transformEstimulante.position;
			bool flag = false;
			float num = 0f;
			for (int num2 = lista.Count - 1; num2 >= 0; num2--)
			{
				CambioDePoseData data = lista[num2];
				if (!data.ExponiendoPartesEsValido || data.transformEstimulado == null)
				{
					lista.RemoveAt(num2);
				}
				else
				{
					Vector3 position2 = data.transformEstimulado.position;
					Vector3 vector = -(position2 - position).normalized;
					zero += position2;
					zero2 += vector;
					result.AddPose(ref data);
					flag |= data.cambioConVelocidad;
					num += data.velocidadDeCambio;
					result.esUnaVez |= data.unaSolaVez;
				}
			}
			zero /= (float)lista.Count;
			zero2 = zero2.normalized;
			num /= (float)lista.Count;
			HumanBodyBones humanBoneId = result.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor).ParceToHumanBodyBones(Side.R);
			Transform boneTransform = base.estimulado.character.bodyAnimator.GetBoneTransform(humanBoneId);
			result.DefinirTransformsYVectores(boneTransform, zero2, zero);
			result.cambioManualmente = flag;
			result.velocidadRelativaEmulada = num;
		}

		protected override void OnUpdated()
		{
			base.OnUpdated();
		}

		protected override void FinallyUpdated()
		{
			foreach (KeyValuePair<Character, List<CambioDePoseData>> item in m_dataDeChar)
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
