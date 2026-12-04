using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Particulas.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Particulas.Estimulos
{
	public abstract class TocadoPorSemenDeCharacter<T_Estimulante, T_Estimulado> : EstimuledBy<EstimuloTactilDeSemen, T_Estimulante, T_Estimulado> where T_Estimulante : class, ICharacter where T_Estimulado : MonoBehaviour
	{
		private TipoDeSemen m_para;

		private SkinSensibleASemen m_skin;

		private Dictionary<T_Estimulante, List<SemenHit>> m_hitsDeCharacter = new Dictionary<T_Estimulante, List<SemenHit>>();

		private SimplePoolDeCollection<List<SemenHit>, SemenHit> m_poolDeListas = new SimplePoolDeCollection<List<SemenHit>, SemenHit>();

		private Dictionary<T_Estimulante, IPeneSimple> m_peneDeCharacter = new Dictionary<T_Estimulante, IPeneSimple>();

		public TipoDeSemen para => m_para;

		protected override bool clearBeforeUpdating => true;

		protected override float maxTimeWaitingAsyncUpdate => 0f;

		protected override bool soloUnCalculoPorFrame => true;

		protected override bool syncUpdate => true;

		protected TocadoPorSemenDeCharacter(TipoDeSemen paraTipo, T_Estimulado estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, SkinSensibleASemen skin)
			: base(estimulado, PrioridadesDeObjetoEstimulado)
		{
			if (skin == null)
			{
				throw new ArgumentNullException("skin", "skin null reference.");
			}
			m_skin = skin;
			m_para = paraTipo;
		}

		protected override bool AsyncUpdating()
		{
			return false;
		}

		protected abstract bool TryGetParteDelCuerpoHumanoDeObjectoPenetrado(IPenetrable penetrado, out ParteDelCuerpoHumano parte);

		protected override bool OnUpdating()
		{
			if (base.OnUpdating())
			{
				return m_skin.hits.Count > 0;
			}
			return false;
		}

		protected override void LoadEstimulantes(List<T_Estimulante> resultado)
		{
			for (int i = 0; i < m_skin.hits.Count; i++)
			{
				SemenHit semenHit = m_skin.hits[i];
				if (semenHit.tipo == m_para && semenHit.pene.inmediateOwner is T_Estimulante val)
				{
					if (!m_hitsDeCharacter.ContainsKey(val))
					{
						List<SemenHit> item = m_poolDeListas.GetItem();
						m_hitsDeCharacter.Add(val, item);
						item.Add(semenHit);
					}
					else
					{
						m_hitsDeCharacter[val].Add(semenHit);
					}
					if (!m_peneDeCharacter.ContainsKey(val))
					{
						m_peneDeCharacter.Add(val, semenHit.pene);
					}
					resultado.Add(val);
				}
			}
		}

		protected override bool EstimulanteCargadoEsValido(T_Estimulante estimulante, int index)
		{
			return true;
		}

		protected override void OnEstimulanteIgnorado(T_Estimulante estimulante)
		{
		}

		protected override void OnEstimulanteDuplicado(T_Estimulante estimulante, int index)
		{
		}

		protected override void PoblarEstimuloDeEstimulante(T_Estimulante estimulante, EstimuloTactilDeSemen emptyEstimulo)
		{
			IPeneSimple peneSimple = m_peneDeCharacter[estimulante];
			ParteDelCuerpoHumano? penetrando = null;
			if (peneSimple.isPenetrating)
			{
				IPenetrable penetrable = peneSimple.TryGetPenetratingObject();
				if (penetrable != null)
				{
					ParteDelCuerpoHumano parte;
					if (penetrable is IVagHole)
					{
						penetrando = ParteDelCuerpoHumano.vag;
					}
					else if (penetrable is IAnusHole)
					{
						penetrando = ParteDelCuerpoHumano.ano;
					}
					else if (penetrable is IBocaHole)
					{
						penetrando = ParteDelCuerpoHumano.bocaInterno;
					}
					else if (TryGetParteDelCuerpoHumanoDeObjectoPenetrado(penetrable, out parte))
					{
						penetrando = parte;
					}
					else
					{
						Debug.LogError("No se puedo determinar el tipo de hole: " + penetrable.GetType(), penetrable as UnityEngine.Object);
					}
				}
			}
			emptyEstimulo.tipoDeEstimulo = TipoDeEstimulo.tactil;
			emptyEstimulo.DefinirReferencias(base.estimulado, base.prioridadesDeObjetoEstimulado, estimulante as Component, peneSimple.root, null);
			emptyEstimulo.side = m_skin.hitSkinBasica.side;
			emptyEstimulo.esUnaVez = true;
			emptyEstimulo.tipo = DireccionDeEstimulo.recibida;
			emptyEstimulo.pene = peneSimple;
			emptyEstimulo.penetrando = penetrando;
			emptyEstimulo.tipoDeSemen = m_para;
			Acumular(m_hitsDeCharacter[estimulante], emptyEstimulo);
		}

		private void Acumular(List<SemenHit> lista, EstimuloTactilDeSemen result)
		{
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			for (int i = 0; i < lista.Count; i++)
			{
				SemenHit semenHit = lista[i];
				result.velocidadRelativaEmuladaMaxima = Mathf.Max(semenHit.velocidad, result.velocidadRelativaEmuladaMaxima);
				result.velocidadRelativaEmuladaTotal += semenHit.velocidad;
				result.AddParteEstimulada(semenHit.parteImpactada);
				zero += semenHit.intersection;
				zero2 += semenHit.normal;
			}
			zero /= (float)lista.Count;
			zero2 = zero2.normalized;
			result.DefinirTransformsYVectores(m_skin.hitSkinBasica.boneTarget, zero2, zero);
		}

		protected override void OnUpdated()
		{
			base.OnUpdated();
		}

		protected override void FinallyUpdated()
		{
			foreach (KeyValuePair<T_Estimulante, List<SemenHit>> item in m_hitsDeCharacter)
			{
				m_poolDeListas.ReturnItem(item.Value);
			}
			m_hitsDeCharacter.Clear();
			m_peneDeCharacter.Clear();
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
