using System;
using System.Collections.Generic;

namespace TValleCustomClases
{
	public abstract class CoolDownPorID<Ttipo>
	{
		public Func<float> defaultCooldwonGetter;

		private Dictionary<int, CoolDown> m_dic = new Dictionary<int, CoolDown>();

		public CoolDownPorID(Func<float> defaultCooldwonGetter)
		{
			this.defaultCooldwonGetter = defaultCooldwonGetter;
		}

		protected abstract int ConvertirTipoAId(Ttipo tipo);

		public bool IsOn(Ttipo tipo, float mod = 1f)
		{
			int key = ConvertirTipoAId(tipo);
			if (m_dic.TryGetValue(key, out var value))
			{
				return value.IsOn(mod);
			}
			value = new CoolDown(defaultCooldwonGetter());
			m_dic.Add(key, value);
			return value.IsOn(mod);
		}

		public float Left(Ttipo tipo)
		{
			int key = ConvertirTipoAId(tipo);
			if (m_dic.TryGetValue(key, out var value))
			{
				return value.left;
			}
			value = new CoolDown(defaultCooldwonGetter());
			m_dic.Add(key, value);
			return value.left;
		}

		public void Apply(Ttipo tipo)
		{
			int key = ConvertirTipoAId(tipo);
			if (m_dic.TryGetValue(key, out var value))
			{
				value.ApplyNext(defaultCooldwonGetter());
				return;
			}
			value = new CoolDown(defaultCooldwonGetter());
			m_dic.Add(key, value);
			value.Apply();
		}

		public void ApplyNext(Ttipo tipo, float next)
		{
			int key = ConvertirTipoAId(tipo);
			if (m_dic.TryGetValue(key, out var value))
			{
				value.ApplyNext(next);
				return;
			}
			value = new CoolDown(next);
			m_dic.Add(key, value);
			value.ApplyNext(next);
		}
	}
}
