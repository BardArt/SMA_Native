using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Estimulos;
using Assets.TValle.BeachGirl.Estimulos.Informers;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	public class TouchesByMainInFrame : EstimuloInFrame, ICharTouchInformerV2User, IInformerDeEstimulosUser
	{
		private ICharTouchInformerV2 m_charTouchInformer;

		private DictionaryDeEstimulosTactiles m_result = new DictionaryDeEstimulosTactiles();

		private PoolDeInteraccionEstimulante<EstimuloTactil> m_pool = new PoolDeInteraccionEstimulante<EstimuloTactil>();

		private PoolDeInteraccionEstimulante<EstimuloTactilDeSemen> m_poolSemen = new PoolDeInteraccionEstimulante<EstimuloTactilDeSemen>();

		public DictionaryDeEstimulosTactiles frameTouchesConPrioridad => m_result;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_charTouchInformer = m_character.GetComponentInChildren<ICharTouchInformerV2>();
			if (m_charTouchInformer == null)
			{
				throw new ArgumentNullException("m_charTouchInformer", "m_charTouchInformer null reference.");
			}
		}

		protected sealed override void OnUpdateEstimulo(EmocionesFemeninas emos)
		{
			if (m_result.Count > 0)
			{
				foreach (KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))> item in m_result)
				{
					RetornarInstancia(item.Value.Item1);
					if (item.Value.Item2.Item1 != null)
					{
						RetornarInstancia(item.Value.Item2.Item1);
					}
				}
				m_result.Clear();
			}
			Character current2 = MainChar.current;
			if (current2 == null)
			{
				return;
			}
			m_charTouchInformer.EstimulosProducidosPor(current2, this, m_result);
			IReadOnlyList<ICharacter> slavesDe = Singleton<CharacteresActivos>.instance.GetSlavesDe(current2);
			if (slavesDe != null)
			{
				for (int i = 0; i < slavesDe.Count; i++)
				{
					m_charTouchInformer.EstimulosProducidosPor(slavesDe[i], this, m_result);
				}
			}
		}

		public void RetornarInstancia<T>(T isntance) where T : InteracionEstimulanteBasica
		{
			EstimuloTactil item = isntance as EstimuloTactil;
			if (isntance is EstimuloTactilDeSemen item2)
			{
				m_poolSemen.ReturnItem(item2);
			}
			else
			{
				m_pool.ReturnItem(item);
			}
		}

		public T ProducirInstancia<T>() where T : InteracionEstimulanteBasica
		{
			if (typeof(T) == typeof(EstimuloTactil))
			{
				return m_pool.GetItem() as T;
			}
			if (typeof(T) == typeof(EstimuloTactilDeSemen))
			{
				return m_poolSemen.GetItem() as T;
			}
			throw new NotSupportedException();
		}
	}
}
