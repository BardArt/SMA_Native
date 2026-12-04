using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public abstract class Alterador : IAlteradorEventsInterface
	{
		[HideInInspector]
		[SerializeField]
		private string name;

		[HideInInspector]
		public bool flagForceUpdate;

		private List<ComponenteParaAlterador> m_componentes = new List<ComponenteParaAlterador>();

		protected bool m_applyOnEveryUpdate;

		public readonly HolderDeAlteradores holder;

		[NonSerialized]
		private bool Stared;

		public virtual int indexCount { get; }

		public virtual int indexMaxCount { get; }

		public virtual bool esSensible { get; set; }

		public virtual bool esVolatil { get; set; }

		public string nombre => name;

		public virtual bool applyAtStart => true;

		public virtual bool applyOnEveryUpdate
		{
			get
			{
				return m_applyOnEveryUpdate;
			}
			set
			{
				m_applyOnEveryUpdate = value;
			}
		}

		public abstract bool isInitialState { get; }

		public virtual bool checkearSiEsValorPorDefectoalIniciar => true;

		public bool stared => Stared;

		public HolderDeAlteradores owner => holder;

		public abstract int cantidadDeModificadores { get; }

		public event Action<Alterador> changedAndApplyed;

		protected Alterador(string Name, HolderDeAlteradores holder)
		{
			if (string.IsNullOrEmpty(Name.Trim()))
			{
				throw new ArgumentNullException("Name", "Name null reference.");
			}
			name = Name;
			if (holder == null)
			{
				throw new ArgumentNullException("holder", "holder null reference.");
			}
			this.holder = holder;
		}

		void IAlteradorEventsInterface.Awake()
		{
		}

		void IAlteradorEventsInterface.Start()
		{
			if (!Stared)
			{
				Stared = true;
				OnStart();
				OnStartComponents();
				if (applyAtStart)
				{
					Apply();
					ApplyComponents();
					Applyed();
					ApplyedComponents();
					SaveChanges();
					SaveChangesComponents();
					this.changedAndApplyed?.Invoke(this);
				}
			}
		}

		void IAlteradorEventsInterface.ResetToStart(bool forceUpdate)
		{
			if (!stared)
			{
				((IAlteradorEventsInterface)this).Start();
			}
			ResetToStart();
			ResetToStartComponents();
			if (forceUpdate)
			{
				((IAlteradorEventsInterface)this).Update();
			}
		}

		void IAlteradorEventsInterface.Update()
		{
			bool num = Updating();
			bool flag = UpdatingComponents();
			if (num && flag)
			{
				bool num2 = IsChanged();
				bool flag2 = IsChangedComponents();
				if (num2 || flag2 || applyOnEveryUpdate || flagForceUpdate)
				{
					flagForceUpdate = false;
					Apply();
					ApplyComponents();
					Applyed();
					ApplyedComponents();
					SaveChanges();
					SaveChangesComponents();
					this.changedAndApplyed?.Invoke(this);
				}
				Updated();
				UpdatedComponents();
			}
		}

		void IAlteradorEventsInterface.Destroyed(bool quitting)
		{
			Destroyed(quitting);
			DestroyedComponents(quitting);
		}

		private void OnStartComponents()
		{
			for (int i = 0; i < m_componentes.Count; i++)
			{
				((IComponenteParaAlteradorEventos)m_componentes[i]).OnStart();
			}
		}

		private bool UpdatingComponents()
		{
			bool result = true;
			for (int i = 0; i < m_componentes.Count; i++)
			{
				if (!((IComponenteParaAlteradorEventos)m_componentes[i]).Updating())
				{
					result = false;
				}
			}
			return result;
		}

		private void UpdatedComponents()
		{
			for (int i = 0; i < m_componentes.Count; i++)
			{
				((IComponenteParaAlteradorEventos)m_componentes[i]).Updated();
			}
		}

		private bool IsChangedComponents()
		{
			bool result = false;
			for (int i = 0; i < m_componentes.Count; i++)
			{
				if (((IComponenteParaAlteradorEventos)m_componentes[i]).IsChanged())
				{
					result = true;
				}
			}
			return result;
		}

		private void ResetToStartComponents()
		{
			for (int i = 0; i < m_componentes.Count; i++)
			{
				((IComponenteParaAlteradorEventos)m_componentes[i]).ResetToStart();
			}
		}

		private void ApplyedComponents()
		{
			for (int i = 0; i < m_componentes.Count; i++)
			{
				((IComponenteParaAlteradorEventos)m_componentes[i]).Applyed();
			}
		}

		private void ApplyComponents()
		{
			for (int i = 0; i < m_componentes.Count; i++)
			{
				((IComponenteParaAlteradorEventos)m_componentes[i]).Apply();
			}
		}

		private void SaveChangesComponents()
		{
			for (int i = 0; i < m_componentes.Count; i++)
			{
				((IComponenteParaAlteradorEventos)m_componentes[i]).SaveChanges();
			}
		}

		private void DestroyedComponents(bool quitting)
		{
			for (int i = 0; i < m_componentes.Count; i++)
			{
				((IComponenteParaAlteradorEventos)m_componentes[i]).Destroyed(quitting);
			}
		}

		public void AddComponente(ComponenteParaAlterador comp)
		{
			if (Stared)
			{
				throw new InvalidOperationException();
			}
			m_componentes.Add(comp);
		}

		public void SetRandomValue(float InOutPower = 1f)
		{
			float[] array = new float[cantidadDeModificadores];
			for (int i = 0; i < cantidadDeModificadores; i++)
			{
				array[i] = UnityEngine.Random.value;
			}
			if (InOutPower == 1f)
			{
				Modificar(array);
			}
			else
			{
				ModificarInOut(array, InOutPower);
			}
			flagForceUpdate = true;
		}

		public void SetRandomValue(params (float min, float max, float toDefaultPower)[] minMaxPower)
		{
			if (minMaxPower == null || minMaxPower.Length != cantidadDeModificadores)
			{
				Debug.LogError("cantidad de poderes no es la misma");
				SetRandomValue();
				return;
			}
			for (int i = 0; i < cantidadDeModificadores; i++)
			{
				(float, float, float) tuple = minMaxPower[i];
				float deZeroAUnoMod = UnityEngine.Random.Range(tuple.Item1, tuple.Item2);
				float item = tuple.Item3;
				if (item == 1f)
				{
					Modificar(i, deZeroAUnoMod);
				}
				else
				{
					ModificarInOut(i, deZeroAUnoMod, item);
				}
			}
			flagForceUpdate = true;
		}

		protected abstract void OnStart();

		protected abstract void ResetToStart();

		protected abstract void ResetValores();

		protected abstract bool Updating();

		protected abstract void Updated();

		protected abstract bool IsChanged();

		protected abstract void Applyed();

		protected abstract void Apply();

		protected abstract void SaveChanges();

		protected abstract void Destroyed(bool quitting);

		public abstract void ModificarInOut(IList<float> deZeroAUnoMods, float power);

		public abstract void Modificar(IList<float> deZeroAUnoMods);

		public abstract void ModificarInOut(int valorIndex, float deZeroAUnoMod, float power);

		public abstract void Modificar(int valorIndex, float deZeroAUnoMod);

		public abstract void AddionarValorUnclamped(IList<float> puntos);

		public abstract void ModificarValores(IList<float> deZeroA100Valores);

		public abstract void ExportarModificadores(IList<float> deZeroAUnoMods);

		public abstract void ExportarValores(IList<float> deZeroA100Valores);

		public abstract void LoadDefaultModificar(IList<float> deZeroAUnoMods, int startInclusive = 0, int endExclusive = int.MaxValue);

		public virtual string GetLabelDeValorIndex(int index)
		{
			if (index == 0)
			{
				return "Valor";
			}
			return "Valor " + index;
		}

		public static int GetIndexDeMod(float mod, int count)
		{
			if (count <= 0 || mod < 0f)
			{
				return 0;
			}
			return Mathf.RoundToInt(Mathf.Lerp(0f, count - 1, mod));
		}

		public static float GetValorDeIndex(int index, int count)
		{
			if (count <= 0 || index < 0)
			{
				return 0f;
			}
			return Mathf.InverseLerp(0f, count - 1, index) * 100f;
		}
	}
}
