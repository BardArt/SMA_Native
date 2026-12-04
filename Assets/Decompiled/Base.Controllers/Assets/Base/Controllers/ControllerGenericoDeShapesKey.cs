using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts;
using UnityEngine;

namespace Assets.Base.Controllers
{
	public abstract class ControllerGenericoDeShapesKey : AplicableBehaviour
	{
		[Serializable]
		public abstract class GrupoBase
		{
			public int[] grupo;

			public Dictionary<int, int> shapeIndexToLocalIndex;

			public abstract void Update(ControllerGenericoDeShapesKey controller);

			public abstract float ApplyTo(int shapeIndex, float value);

			internal void Init(ControllerGenericoDeShapesKey controller, string[] names)
			{
				grupo = names.Select(delegate(string g)
				{
					controller.m_nombreToIndex.TryGetValue(g, out var value);
					return value;
				}).ToArray();
				shapeIndexToLocalIndex = grupo.Select((int value, int index) => (value: value, index: index)).ToDictionary(((int value, int index) par) => par.value, ((int value, int index) par) => par.index);
			}
		}

		[Serializable]
		public class GrupoNormalizadoExagerado : GrupoBase
		{
			public float exageracionPower = 4f;

			[SerializeField]
			private float m_max;

			private float[] m_actualesW;

			private float[] m_mods;

			private HashSet<int> repetidos = new HashSet<int>();

			public float max => m_max;

			public override void Update(ControllerGenericoDeShapesKey controller)
			{
				if (m_actualesW == null || m_actualesW.Length != grupo.Length)
				{
					m_actualesW = new float[grupo.Length];
				}
				for (int i = 0; i < grupo.Length; i++)
				{
					float num = controller.GetModificablesDeShape(grupo[i]).valorCalculadoFast;
					int item = Mathf.RoundToInt(num);
					if (!repetidos.Add(item))
					{
						num *= 0.66666f;
					}
					float num2 = num / 100f;
					m_actualesW[i] = num2;
				}
				repetidos.Clear();
				m_max = m_actualesW.ExagerarWeigths(ref m_mods, exageracionPower);
			}

			public override float ApplyTo(int shapeIndex, float value)
			{
				float num = m_mods[shapeIndexToLocalIndex[shapeIndex]];
				return value * num;
			}
		}

		[Serializable]
		public class GrupoNormalizado : GrupoBase
		{
			[SerializeField]
			private float m_total;

			public float total => m_total;

			public override void Update(ControllerGenericoDeShapesKey controller)
			{
				m_total = 0f;
				for (int i = 0; i < grupo.Length; i++)
				{
					m_total += controller.GetModificablesDeShape(grupo[i]).valorCalculadoFast;
				}
			}

			public override float ApplyTo(int shapeIndex, float value)
			{
				if (m_total > 0f)
				{
					value *= value / m_total;
				}
				return value;
			}
		}

		[Serializable]
		public class GrupoNormalizadoLimitadoPorMaximoDeOtros : GrupoNormalizado
		{
			public int[] limites;

			public Dictionary<int, int> limiteIndexToLocalIndex;

			[SerializeField]
			private float m_disminucionPorMax;

			public float disminucionPorMax => m_disminucionPorMax;

			internal void Init(ControllerGenericoDeShapesKey controller, string[] names, string[] limitesNames)
			{
				Init(controller, names);
				limites = limitesNames.Select(delegate(string g)
				{
					controller.m_nombreToIndex.TryGetValue(g, out var value);
					return value;
				}).ToArray();
				limiteIndexToLocalIndex = limites.Select((int value, int index) => (value: value, index: index)).ToDictionary(((int value, int index) par) => par.value, ((int value, int index) par) => par.index);
			}

			public override void Update(ControllerGenericoDeShapesKey controller)
			{
				base.Update(controller);
				m_disminucionPorMax = 0f;
				for (int i = 0; i < limites.Length; i++)
				{
					m_disminucionPorMax = Mathf.Max(m_disminucionPorMax, controller.GetModificablesDeShape(limites[i]).valorCalculadoFast);
				}
			}

			public override float ApplyTo(int shapeIndex, float value)
			{
				float num = base.ApplyTo(shapeIndex, value);
				num -= m_disminucionPorMax;
				if (num < 0f)
				{
					return 0f;
				}
				return num;
			}
		}

		[Serializable]
		public class GrupoNormalizadoExageradoLimitadoPorMaximoDeOtros : GrupoNormalizadoExagerado
		{
			public int[] limites;

			public Dictionary<int, int> limiteIndexToLocalIndex;

