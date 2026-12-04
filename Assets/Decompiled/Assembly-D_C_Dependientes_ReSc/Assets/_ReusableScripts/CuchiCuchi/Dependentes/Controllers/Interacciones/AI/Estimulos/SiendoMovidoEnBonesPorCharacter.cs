using System.Collections.Generic;
using Assets.Base.Bones.Gizmos.BeachGirl.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Estimulos
{
	public abstract class SiendoMovidoEnBonesPorCharacter<T_Estimulado> : EstimuledBy<EstimuloPorManipulacionDeBone, Character, T_Estimulado> where T_Estimulado : MonoBehaviour, IMovidoEnBonesEnFrameDataCollector
	{
		private Dictionary<Character, List<ManipulacionDeBoneData>> m_dataDeChar = new Dictionary<Character, List<ManipulacionDeBoneData>>();

		private SimplePoolDeCollection<List<ManipulacionDeBoneData>, ManipulacionDeBoneData> m_poolDeListas = new SimplePoolDeCollection<List<ManipulacionDeBoneData>, ManipulacionDeBoneData>();

		protected override bool clearBeforeUpdating => true;

		protected override float maxTimeWaitingAsyncUpdate => 0f;

		protected override bool soloUnCalculoPorFrame => true;

		protected override bool syncUpdate => true;

		protected abstract IReadOnlyList<ManipulacionDeBoneData> enFrameData { get; }

		protected SiendoMovidoEnBonesPorCharacter(T_Estimulado estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado)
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

		protected override void LoadEstimulantes(List<Character> resultado)
		{
			IReadOnlyList<ManipulacionDeBoneData> readOnlyList = enFrameData;
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				ManipulacionDeBoneData item = readOnlyList[i];
				if (!(item.por == null))
				{
					resultado.Add(item.por);
					if (m_dataDeChar.ContainsKey(item.por))
					{
						m_dataDeChar[item.por].Add(item);
						continue;
					}
					List<ManipulacionDeBoneData> item2 = m_poolDeListas.GetItem();
					item2.Add(item);
					m_dataDeChar.Add(item.por, item2);
				}
			}
		}

		protected abstract TipoDeEstimulo ObtenerEstimulo(Character estimulante);

		protected abstract Transform ObtenerTransformEstimulante(Character estimulante);

		protected abstract float CalculeVelocidadRelativaEmulada();

		protected override void PoblarEstimuloDeEstimulante(Character estimulante, EstimuloPorManipulacionDeBone emptyEstimulo)
		{
			emptyEstimulo.tipoDeEstimulo = ObtenerEstimulo(estimulante);
			emptyEstimulo.DefinirReferencias(base.estimulado, base.prioridadesDeObjetoEstimulado, estimulante, ObtenerTransformEstimulante(estimulante), null);
			emptyEstimulo.velocidadRelativaEmulada = CalculeVelocidadRelativaEmulada();
			GizmoDeBoneRMInfo boneInfo = base.estimulado.boneInfo;
			emptyEstimulo.side = boneInfo.side;
			emptyEstimulo.tipo = DireccionDeEstimulo.recibida;
			Acumular(m_dataDeChar[estimulante], estimulante, emptyEstimulo);
		}

		private void Acumular(List<ManipulacionDeBoneData> lista, Character estimulante, EstimuloPorManipulacionDeBone result)
		{
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			Vector3 position = result.transformEstimulante.position;
			for (int num = lista.Count - 1; num >= 0; num--)
			{
				ManipulacionDeBoneData data = lista[num];
				if (data.transformEstimulado == null)
				{
					lista.RemoveAt(num);
				}
				else
				{
					Vector3 position2 = data.transformEstimulado.position;
					Vector3 vector = -(position2 - position).normalized;
					zero += position2;
					zero2 += vector;
					result.AddData(ref data);
				}
			}
			zero /= (float)lista.Count;
			zero2 = zero2.normalized;
			HumanBodyBones humanBoneId = result.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor).ParceToHumanBodyBones(Side.R);
			Transform boneTransform = base.estimulado.character.bodyAnimator.GetBoneTransform(humanBoneId);
			result.DefinirTransformsYVectores(boneTransform, zero2, zero);
		}

		protected override void OnUpdated()
		{
			base.OnUpdated();
		}

		protected override void FinallyUpdated()
		{
			foreach (KeyValuePair<Character, List<ManipulacionDeBoneData>> item in m_dataDeChar)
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
