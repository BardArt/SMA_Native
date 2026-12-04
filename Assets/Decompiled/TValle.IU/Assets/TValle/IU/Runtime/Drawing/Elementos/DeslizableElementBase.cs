using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public abstract class DeslizableElementBase : UIElemento, IUIElementoConExtraData, IUIElemento, IUIElementoConValorModificable
	{
		public Slider slider;

		private List<Func<object>> m_extradata;

		public IReadOnlyList<Func<object>> extradata
		{
			get
			{
				return m_extradata;
			}
			set
			{
				m_extradata = (List<Func<object>>)value;
				TryUpdateRangeWithExtraData();
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (slider == null)
			{
				throw new ArgumentNullException("slider", "slider null reference.");
			}
		}

		protected void TryUpdateRangeWithExtraData()
		{
			ITuple tuple = null;
			if (m_extradata != null && m_extradata.Count > 0)
			{
				for (int i = 0; i < m_extradata.Count; i++)
				{
					tuple = m_extradata[i]?.Invoke() as ITuple;
					if (tuple != null)
					{
						break;
					}
				}
			}
			if (tuple != null && tuple.Length == 2)
			{
				slider.minValue = Convert.ToSingle(tuple[0]);
				slider.maxValue = Convert.ToSingle(tuple[1]);
			}
		}

		public float GetValorAsModZeroToOne()
		{
			return Mathf.InverseLerp(slider.minValue, slider.maxValue, Convert.ToSingle(GetValor()));
		}

		public void SetValorAsModZeroToOne(float valorZeroToOne, bool silenced)
		{
			SetValor(Mathf.Lerp(slider.minValue, slider.maxValue, valorZeroToOne), silenced);
		}

		public abstract object GetValor();

		public abstract void SetValor(object valor, bool silenced);

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