			[SerializeField]
			private float m_disminucionPorMax;

			public float disminucionPorMax => m_disminucionPorMax;

			internal void Init(ControllerGenericoDeShapesKey controller, string[] names, string[] limitesNames)
			{
				Init(controller, names);
				limites = limitesNames.Select(delegate(string g)
				{
					controller.m_nombreToIndex.TryGetValue(g, out var value);
					return value;
				}).ToArray();
				limiteIndexToLocalIndex = limites.Select((int value, int index) => (value: value, index: index)).ToDictionary(((int value, int index) par) => par.value, ((int value, int index) par) => par.index);
			}

			public override void Update(ControllerGenericoDeShapesKey controller)
			{
				base.Update(controller);
				m_disminucionPorMax = 0f;
				for (int i = 0; i < limites.Length; i++)
				{
					m_disminucionPorMax = Mathf.Max(m_disminucionPorMax, controller.GetModificablesDeShape(limites[i]).valorCalculadoFast);
				}
			}

			public override float ApplyTo(int shapeIndex, float value)
			{
				float num = base.ApplyTo(shapeIndex, value);
				num -= m_disminucionPorMax;
				if (num < 0f)
				{
					return 0f;
				}
				return num;
			}
		}

		[Serializable]
		public class ShapeKeyValores : ValorFlotanteBaseLibre
		{
		}

		public float modificadorGeneral = 1f;

		[SerializeField]
		private ModificableDeFloat m_modificableGeneral = new ModificableDeFloat(1f);

		private Dictionary<string, int> m_nombreToIndex = new Dictionary<string, int>();

		private List<IShapeKey> m_ShapeKeys = new List<IShapeKey>();

		[SerializeField]
		private List<ShapeKeyValores> m_ShapeKeysMods = new List<ShapeKeyValores>();

		private IIKUpdater m_updater;

		private List<ModificadorDeFloat> m_modificadoresDeTodos = new List<ModificadorDeFloat>();

		private Dictionary<(string positiveName, string negativeName), string> m_nombreDeNombrePlarizado = new Dictionary<(string, string), string>();

		[SerializeReference]
		private List<GrupoBase> m_grupos = new List<GrupoBase>();

		private Dictionary<ShapeKeyValores, GrupoBase> m_grupoDeShape = new Dictionary<ShapeKeyValores, GrupoBase>();

		public ModificableDeFloat modificableGeneral => m_modificableGeneral;

		public event Action updated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
			m_ShapeKeys.Clear();
			InstantiateShapeKeys(m_ShapeKeys);
			for (int i = 0; i < m_ShapeKeys.Count; i++)
			{
				IShapeKey shapeKey = m_ShapeKeys[i];
				m_nombreToIndex.Add(shapeKey.nombre, i);
				ShapeKeyValores shapeKeyValores = new ShapeKeyValores();
				OnShapeKeyValoresCreado(shapeKeyValores, shapeKey);
				m_ShapeKeysMods.Add(shapeKeyValores);
				m_modificadoresDeTodos.Add(shapeKeyValores.ObtenerModificadorNotNull(this));
			}
			ProducirGrupos();
		}

		protected virtual void OnShapeKeyValoresCreado(ShapeKeyValores valores, IShapeKey shapeKey)
		{
		}

		public ShapeKeyValores GetModificablesDeShape(int index)
		{
			if (m_ShapeKeysMods.ContieneIndex(index))
			{
				return m_ShapeKeysMods[index];
			}
			return null;
		}

		public ShapeKeyValores GetModificablesDeShape(string shapeName)
		{
			if (m_nombreToIndex.TryGetValue(shapeName, out var value))
			{
				return m_ShapeKeysMods[value];
			}
			return null;
		}

		public ShapeKeyValores GetModificablesDeShape(string positiveName, string negativeName)
		{
			if (!m_nombreDeNombrePlarizado.TryGetValue((positiveName, negativeName), out var value))
			{
				value = negativeName + "/" + positiveName;
				m_nombreDeNombrePlarizado.Add((positiveName, negativeName), value);
			}
			if (m_nombreToIndex.TryGetValue(value, out var value2))
			{
				return m_ShapeKeysMods[value2];
			}
			return null;
		}

		[Obsolete("", true)]
		protected virtual void GetTargetShapeKeys(List<string> resultado)
		{
		}

		protected abstract void InstantiateShapeKeys(List<IShapeKey> resultado);

		protected virtual void ProducirGrupos()
		{
		}

