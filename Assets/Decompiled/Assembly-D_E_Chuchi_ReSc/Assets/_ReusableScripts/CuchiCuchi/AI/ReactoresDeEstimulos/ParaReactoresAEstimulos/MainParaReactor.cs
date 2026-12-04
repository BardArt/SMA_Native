using System;
using System.Collections.Generic;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.ParaReactoresAEstimulos
{
	public sealed class MainParaReactor : AplicableCustomMonobehaviour, IParaReactor
	{
		[Serializable]
		private struct DeubgFlagged
		{
			public string tag;

			public CoolDown cooldown;
		}

		private Dictionary<string, ParaReactorPadre> m_paraReactorDeTag = new Dictionary<string, ParaReactorPadre>();

		private List<(string, ParaReactorPadre)> m_paraReactoresContags = new List<(string, ParaReactorPadre)>();

		private Dictionary<string, CoolDown> m_flagged = new Dictionary<string, CoolDown>();

		[SerializeField]
		[NonReorderable]
		private List<DeubgFlagged> m_flaggedDebug = new List<DeubgFlagged>();

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			ParaReactorPadre[] componentsInChildren = GetComponentsInChildren<ParaReactorPadre>();
			foreach (ParaReactorPadre paraReactorPadre in componentsInChildren)
			{
				m_paraReactorDeTag.Add(paraReactorPadre.paraReactor, paraReactorPadre);
				m_paraReactoresContags.Add((paraReactorPadre.paraReactor, paraReactorPadre));
			}
		}

		public void FlagReaccionado(IReadOnlyList<string> Tags, float duracion)
		{
			for (int i = 0; i < Tags.Count; i++)
			{
				FlagReaccionado(Tags[i], duracion);
			}
		}

		public void FlagReaccionado(string Tag, float duracion)
		{
			if (!(Tag == "None"))
			{
				if (!m_flagged.TryGetValue(Tag, out var value))
				{
					value = new CoolDown();
					m_flagged.Add(Tag, value);
				}
				if (value.left < duracion)
				{
					value.ApplyNext(duracion);
				}
			}
		}

		void IParaReactor.BeforeReacciones()
		{
		}

		public void Reaccionar(IReadOnlyList<ICalculoDeEstimulo> resultadosEnFrame)
		{
			for (int i = 0; i < m_paraReactoresContags.Count; i++)
			{
				(string, ParaReactorPadre) tuple = m_paraReactoresContags[i];
				var (text, _) = tuple;
				if (!(text != "None") || !m_flagged.TryGetValue(text, out var value) || !value.isOn)
				{
					tuple.Item2.Reaccionar(resultadosEnFrame);
				}
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Mostrar Flagged"
			};
		}

		protected override void OnAplicar2()
		{
			m_flaggedDebug.Clear();
			foreach (KeyValuePair<string, CoolDown> item in m_flagged)
			{
				m_flaggedDebug.Add(new DeubgFlagged
				{
					tag = item.Key,
					cooldown = item.Value
				});
			}
		}
	}
}
