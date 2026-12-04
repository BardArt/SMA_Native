using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.Estimulos;
using Assets.TValle.BeachGirl.Estimulos.Informers;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos.Informers
{
	public class MaleSelfTouchInformer : CustomMonobehaviour
	{
		private IPuppetParte[] m_listaPorPrioridadPartes = new IPuppetParte[0];

		private IPuppetConPartes m_puppet;

		private Comparison<(EstimuloTactil, ParteQuePuedeEstimular)> m_comparador;

		public bool debug;

		public bool debugDraw;

		private static List<(EstimuloTactil, ParteQuePuedeEstimular)> m_TEMP_estimulosResult = new List<(EstimuloTactil, ParteQuePuedeEstimular)>();

		private List<EstimuloTactil> m_TempEstimuloTactilTuched = new List<EstimuloTactil>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_puppet = this.GetComponentEnRoot<IPuppetConPartes>();
			if (m_puppet == null)
			{
				throw new ArgumentNullException("m_puppet", "m_puppet null reference.");
			}
			m_puppet.stared += Puppet_stared;
			m_comparador = ((EstimuloTactil, ParteQuePuedeEstimular) a, (EstimuloTactil, ParteQuePuedeEstimular) b) => b.Item1.prioridadGeneral.CompareTo(a.Item1.prioridadGeneral);
		}

		private void Puppet_stared(object obj)
		{
			PartesDePuppet<IPuppetParte> partesDePuppet = m_puppet.partesDePuppet;
			HashSetList<IPuppetParte> hashSetList = new HashSetList<IPuppetParte>();
			hashSetList.Add(partesDePuppet.manoR);
			hashSetList.Add(partesDePuppet.manoL);
			hashSetList.Add(partesDePuppet.cadera);
			hashSetList.Add(partesDePuppet.spine1);
			hashSetList.Add(partesDePuppet.spine2);
			hashSetList.Add(partesDePuppet.head);
			hashSetList.Add(partesDePuppet.neck);
			foreach (IPuppetParte item in partesDePuppet.list)
			{
				hashSetList.Add(item);
			}
			m_listaPorPrioridadPartes = hashSetList.ToArray();
		}

		public void EstimulosProducidosPor(Character productor, IInformerDeEstimulosUser user, DictionaryDeEstimulosTactiles result)
		{
			for (int i = 0; i < m_listaPorPrioridadPartes.Length; i++)
			{
				IPuppetParte parte = m_listaPorPrioridadPartes[i];
				ProcesarParte(parte, productor, user, result);
			}
			if (debug)
			{
				MonoBehaviour.print("****Estimulos Tactiles : " + result.Count);
				foreach (KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))> item in result)
				{
					MonoBehaviour.print("parte : " + item.Value.Item1.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed));
				}
			}
			if (!debugDraw)
			{
				return;
			}
			foreach (KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))> item2 in result)
			{
				_ = item2;
			}
		}

		private void ProcesarParte(IPuppetParte parte, Character productor, IInformerDeEstimulosUser user, DictionaryDeEstimulosTactiles result)
		{
			try
			{
				if (parte == null || !parte.isActiveAndEnabled)
				{
					return;
				}
				ProcesarParte(productor, parte as ITouchablePuppetParte, m_TEMP_estimulosResult);
				m_TEMP_estimulosResult.Sort(m_comparador);
				for (int i = 0; i < m_TEMP_estimulosResult.Count; i++)
				{
					(EstimuloTactil, ParteQuePuedeEstimular) tuple = m_TEMP_estimulosResult[i];
					ParteQuePuedeEstimular item = tuple.Item2;
					var (estimuloTactil, _) = tuple;
					if (item == ParteQuePuedeEstimular.None || result.ContainsKey(estimuloTactil.tipo, item))
					{
						break;
					}
					EstimuloTactil estimuloTactil2 = user.ProducirInstancia<EstimuloTactil>();
					if (estimuloTactil2 == null)
					{
						throw new ArgumentNullException("instance", "instance null reference.");
					}
					estimuloTactil.CopiarA(estimuloTactil2, convinarPartesEstimuladas: false);
					result.Add(estimuloTactil2.tipo, item, (original: estimuloTactil2, (invertido: null, estimulanteInvertido: 0)));
				}
			}
			finally
			{
				m_TEMP_estimulosResult.Clear();
			}
		}

		private void ProcesarParte(Character productor, ITouchablePuppetParte parte, List<(EstimuloTactil, ParteQuePuedeEstimular)> estimulosResult)
		{
			if (parte == null)
			{
				return;
			}
			try
			{
				if (parte.IsTouchedBy(productor, m_TempEstimuloTactilTuched))
				{
					for (int i = 0; i < m_TempEstimuloTactilTuched.Count; i++)
					{
						EstimuloTactil estimuloTactil = m_TempEstimuloTactilTuched[i];
						ParteQuePuedeEstimular item = productor.ParteDeObjeto(estimuloTactil.transformEstimulante);
						estimulosResult.Add((estimuloTactil, item));
					}
				}
			}
			finally
			{
				m_TempEstimuloTactilTuched.Clear();
			}
		}
	}
}
