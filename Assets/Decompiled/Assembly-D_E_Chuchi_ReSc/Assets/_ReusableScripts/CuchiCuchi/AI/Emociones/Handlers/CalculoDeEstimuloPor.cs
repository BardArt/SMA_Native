using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public abstract class CalculoDeEstimuloPor<T_ICalculoDeEstimulo, TEstimulosCollection, TEstimulosCollectionItem, TConfig, TEstimuloEnFrameCollecor> : CalculoDeEstimuloEnFrame<TConfig, TEstimuloEnFrameCollecor>, ICalculadorDeEstimulo<T_ICalculoDeEstimulo>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable, ICalculadorDeEstimuloClasificable, ICalculadorDeEstimuloOnCalculoCallbacks<T_ICalculoDeEstimulo> where T_ICalculoDeEstimulo : class, IClearable, ICalculoDeEstimulo, new() where TEstimulosCollection : ICollection<TEstimulosCollectionItem> where TConfig : new() where TEstimuloEnFrameCollecor : MonoBehaviour
	{
		public bool generar = true;

		[SerializeField]
		[ReadOnlyUI]
		protected bool removerDataSiEstaLlegoAlMaximo;

		private SimplePoolDeClearables<T_ICalculoDeEstimulo> m_pool = new SimplePoolDeClearables<T_ICalculoDeEstimulo>();

		[Obsolete("", true)]
		protected T_ICalculoDeEstimulo m_masFuerteGenerada;

		[SerializeField]
		protected List<T_ICalculoDeEstimulo> m_dataGenerada = new List<T_ICalculoDeEstimulo>();

		[SerializeField]
		protected List<T_ICalculoDeEstimulo> m_dataGeneradaConEstimuloMasFuerteAlMasDebil = new List<T_ICalculoDeEstimulo>();

		[Obsolete("ahora todos los resultado y estados de resultados deben ser registrados", true)]
		T_ICalculoDeEstimulo ICalculadorDeEstimulo<T_ICalculoDeEstimulo>.calculoMasFuerte => m_masFuerteGenerada;

		[Obsolete("ahora todos los resultado y estados de resultados deben ser registrados", true)]
		public ICalculoDeEstimulo calculoMasFuerteBase => m_masFuerteGenerada;

		[Obsolete("ahora todos los resultado y estados de resultados deben ser registrados", true)]
		public bool estimuloExisteEnFrame => m_dataGeneradaConEstimuloMasFuerteAlMasDebil.Count > 0;

		public int cantidadDeCalculosEnFrame => m_dataGenerada.Count;

		public int cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil => m_dataGeneradaConEstimuloMasFuerteAlMasDebil.Count;

		[Obsolete("", true)]
		public override bool puedeSerUsadoPorAI => true;

		public abstract DireccionDeEstimulo direccionDeEstimulo { get; }

		public virtual bool esGolpe => false;

		protected virtual bool removerDataSiEstaNoTieneEstimulo { get; }

		[Obsolete("", true)]
		public T_ICalculoDeEstimulo masFuerteGenerada => m_masFuerteGenerada;

		public List<T_ICalculoDeEstimulo> dataGenerada => m_dataGenerada;

		public List<T_ICalculoDeEstimulo> dataGeneradaConEstimuloMasFuerteAlMasDebil => m_dataGeneradaConEstimuloMasFuerteAlMasDebil;

		public event CalculadorOnCalculadoCallbacksHandler<T_ICalculoDeEstimulo> preCalculadoDeEstimulo;

		public event CalculadorOnCalculadoCallbacksHandler<T_ICalculoDeEstimulo> postCalculadoDeEstimulo;

		public ICalculoDeEstimulo GetCalculoEnFrameBase(int index)
		{
			return GetCalculoEnFrame(index);
		}

		public ICalculoDeEstimulo GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(int index)
		{
			return GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(index);
		}

		public T_ICalculoDeEstimulo GetCalculoEnFrame(int index)
		{
			return m_dataGenerada[index];
		}

		public T_ICalculoDeEstimulo GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(int index)
		{
			return m_dataGeneradaConEstimuloMasFuerteAlMasDebil[index];
		}

		public bool TryInstantiateCalculo(out T_ICalculoDeEstimulo calculo)
		{
			calculo = new T_ICalculoDeEstimulo();
			return true;
		}

		public bool TryInstantiateCalculoBase(out ICalculoDeEstimulo calculo)
		{
			T_ICalculoDeEstimulo calculo2;
			bool result = TryInstantiateCalculo(out calculo2);
			calculo = calculo2;
			return result;
		}

		[Obsolete("", true)]
		public void GetCalculosDelMasFuerteAlMasDebil(IList<T_ICalculoDeEstimulo> resultado)
		{
			for (int i = 0; i < m_dataGeneradaConEstimuloMasFuerteAlMasDebil.Count; i++)
			{
				resultado.Add(m_dataGeneradaConEstimuloMasFuerteAlMasDebil[i]);
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_pool.itemCreated += M_pool_itemCreated;
			m_pool.itemReturning += M_pool_itemReturning;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_pool.itemCreated -= M_pool_itemCreated;
			m_pool.itemReturning -= M_pool_itemReturning;
			ClearOldData();
		}

		protected sealed override void Updating(float deltaTime)
		{
			ClearOldData();
		}

		protected sealed override void DoUpdate(ref float generadoNoLimitado, ref float generadoLimitado, ref float cambiarValorDeEmocionDespuesDeTiempoMod, float deltaTime)
		{
			TEstimulosCollection estimulosEnFrame = GetEstimulosEnFrame(m_EstimuloByMainInFrame);
			if (estimulosEnFrame.Count != 0 && generar)
			{
				GenerarDataLoop(estimulosEnFrame, deltaTime, ref cambiarValorDeEmocionDespuesDeTiempoMod);
				Calcular(out generadoNoLimitado, out generadoLimitado);
			}
		}

		private void M_pool_itemReturning(SimplePool<T_ICalculoDeEstimulo> arg1, T_ICalculoDeEstimulo arg2)
		{
			OnPoolReturningItem(m_pool, arg2);
		}

		private void M_pool_itemCreated(SimplePool<T_ICalculoDeEstimulo> arg1, T_ICalculoDeEstimulo arg2)
		{
			OnPoolCreatedItem(m_pool, arg2);
		}

		protected virtual void OnPoolCreatedItem(SimplePoolDeClearables<T_ICalculoDeEstimulo> pool, T_ICalculoDeEstimulo itemCreated)
		{
		}

		protected virtual void OnPoolReturningItem(SimplePoolDeClearables<T_ICalculoDeEstimulo> pool, T_ICalculoDeEstimulo itemReturning)
		{
		}

		private void Calcular(out float generadoNoLimitado, out float generadoLimitado)
		{
			generadoLimitado = (generadoNoLimitado = 0f);
			float total = m_Emo.value.total;
			for (int num = m_dataGeneradaConEstimuloMasFuerteAlMasDebil.Count - 1; num >= 0; num--)
			{
				T_ICalculoDeEstimulo val = m_dataGeneradaConEstimuloMasFuerteAlMasDebil[num];
				float num2 = PostCalculoDeEstimulo(val);
				if (num2 < 0f)
				{
					Debug.LogWarning("calculo de data es menor a zero, esto no es apropiado.");
					num2 = 0f;
				}
				this.postCalculadoDeEstimulo?.Invoke(val, num2, this);
				float maxEmoValueDeGrupo;
				bool flag = MaximoAlcanzado(val, total, out maxEmoValueDeGrupo);
				generadoNoLimitado += num2;
				AplicarMaxValueEmoMods(val, flag, total, maxEmoValueDeGrupo, out var modificadorDEmocionChange);
				generadoLimitado += num2 * modificadorDEmocionChange;
				if (num2 <= 0f && removerDataSiEstaNoTieneEstimulo)
				{
					m_dataGeneradaConEstimuloMasFuerteAlMasDebil.RemoveAt(num);
				}
				else if (flag && removerDataSiEstaLlegoAlMaximo)
				{
					m_dataGeneradaConEstimuloMasFuerteAlMasDebil.RemoveAt(num);
				}
			}
			SortMasFuerteAlMasDebil(m_dataGeneradaConEstimuloMasFuerteAlMasDebil);
		}

		protected abstract void AplicarMaxValueEmoMods(T_ICalculoDeEstimulo data, bool maximoAlcanzado, float currentEmoValue, float maxEmoValueDeGrupo, out float modificadorDEmocionChange);

		private void GenerarDataLoop(TEstimulosCollection estimulosCollection, float deltaTime, ref float cambiarValorDeEmocionDespuesDeTiempoMod)
		{
			try
			{
				int num = 0;
				foreach (TEstimulosCollectionItem item2 in estimulosCollection)
				{
					try
					{
						if (!ItemEsValido(item2, num))
						{
							continue;
						}
						T_ICalculoDeEstimulo item = m_pool.GetItem();
						PoblarDataConItem(item, item2, num, deltaTime, estimulosCollection);
						PostPoblarDataConItem(item, estimulosCollection);
						if (!DataGeneradaEsValida(item, num))
						{
							m_pool.ReturnItem(item);
							continue;
						}
						OnDataGenerada(item);
						m_dataGenerada.Add(item);
						float num2 = PreCalculoDeEstimulo(item);
						this.preCalculadoDeEstimulo?.Invoke(item, num2, this);
						if (item.producidoPor == null)
						{
							throw new InvalidOperationException();
						}
						if (num2 > 0f)
						{
							m_dataGeneradaConEstimuloMasFuerteAlMasDebil.Add(item);
							OnDataAdded(item);
						}
						else if (removerDataSiEstaNoTieneEstimulo)
						{
							m_dataGenerada.RemoveAt(m_dataGenerada.Count - 1);
							m_pool.ReturnItem(item);
						}
						cambiarValorDeEmocionDespuesDeTiempoMod *= ModParaCambiarValorDeEmocionDespuesDeTiempo(item);
					}
					finally
					{
						num++;
					}
				}
			}
			finally
			{
				SortMasFuerteAlMasDebil(m_dataGeneradaConEstimuloMasFuerteAlMasDebil);
			}
		}

		protected virtual void OnDataAdded(T_ICalculoDeEstimulo data)
		{
		}

		protected abstract void SortMasFuerteAlMasDebil(List<T_ICalculoDeEstimulo> calculos);

		protected void ClearOldData()
		{
			for (int i = 0; i < m_dataGenerada.Count; i++)
			{
				m_pool.ReturnItem(m_dataGenerada[i]);
			}
			if (m_dataGenerada.Count > 0)
			{
				m_dataGeneradaConEstimuloMasFuerteAlMasDebil.Clear();
				m_dataGenerada.Clear();
			}
			OnOldDataCleared();
		}

		protected abstract TEstimulosCollection GetEstimulosEnFrame(TEstimuloEnFrameCollecor collecor);

		protected abstract void OnOldDataCleared();

		protected abstract bool ItemEsValido(TEstimulosCollectionItem item, int index);

		protected abstract void PoblarDataConItem(T_ICalculoDeEstimulo data, TEstimulosCollectionItem item, int index, float deltaTime, TEstimulosCollection allItems);

		protected abstract void PostPoblarDataConItem(T_ICalculoDeEstimulo data, TEstimulosCollection allData);

		protected abstract bool DataGeneradaEsValida(T_ICalculoDeEstimulo data, int index);

		protected abstract float PreCalculoDeEstimulo(T_ICalculoDeEstimulo data);

		protected virtual float ModParaCambiarValorDeEmocionDespuesDeTiempo(T_ICalculoDeEstimulo data)
		{
			return 1f;
		}

		protected abstract bool MaximoAlcanzado(T_ICalculoDeEstimulo data, float valorDeEmovionActual, out float maxEmoValueDeGrupo);

		protected abstract float PostCalculoDeEstimulo(T_ICalculoDeEstimulo data);

		protected abstract void OnDataGenerada(T_ICalculoDeEstimulo data);

		bool ICalculadorDeEstimulo.isActiveAndEnabled => base.isActiveAndEnabled;

		bool ICalculadorDeEstimulo.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

		string ICalculadorDeEstimulo.name => base.name;

		bool IComponentAwakeable.isAwaken => base.isAwaken;

		void IComponentAwakeable.ManualAwake()
		{
			ManualAwake();
		}
	}
}
