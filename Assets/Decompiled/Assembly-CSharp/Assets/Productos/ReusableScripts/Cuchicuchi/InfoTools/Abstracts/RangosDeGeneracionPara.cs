using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools.Abstracts
{
	public abstract class RangosDeGeneracionPara : AplicableCustomMonobehaviour
	{
		public enum UnidadDeRango
		{
			None,
			metroPorSegundo,
			centimetroPorSegundo,
			metro,
			centimetro
		}

		[Serializable]
		public struct Ranges
		{
			public UnidadDeRango display;

			public ParteQuePuedeEstimular estimulante;

			public ParteDelCuerpoHumano estimulando;

			public float rangoMinimo;

			public float rangoMaximo;

			public float generacionMinima;

			public float generacionMaxima;
		}

		public bool reordenarSegunMaxGenerada = true;

		[SerializeField]
		private List<Ranges> m_Rangos = new List<Ranges>();

		private Character m_character;

		protected abstract UnidadDeRango display { get; }

		protected abstract IEnumerable<ParteQuePuedeEstimular> estimulamtes { get; }

		public Character character => m_character;

		protected abstract bool Ignorando(ParteDelCuerpoHumano estimulada);

		protected abstract void Simular(ParteQuePuedeEstimular estimulante, ParteDelCuerpoHumano estimulada, out float rangoMinimo, out float rangoMaximo, out float generacionMinima, out float generacionMaxima);

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = this.GetComponentEnRoot<Character>();
		}

		public virtual void Clear()
		{
			m_Rangos.Clear();
		}

		public virtual void Actualizar()
		{
			m_Rangos.Clear();
			foreach (int item2 in typeof(ParteDelCuerpoHumano).GetEnumValoresInt())
			{
				if (Ignorando((ParteDelCuerpoHumano)item2))
				{
					continue;
				}
				foreach (ParteQuePuedeEstimular estimulamte in estimulamtes)
				{
					try
					{
						Simular(estimulamte, (ParteDelCuerpoHumano)item2, out var rangoMinimo, out var rangoMaximo, out var generacionMinima, out var generacionMaxima);
						Ranges item = new Ranges
						{
							display = display,
							estimulante = estimulamte,
							estimulando = (ParteDelCuerpoHumano)item2,
							rangoMinimo = rangoMinimo,
							rangoMaximo = rangoMaximo,
							generacionMinima = generacionMinima,
							generacionMaxima = generacionMaxima
						};
						m_Rangos.Add(item);
					}
					catch (Exception ex)
					{
						Debug.LogWarning("Error calculando Rangos De Generacion Para: " + base.name + ". " + ex.Message, this);
						Debug.LogException(ex, this);
					}
				}
			}
			if (reordenarSegunMaxGenerada)
			{
				m_Rangos.Sort((Ranges x, Ranges y) => y.generacionMaxima.CompareTo(x.generacionMaxima));
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Actualizar",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			Actualizar();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			if (m_Rangos.Count == 0)
			{
				return base.Boton2();
			}
			return new CustomMonobehaviourBotonConfig
			{
				text = "Limpiar",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Clear();
		}
	}
}