		protected abstract SkinnedMeshRenderer GetRenderer();

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_updater.onAllIKsUpdated += M_updater_iKsUpdated;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_updater != null)
			{
				m_updater.onAllIKsUpdated -= M_updater_iKsUpdated;
			}
		}

		private void M_updater_iKsUpdated(IIKUpdater obj)
		{
			doUpdate();
		}

		public void DoUpdate()
		{
			doUpdate();
		}

		protected virtual bool CanUpdate()
		{
			return true;
		}

		protected void doUpdate()
		{
			if (!CanUpdate())
			{
				return;
			}
			try
			{
				SkinnedMeshRenderer renderer = GetRenderer();
				if (renderer == null)
				{
					return;
				}
				for (int i = 0; i < m_grupos.Count; i++)
				{
					m_grupos[i].Update(this);
				}
				float valor = m_modificableGeneral.ModificarValor(modificadorGeneral);
				for (int j = 0; j < m_modificadoresDeTodos.Count; j++)
				{
					m_modificadoresDeTodos[j].valor.valor = valor;
				}
				for (int k = 0; k < m_ShapeKeys.Count; k++)
				{
					IShapeKey shapeKey = m_ShapeKeys[k];
					ShapeKeyValores shapeKeyValores = m_ShapeKeysMods[k];
					float num = shapeKeyValores.valorCalculadoFast;
					if (m_grupoDeShape.TryGetValue(shapeKeyValores, out var value))
					{
						num = value.ApplyTo(m_nombreToIndex[shapeKey.nombre], num);
					}
					shapeKey.SetValor(renderer, num);
				}
			}
			finally
			{
				this.updated?.Invoke();
			}
		}

		public float GetValorActual(int index)
		{
			if (m_ShapeKeysMods.ContieneIndex(index))
			{
				return m_ShapeKeys[index].GetValor(GetRenderer());
			}
			return 0f;
		}

		public float GetValorActual(string shapeName)
		{
			if (m_nombreToIndex.TryGetValue(shapeName, out var value))
			{
				return m_ShapeKeys[value].GetValor(GetRenderer());
			}
			return 0f;
		}

		public float GetValorActual(string positiveName, string negativeName)
		{
			if (!m_nombreDeNombrePlarizado.TryGetValue((positiveName, negativeName), out var value))
			{
				value = negativeName + "/" + positiveName;
				m_nombreDeNombrePlarizado.Add((positiveName, negativeName), value);
			}
			if (m_nombreToIndex.TryGetValue(value, out var value2))
			{
				return m_ShapeKeys[value2].GetValor(GetRenderer());
			}
			return 0f;
		}

		protected GrupoNormalizado AgruparNormalizando(params string[] names)
		{
			GrupoNormalizado g = new GrupoNormalizado();
			g.Init(this, names);
			m_grupos.Add(g);
			names.ForEach(delegate(string n)
			{
				m_grupoDeShape.Add(GetModificablesDeShape(n), g);
			});
			return g;
		}

		protected GrupoNormalizadoExagerado AgruparNormalizandoExagerado(float exageracionPower = 4f, params string[] names)
		{
			GrupoNormalizadoExagerado g = new GrupoNormalizadoExagerado();
			g.Init(this, names);
			g.exageracionPower = exageracionPower;
			m_grupos.Add(g);
			names.ForEach(delegate(string n)
			{
				m_grupoDeShape.Add(GetModificablesDeShape(n), g);
			});
			return g;
		}

		protected GrupoNormalizadoLimitadoPorMaximoDeOtros AgruparNormalizando(string[] limites, params string[] names)
		{
			GrupoNormalizadoLimitadoPorMaximoDeOtros g = new GrupoNormalizadoLimitadoPorMaximoDeOtros();
			g.Init(this, names, limites);
			m_grupos.Add(g);
			names.ForEach(delegate(string n)
			{
				m_grupoDeShape.Add(GetModificablesDeShape(n), g);
			});
			return g;
		}

		protected GrupoNormalizadoExageradoLimitadoPorMaximoDeOtros AgruparNormalizandoExagerado(string[] limites, float exageracionPower = 4f, params string[] names)
		{
			GrupoNormalizadoExageradoLimitadoPorMaximoDeOtros g = new GrupoNormalizadoExageradoLimitadoPorMaximoDeOtros();
			g.Init(this, names, limites);
			g.exageracionPower = exageracionPower;
			m_grupos.Add(g);
			names.ForEach(delegate(string n)
			{
				m_grupoDeShape.Add(GetModificablesDeShape(n), g);
			});
			return g;
		}
	}
}
