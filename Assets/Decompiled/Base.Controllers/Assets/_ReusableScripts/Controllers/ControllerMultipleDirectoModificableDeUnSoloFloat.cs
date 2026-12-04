using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Controllers
{
	public abstract class ControllerMultipleDirectoModificableDeUnSoloFloat : AplicableBehaviour, IControladorDirecto, IComponentStartable
	{
		[Serializable]
		public class OrdenesDeID
		{
			[SerializeField]
			private string m_id;

			public ModificableDeFloat modificable;

			public OrdenesDeID(string id)
			{
				if (string.IsNullOrWhiteSpace(id))
				{
					throw new InvalidOperationException();
				}
				m_id = id;
				modificable = new ModificableDeFloat(0f);
			}
		}

		[Serializable]
		public class Valor : ValorBase
		{
			[Range(0f, 1f)]
			public float weight = 1f;

			[ReadOnlyUI]
			[SerializeField]
			private float m_defaultValor;

			public float defaultValor => m_defaultValor;

			public Valor(string id, float defValor)
				: base(id)
			{
				m_defaultValor = defValor;
			}
		}

		[Serializable]
		public sealed class Resultado : ValorBase
		{
			public Resultado(string id)
				: base(id)
			{
			}
		}

		[Serializable]
		public abstract class ValorBase
		{
			[ReadOnlyUI]
			[SerializeField]
			private string m_id;

			[SerializeField]
			private float m_valor;

			[SerializeField]
			private float m_Override;

			public string id => m_id;

			public float valor
			{
				get
				{
					return m_valor + m_Override;
				}
				set
				{
					m_valor = value;
				}
			}

			protected ValorBase(string id)
			{
				if (string.IsNullOrWhiteSpace(id))
				{
					throw new InvalidOperationException();
				}
				m_id = id;
			}
		}

		public enum TipoDeValor
		{
			maximoAbsoluto,
			promedio,
			bajaPrioridad
		}

		public enum TipoDeOrden
		{
			obtenerMaximoAbsoluto,
			obtenerPromedio
		}

		[Range(0f, 1f)]
		public float weight = 1f;

		[Range(0f, 1f)]
		public float bajaProridadVelocidad = 0.333f;

		protected Dictionary<int, Valor> m_diccValoresPorDefecto;

		protected Dictionary<int, OrdenesDeID> m_diccOrdenesMaximoAbsoluto;

		protected Dictionary<int, OrdenesDeID> m_diccOrdenesPromedio;

		protected Dictionary<int, Resultado> m_diccResultados;

		[SerializeField]
		protected List<Valor> m_valoresPorDefecto;

		[SerializeField]
		protected List<OrdenesDeID> m_ordenesValorMaximoAbsoluto;

		[SerializeField]
		protected List<OrdenesDeID> m_ordenesPromedio;

		[SerializeField]
		protected List<Resultado> m_resultados;

		[ReadOnlyUI]
		[SerializeField]
		private List<string> m_keys;

		protected abstract TipoDeValor valorActualSeModificaComo { get; }

		protected abstract int cantidadDeTipos { get; }

		public IReadOnlyDictionary<int, Resultado> diccResultados => m_diccResultados;

		public event Action<ControllerMultipleDirectoModificableDeUnSoloFloat> updating;

		public event Action<ControllerMultipleDirectoModificableDeUnSoloFloat> updated;

		public abstract string KeyDeIndex(int index);

		public abstract int IndexDeKey(string key);

		protected abstract float ValorPorDefectoDeIndex(int index);

		protected abstract void ActualizarValor(int index, Valor valor);

		protected abstract void SetValues(Dictionary<int, Resultado> diccResultados, List<Resultado> resultados);

		protected abstract void SetDefaultValues();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetManualStart();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			FixValues();
		}

		protected void DoStart()
		{
			m_diccValoresPorDefecto = new Dictionary<int, Valor>(cantidadDeTipos);
			m_diccOrdenesPromedio = new Dictionary<int, OrdenesDeID>(cantidadDeTipos);
			m_diccOrdenesMaximoAbsoluto = new Dictionary<int, OrdenesDeID>(cantidadDeTipos);
			m_diccResultados = new Dictionary<int, Resultado>(cantidadDeTipos);
			m_keys = new List<string>(cantidadDeTipos);
			m_valoresPorDefecto = new List<Valor>(cantidadDeTipos);
			m_resultados = new List<Resultado>(cantidadDeTipos);
			m_ordenesPromedio = new List<OrdenesDeID>(cantidadDeTipos);
			m_ordenesValorMaximoAbsoluto = new List<OrdenesDeID>(cantidadDeTipos);
			for (int i = 0; i < cantidadDeTipos; i++)
			{
				string text = KeyDeIndex(i);
				Valor valor = new Valor(text, ValorPorDefectoDeIndex(i));
				OrdenesDeID ordenesDeID = new OrdenesDeID(text);
				OrdenesDeID ordenesDeID2 = new OrdenesDeID(text);
				Resultado resultado = new Resultado(text);
				m_diccValoresPorDefecto.Add(i, valor);
				m_diccOrdenesPromedio.Add(i, ordenesDeID2);
				m_diccOrdenesMaximoAbsoluto.Add(i, ordenesDeID);
				m_diccResultados.Add(i, resultado);
				m_valoresPorDefecto.Add(valor);
				m_ordenesPromedio.Add(ordenesDeID2);
				m_ordenesValorMaximoAbsoluto.Add(ordenesDeID);
				m_resultados.Add(resultado);
				m_keys.Add(text);
			}
			ManualStart();
		}

		public Valor ObtenerValorActual(string id)
		{
			int num = IndexDeKey(id);
			if (num < 0)
			{
				return null;
			}
			return ObtenerValorActual(num);
		}

		public Valor ObtenerValorActual(int index)
		{
			if (!m_keys.ContieneIndex(index))
			{
				return null;
			}
			if (m_diccValoresPorDefecto.TryGetValue(index, out var value))
			{
				return value;
			}
			return null;
		}

		public OrdenesDeID ObtenerOrdenesDeID(string id, TipoDeOrden tipo)
		{
			int num = IndexDeKey(id);
			if (num < 0)
			{
				return null;
			}
			return ObtenerOrdenesDeID(num, tipo);
		}

		public OrdenesDeID ObtenerOrdenesDeID(int index, TipoDeOrden tipo)
		{
			try
			{
				if ((tipo switch
				{
					TipoDeOrden.obtenerMaximoAbsoluto => m_diccOrdenesMaximoAbsoluto, 
					TipoDeOrden.obtenerPromedio => m_diccOrdenesPromedio, 
					_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
				}).TryGetValue(index, out var value))
				{
					return value;
				}
				return null;
			}
			catch (Exception)
			{
				throw;
			}
		}

		protected abstract void Updating();

		protected abstract void Updated();

		protected void DoUpdate()
		{
			for (int i = 0; i < m_keys.Count; i++)
			{
				Valor valor = m_diccValoresPorDefecto[i];
				ActualizarValor(i, valor);
			}
			Updating();
			this.updating?.Invoke(this);
			try
			{
				for (int j = 0; j < m_keys.Count; j++)
				{
					OrdenesDeID ordenesDeID = m_diccOrdenesMaximoAbsoluto[j];
					OrdenesDeID ordenesDeID2 = m_diccOrdenesPromedio[j];
					Resultado resultado = m_diccResultados[j];
					Valor valor2 = m_diccValoresPorDefecto[j];
					float? num2;
					float? num;
					switch (valorActualSeModificaComo)
					{
					case TipoDeValor.maximoAbsoluto:
						num2 = ordenesDeID.modificable.MaximoValorAbsolutoIncluyendo(valor2.valor);
						num = ordenesDeID2.modificable.TryObtenerPromedioNormalizadofloat();
						break;
					case TipoDeValor.promedio:
						num = ordenesDeID2.modificable.PromediarNormalizadoConValor(valor2.valor);
						num2 = ordenesDeID.modificable.TryObtenerMaximoFloatAbsoluto();
						break;
					case TipoDeValor.bajaPrioridad:
						num = ordenesDeID2.modificable.TryObtenerPromedioNormalizadofloat();
						num2 = ordenesDeID.modificable.TryObtenerMaximoFloatAbsoluto();
						break;
					default:
						throw new ArgumentOutOfRangeException(valorActualSeModificaComo.ToString());
					}
					if (valorActualSeModificaComo != TipoDeValor.bajaPrioridad && !num.HasValue && !num2.HasValue)
					{
						throw new NotSupportedException("Esto no es posible");
					}
					float num3 = ((!num.HasValue && !num2.HasValue) ? Mathf.Lerp(resultado.valor, valor2.valor, bajaProridadVelocidad + Time.deltaTime * 2f) : ((!num2.HasValue) ? num.Value : ((!num.HasValue) ? num2.Value : ((!(num.Value >= Mathf.Abs(num2.Value))) ? (num2.Value + num.Value) : num.Value))));
					float num4 = valor2.weight * weight;
					if (Application.isEditor)
					{
						if (float.IsNaN(num4) || float.IsInfinity(num4))
						{
							Debug.LogError("weight value de controllador fue invalido " + num4, this);
							Debug.Break();
						}
						if (float.IsNaN(num3) || float.IsInfinity(num3))
						{
							Debug.LogError("val value de controllador fue invalido " + num3, this);
							Debug.Break();
						}
						if (float.IsNaN(valor2.defaultValor) || float.IsInfinity(valor2.defaultValor))
						{
							Debug.LogError("defaultValor value de controllador fue invalido " + valor2.defaultValor, this);
							Debug.Break();
						}
					}
					resultado.valor = Mathf.Lerp(valor2.defaultValor, num3, num4);
				}
				SetValues(m_diccResultados, m_resultados);
			}
			finally
			{
				this.updated?.Invoke(this);
				Updated();
			}
		}

		protected void FixValues()
		{
			SetDefaultValues();
		}
	}
}
