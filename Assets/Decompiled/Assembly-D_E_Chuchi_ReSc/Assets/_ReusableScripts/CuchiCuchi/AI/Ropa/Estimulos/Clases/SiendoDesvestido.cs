using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos.Clases
{
	public abstract class SiendoDesvestido<T_Estimulado> : EstimuledBy<EstimuloPorDesvestir, Character, T_Estimulado> where T_Estimulado : MonoBehaviour, IRopaLoaderFrameData
	{
		private Dictionary<Character, List<SiendoDesvestidoFrameData>> m_dataDeChar = new Dictionary<Character, List<SiendoDesvestidoFrameData>>();

		private SimplePoolDeCollection<List<SiendoDesvestidoFrameData>, SiendoDesvestidoFrameData> m_poolDeListas = new SimplePoolDeCollection<List<SiendoDesvestidoFrameData>, SiendoDesvestidoFrameData>();

		protected override bool clearBeforeUpdating => true;

		protected override float maxTimeWaitingAsyncUpdate => 0f;

		protected override bool soloUnCalculoPorFrame => true;

		protected override bool syncUpdate => true;

		public SiendoDesvestido(T_Estimulado estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado)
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
				return base.estimulado.enRemoverFrame.Count > 0;
			}
			return false;
		}

		protected override void LoadEstimulantes(List<Character> resultado)
		{
			for (int i = 0; i < base.estimulado.enRemoverFrame.Count; i++)
			{
				SiendoDesvestidoFrameData item = base.estimulado.enRemoverFrame[i];
				if (!(item.por == null))
				{
					resultado.Add(item.por);
					if (m_dataDeChar.ContainsKey(item.por))
					{
						m_dataDeChar[item.por].Add(item);
						continue;
					}
					List<SiendoDesvestidoFrameData> item2 = m_poolDeListas.GetItem();
					item2.Add(item);
					m_dataDeChar.Add(item.por, item2);
				}
			}
		}

		protected abstract TipoDeEstimulo ObtenerEstimulo(Character estimulante);

		protected abstract Transform ObtenerTransformEstimulante(Character estimulante);

		protected override void PoblarEstimuloDeEstimulante(Character estimulante, EstimuloPorDesvestir emptyEstimulo)
		{
			List<SiendoDesvestidoFrameData> lista = m_dataDeChar[estimulante];
			emptyEstimulo.tipoDeEstimulo = ObtenerEstimulo(estimulante);
			emptyEstimulo.DefinirReferencias(base.estimulado, base.prioridadesDeObjetoEstimulado, estimulante, ObtenerTransformEstimulante(estimulante), null);
			emptyEstimulo.side = Side.none;
			emptyEstimulo.tipo = DireccionDeEstimulo.recibida;
			Acumular(lista, estimulante, emptyEstimulo);
		}

		private void Acumular(List<SiendoDesvestidoFrameData> lista, Character estimulante, EstimuloPorDesvestir result)
		{
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			Vector3 position = result.transformEstimulante.position;
			IRopaManager manager = base.estimulado.manager;
			for (int num = lista.Count - 1; num >= 0; num--)
			{
				SiendoDesvestidoFrameData siendoDesvestidoFrameData = lista[num];
				Vector3 vector = base.estimulado.character.rootBoneTransform.TransformPoint(siendoDesvestidoFrameData.puntoLocalDePiezaDesdeRoot);
				Vector3 vector2 = -(vector - position).normalized;
				zero += vector;
				zero2 += vector2;
				if (siendoDesvestidoFrameData.partesExpuestas == RopaCubre.None)
				{
					result.AddPieza(piezaCubirendo: (siendoDesvestidoFrameData.partesExpuestasEnAccion != RopaCubre.None) ? manager.CurrentPiezaCubreFlags(siendoDesvestidoFrameData.piezaID, siendoDesvestidoFrameData.partesExpuestasEnAccion, ignorarOcultas: true) : manager.CurrentPiezaCubreFlags(siendoDesvestidoFrameData.piezaID, ignorarOcultas: true), ID: siendoDesvestidoFrameData.piezaID, sexo: Sexo.femenino);
				}
				else
				{
					result.AddPieza(siendoDesvestidoFrameData.piezaID, siendoDesvestidoFrameData.partesExpuestas, Sexo.femenino);
				}
				result.parcial |= siendoDesvestidoFrameData.parcial;
				result.esUnaVez |= siendoDesvestidoFrameData.soloUnaVez;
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
			foreach (KeyValuePair<Character, List<SiendoDesvestidoFrameData>> item in m_dataDeChar)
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
