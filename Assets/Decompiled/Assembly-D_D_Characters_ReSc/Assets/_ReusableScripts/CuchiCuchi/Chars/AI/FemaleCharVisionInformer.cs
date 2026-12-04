using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Characters.AI.Informers.Overriders.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.AI
{
	public class FemaleCharVisionInformer : CustomUpdatedMonobehaviourBase, ICharVisionInformer
	{
		public bool serMirada_PechoEquivaleASenos = true;

		private FemaleCharVision m_FemaleCharVision;

		[SerializeField]
		private List<InformerOverriderDePartePrincipalEstimuladaBase> m_RecibidoPartePrincipalOverriders = new List<InformerOverriderDePartePrincipalEstimuladaBase>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_FemaleCharVision = this.GetComponentEnCharacter<FemaleCharVision>();
			if (m_FemaleCharVision == null)
			{
				throw new ArgumentNullException("m_FemaleCharVision", "m_FemaleCharVision null reference.");
			}
		}

		public void AddOverrider(InformerOverriderDePartePrincipalEstimuladaBase over)
		{
			if (over == null)
			{
				throw new ArgumentNullException("over", "over null reference.");
			}
			if (m_RecibidoPartePrincipalOverriders.Contains(over))
			{
				throw new InvalidOperationException("Item ya existia en m_partePrincipalOverriders");
			}
			m_RecibidoPartePrincipalOverriders.Add(over);
		}

		public void RemoverOverrider(InformerOverriderDePartePrincipalEstimuladaBase over)
		{
			if (over == null)
			{
				throw new ArgumentNullException("over", "over null reference.");
			}
			m_RecibidoPartePrincipalOverriders.Remove(over);
		}

		public void EstimulosDadoA(ICharacter productor, Func<EstimuloVisual> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual> result)
		{
			Estimulos(esRecibidosPor: false, productor, instanciasGetter, result, null, m_FemaleCharVision.recopiladoresDeDados);
		}

		public void EstimulosRecibidosPor(ICharacter productor, Func<EstimuloVisual> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual> result, IList<EstimuloVisual> resultList)
		{
			Estimulos(esRecibidosPor: true, productor, instanciasGetter, result, resultList, m_FemaleCharVision.recopiladoresDeRecibidos);
		}

		private void Estimulos(bool esRecibidosPor, ICharacter productor, Func<EstimuloVisual> instanciasGetter, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual> result, IList<EstimuloVisual> resultList, IList<EstimuledBy> recopiladores)
		{
			if (productor == null)
			{
				return;
			}
			if (result == null)
			{
				throw new ArgumentNullException("result", "result null reference.");
			}
			if (instanciasGetter == null)
			{
				throw new ArgumentNullException("instanciasGetter", "instanciasGetter null reference.");
			}
			if (!m_FemaleCharVision.isActiveAndEnabled)
			{
				return;
			}
			for (int i = 0; i < recopiladores.Count; i++)
			{
				EstimuledBy estimuledBy = recopiladores[i];
				EstimuloVisual estimulo;
				ParteQuePuedeEstimular estimulanteParte;
				if (estimuledBy is IViendoA)
				{
					if (!((IViendoA)estimuledBy).ContieneEstimuloVisual<EstimuloVisual>(productor, out estimulo, out estimulanteParte))
					{
						continue;
					}
				}
				else
				{
					if (!estimuledBy.ContieneEstimuloV3<EstimuloVisual>(productor, out estimulo))
					{
						continue;
					}
					estimulanteParte = ((estimulo.estimulante is Camera || estimulo.estimulante is ICamara) ? ParteQuePuedeEstimular.propSexToy : ParteQuePuedeEstimular.ojos);
				}
				ParteDelCuerpoHumano parteDelCuerpoHumano = estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed);
				bool flag = false;
				if (esRecibidosPor)
				{
					if (parteDelCuerpoHumano == ParteDelCuerpoHumano.pecho)
					{
						flag = true;
						parteDelCuerpoHumano = ParteDelCuerpoHumano.senos;
					}
					for (int j = 0; j < m_RecibidoPartePrincipalOverriders.Count; j++)
					{
						InformerOverriderDePartePrincipalEstimuladaBase informerOverriderDePartePrincipalEstimuladaBase = m_RecibidoPartePrincipalOverriders[j];
						if (!(informerOverriderDePartePrincipalEstimuladaBase == null))
						{
							ParteDelCuerpoHumano? parteDelCuerpoHumano2 = informerOverriderDePartePrincipalEstimuladaBase.IsOverriden(parteDelCuerpoHumano, estimulo);
							if (parteDelCuerpoHumano2.HasValue)
							{
								flag = true;
								parteDelCuerpoHumano = parteDelCuerpoHumano2.Value;
							}
						}
					}
				}
				if (result.TryGetValue(estimulanteParte, out var value))
				{
					value.AddPartesEstimuladas(estimulo.partesDelCuerpoHumanoEstimuladas);
					continue;
				}
				EstimuloVisual estimuloVisual = instanciasGetter();
				estimulo.CopiarA(estimuloVisual, convinarPartesEstimuladas: false);
				if (flag)
				{
					estimuloVisual.OverridePartePrincipalEstimulada(parteDelCuerpoHumano);
				}
				result.Add(estimulanteParte, estimuloVisual);
				resultList?.Add(estimuloVisual);
			}
		}
	}
}
