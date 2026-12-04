using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.Sexual;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores
{
	public class RecopiladorDeSexScores : CustomMonobehaviour
	{
		private Dictionary<(IHole, ParteQuePuedeEstimular), AutoSexPosibilidadScore[]> m_posibilidadesScores;

		private Dictionary<(IHole, ParteQuePuedeEstimular), AutoSexScore[]> m_sexScores;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			IBocaHole boca = this.GetComponentEnRoot<IBocaHole>();
			IVagHole vag = this.GetComponentEnRoot<IVagHole>();
			IAnusHole anus = this.GetComponentEnRoot<IAnusHole>();
			if (boca == null)
			{
				throw new ArgumentNullException("boca", "boca null reference.");
			}
			if (vag == null)
			{
				throw new ArgumentNullException("vag", "vag null reference.");
			}
			if (anus == null)
			{
				throw new ArgumentNullException("anus", "anus null reference.");
			}
			AutoSexPosibilidadScore[] componentsInChildren = GetComponentsInChildren<AutoSexPosibilidadScore>();
			AutoSexScore[] componentsInChildren2 = GetComponentsInChildren<AutoSexScore>();
			m_posibilidadesScores = new Dictionary<(IHole, ParteQuePuedeEstimular), AutoSexPosibilidadScore[]>
			{
				{
					(boca, ParteQuePuedeEstimular.dedo),
					componentsInChildren.Where((AutoSexPosibilidadScore p) => p.paraHole == boca && p.paraParte == ParteQuePuedeEstimular.dedo).ToArray()
				},
				{
					(vag, ParteQuePuedeEstimular.dedo),
					componentsInChildren.Where((AutoSexPosibilidadScore p) => p.paraHole == vag && p.paraParte == ParteQuePuedeEstimular.dedo).ToArray()
				},
				{
					(anus, ParteQuePuedeEstimular.dedo),
					componentsInChildren.Where((AutoSexPosibilidadScore p) => p.paraHole == anus && p.paraParte == ParteQuePuedeEstimular.dedo).ToArray()
				},
				{
					(boca, ParteQuePuedeEstimular.pene),
					componentsInChildren.Where((AutoSexPosibilidadScore p) => p.paraHole == boca && p.paraParte == ParteQuePuedeEstimular.pene).ToArray()
				},
				{
					(vag, ParteQuePuedeEstimular.pene),
					componentsInChildren.Where((AutoSexPosibilidadScore p) => p.paraHole == vag && p.paraParte == ParteQuePuedeEstimular.pene).ToArray()
				},
				{
					(anus, ParteQuePuedeEstimular.pene),
					componentsInChildren.Where((AutoSexPosibilidadScore p) => p.paraHole == anus && p.paraParte == ParteQuePuedeEstimular.pene).ToArray()
				}
			};
			m_sexScores = new Dictionary<(IHole, ParteQuePuedeEstimular), AutoSexScore[]>
			{
				{
					(boca, ParteQuePuedeEstimular.dedo),
					componentsInChildren2.Where((AutoSexScore p) => p.paraHole == boca && p.paraParte == ParteQuePuedeEstimular.dedo).ToArray()
				},
				{
					(vag, ParteQuePuedeEstimular.dedo),
					componentsInChildren2.Where((AutoSexScore p) => p.paraHole == vag && p.paraParte == ParteQuePuedeEstimular.dedo).ToArray()
				},
				{
					(anus, ParteQuePuedeEstimular.dedo),
					componentsInChildren2.Where((AutoSexScore p) => p.paraHole == anus && p.paraParte == ParteQuePuedeEstimular.dedo).ToArray()
				},
				{
					(boca, ParteQuePuedeEstimular.pene),
					componentsInChildren2.Where((AutoSexScore p) => p.paraHole == boca && p.paraParte == ParteQuePuedeEstimular.pene).ToArray()
				},
				{
					(vag, ParteQuePuedeEstimular.pene),
					componentsInChildren2.Where((AutoSexScore p) => p.paraHole == vag && p.paraParte == ParteQuePuedeEstimular.pene).ToArray()
				},
				{
					(anus, ParteQuePuedeEstimular.pene),
					componentsInChildren2.Where((AutoSexScore p) => p.paraHole == anus && p.paraParte == ParteQuePuedeEstimular.pene).ToArray()
				}
			};
		}

		public float GetLastMaxPosibilidadScoreParaDedo(IHole hole)
		{
			float num = -1f;
			if (!m_posibilidadesScores.TryGetValue((hole, ParteQuePuedeEstimular.dedo), out var value))
			{
				return num;
			}
			foreach (AutoSexPosibilidadScore autoSexPosibilidadScore in value)
			{
				num = Mathf.Max(num, Mathf.Max(autoSexPosibilidadScore.resultados.scoreV2, autoSexPosibilidadScore.resultados.scoreByDesires));
			}
			return num;
		}

		public float GetLastMaxPosibilidadScoreParaPene(IHole hole)
		{
			float num = -1f;
			if (!m_posibilidadesScores.TryGetValue((hole, ParteQuePuedeEstimular.pene), out var value))
			{
				return num;
			}
			foreach (AutoSexPosibilidadScore autoSexPosibilidadScore in value)
			{
				num = Mathf.Max(num, Mathf.Max(autoSexPosibilidadScore.resultados.scoreV2, autoSexPosibilidadScore.resultados.scoreByDesires));
			}
			return num;
		}

		public float GetLastMaxScoreParaDedo(IHole hole)
		{
			float num = -1f;
			if (!m_sexScores.TryGetValue((hole, ParteQuePuedeEstimular.dedo), out var value))
			{
				return num;
			}
			foreach (AutoSexScore autoSexScore in value)
			{
				num = Mathf.Max(num, Mathf.Max(autoSexScore.resultados.scoreV2, autoSexScore.resultados.scoreByDesires));
			}
			return num;
		}

		public float GetLastMaxScoreParaPene(IHole hole)
		{
			float num = -1f;
			if (!m_sexScores.TryGetValue((hole, ParteQuePuedeEstimular.pene), out var value))
			{
				return num;
			}
			foreach (AutoSexScore autoSexScore in value)
			{
				num = Mathf.Max(num, Mathf.Max(autoSexScore.resultados.scoreV2, autoSexScore.resultados.scoreByDesires));
			}
			return num;
		}
	}
}
