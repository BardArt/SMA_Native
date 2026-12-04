using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public class ConsentCorrupted : AplicableCustomMonobehaviour
	{
		[Serializable]
		public class DebugCorrupted
		{
			public TipoDeEstimulo tipoDeEstimulo;

			public DireccionDeEstimulo direccion;

			public ParteDelCuerpoHumano parteEstimulada;

			public ParteQuePuedeEstimular parteEstimulante;
		}

		public bool debugLog;

		public ConsensualTree.Data debugTarget;

		private DesHielo m_DesHielo;

		private bool m_usaDeshielo;

		[SerializeField]
		private SerializableHashSetListValues<ConsensualTree.Data> m_corrupted = new SerializableHashSetListValues<ConsensualTree.Data>();

		[Header("DEBUG")]
		[SerializeField]
		private DebugCorrupted m_debugCorruptedData = new DebugCorrupted();

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_DesHielo = this.GetComponentEnRoot<DesHielo>();
			m_usaDeshielo = m_DesHielo != null;
		}

		public IReadOnlyCollection<ConsensualTree.Data> CorruptEstimulo(TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag)
		{
			IReadOnlyCollection<ConsensualTree.Data> readOnlyCollection = ConsensualTree.OverridesInvertedSet(tipoDeEstimulo, direccion, parteEstimulada, parteEstimulante, tag);
			foreach (ConsensualTree.Data item in readOnlyCollection)
			{
				m_corrupted.Add(item);
				if (m_usaDeshielo)
				{
					m_DesHielo.SetTo(100f, item.tipoDeEstimulo, item.parteEstimulada, item.direccion, item.parteEstimulante);
				}
			}
			return readOnlyCollection;
		}

		public bool EsCorrupted(TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag)
		{
			ConsensualTree.Data item = new ConsensualTree.Data
			{
				tipoDeEstimulo = tipoDeEstimulo,
				direccion = direccion,
				parteEstimulada = parteEstimulada,
				parteEstimulante = parteEstimulante,
				tag = tag
			};
			return m_corrupted.Contains(item);
		}

		public bool EsCorrupted(InteracionEstimulanteBasica estimulo, ParteQuePuedeEstimular estimulante, string tag)
		{
			for (int i = 0; i < estimulo.partesDelCuerpoHumanoEstimuladas.Count; i++)
			{
				ParteDelCuerpoHumano parteEstimulada = estimulo.partesDelCuerpoHumanoEstimuladas[i];
				if (EsCorrupted(estimulo.tipoDeEstimulo, estimulo.tipo, parteEstimulada, estimulante, tag))
				{
					return true;
				}
			}
			return false;
		}

		public bool EsCorrupted(ICalculoDeEstimulo calculo)
		{
			if (!(calculo is ICalculoDeInteracionEstimulante calculoDeInteracionEstimulante))
			{
				return false;
			}
			if (!(calculo is ICalculoDeEstimuloDeParteEstimulante calculoDeEstimuloDeParteEstimulante))
			{
				return false;
			}
			return EsCorrupted(calculoDeInteracionEstimulante.estimuloBasico, calculoDeEstimuloDeParteEstimulante.estimulanteParte, calculo.tag);
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Test Corrupted"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			CorruptEstimulo(m_debugCorruptedData.tipoDeEstimulo, m_debugCorruptedData.direccion, m_debugCorruptedData.parteEstimulada, m_debugCorruptedData.parteEstimulante, null);
		}
	}
}
