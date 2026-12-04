using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.Alteradores.Runtime.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public abstract class AlteradoresAdmin : AplicableBehaviour, IConjuntoDeAlteraciones
	{
		[NonSerialized]
		protected bool m_instanciando;

		[NonSerialized]
		protected bool m_instanciado;

		protected Dictionary<string, Alterador> m_dicc = new Dictionary<string, Alterador>();

		private static List<float> m_TEMP = new List<float>();

		public bool instanciando => m_instanciando;

		public bool instanciado => m_instanciado;

		IReadOnlyDictionary<string, Alterador> IConjuntoDeAlteraciones.ObtenerTodos()
		{
			return m_dicc;
		}

		public void GetValoresDeAlteradorModificadores(IDictionary<string, ModificadoresDeAlterador> resultado)
		{
			if (resultado == null)
			{
				throw new ArgumentNullException("resultado", "resultado null reference.");
			}
			foreach (KeyValuePair<string, Alterador> item in m_dicc)
			{
				GetValoresDeAlteradorModificadores(resultado.GetValueNotNull(item.Key), item.Value);
			}
		}

		public void GetClonesValoresDeAlteradorModificadores(IDictionary<string, ModificadoresDeAlterador> resultado)
		{
			if (resultado == null)
			{
				throw new ArgumentNullException("resultado", "resultado null reference.");
			}
			foreach (KeyValuePair<string, Alterador> item in m_dicc)
			{
				ModificadoresDeAlterador valueNotNull = resultado.GetValueNotNull(item.Key);
				GetValoresDeAlteradorModificadores(valueNotNull, item.Value);
				valueNotNull = valueNotNull.Copia();
				resultado[item.Key] = valueNotNull;
			}
		}

		public static void GetValoresDeAlteradorModificadores(ModificadoresDeAlterador target, Alterador source)
		{
			try
			{
				source.ExportarModificadores(m_TEMP);
				target.modificadores = m_TEMP.ToArray();
				target.sensible = source.esSensible;
				target.volatil = source.esVolatil;
				target.indexCount = source.indexCount;
				target.indexMaxCount = source.indexMaxCount;
				target.alteradorName = source.nombre;
				if (!target.defaultsLoaded)
				{
					target.InitDefaults(source);
				}
			}
			finally
			{
				m_TEMP.Clear();
			}
		}

		public static void ActualizarValoresDeAlteradorModificadores(IReadOnlyList<ModificadoresDeAlterador> target, IReadOnlyDictionary<string, Alterador> source)
		{
			foreach (ModificadoresDeAlterador item in target)
			{
				if (source.TryGetValue(item.alteradorName, out var value))
				{
					GetValoresDeAlteradorModificadores(item, value);
				}
			}
		}

		public static void GetValoresDeAlteradorModificadores(IDictionary<string, ModificadoresDeAlterador> target, IReadOnlyDictionary<string, Alterador> source)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
			foreach (KeyValuePair<string, Alterador> item in source)
			{
				GetValoresDeAlteradorModificadores(target.GetValueNotNull(item.Key), item.Value);
			}
		}

		protected virtual void Instanciar()
		{
			m_instanciando = true;
			try
			{
				List<HolderDeAlteradores> list = new List<HolderDeAlteradores>();
				GetComponentsInChildren(includeInactive: false, list);
				foreach (HolderDeAlteradores item in list)
				{
					Item_alteradoresIntanciados(item);
				}
				m_instanciado = true;
			}
			finally
			{
				m_instanciando = false;
			}
		}

		private void Item_alteradoresIntanciados(HolderDeAlteradores obj)
		{
			if (!obj.isStared)
			{
				obj.SetManualStart();
				obj.ManualStart();
			}
			obj.Instanciar();
			List<Alterador> list = new List<Alterador>();
			obj.ObtenerAlteradores(list);
			Add(list);
		}

		protected abstract bool PuedeAñadirAlterador(Alterador alterador);

		private void Add(List<Alterador> alters)
		{
			foreach (Alterador alter in alters)
			{
				if (alter == null)
				{
					throw new ArgumentNullException("item", "item null reference.");
				}
				if (PuedeAñadirAlterador(alter))
				{
					if (m_dicc.ContainsKey(alter.nombre))
					{
						Debug.LogError("Alterador con nombre repetido: " + alter.nombre, alter.holder);
					}
					else
					{
						m_dicc.Add(alter.nombre, alter);
					}
				}
			}
		}

		public T Obtener<T>(string nombre) where T : Alterador
		{
			if (m_dicc.TryGetValue(nombre, out var value))
			{
				return value as T;
			}
			return null;
		}

		public Alterador Obtener(string nombre)
		{
			if (m_dicc.TryGetValue(nombre, out var value))
			{
				return value;
			}
			return null;
		}
	}
	public abstract class AlteradoresAdmin<T_Mapa> : AlteradoresAdminConMapa where T_Mapa : MapaDeValoresDeAlteradoresBase
	{
		public bool autoLoadMapa;

		public T_Mapa mapaDeValores;

		public bool flagToForceUpdateValores;

		[NonSerialized]
		private T_Mapa m_mapaDeValoresUsando;

		public sealed override int updateEvent1Index => (int)updateMapaEvent;

		protected abstract GlobalUpdater.UpdateType updateMapaEvent { get; }

		public sealed override MapaDeValoresDeAlteradoresBase usandoBase => usando;

		public T_Mapa usando => m_mapaDeValoresUsando;

		public override string aplicarButtonString => "Update Alteradores Valores";

		protected override bool soloEnRunTime => true;

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_mapaDeValoresUsando = null;
		}

		protected override void Instanciar()
		{
			base.Instanciar();
			UpdateValoresWithMap();
			foreach (KeyValuePair<string, Alterador> item in m_dicc)
			{
				Alterador value = item.Value;
				if (value.checkearSiEsValorPorDefectoalIniciar && !value.isInitialState)
				{
					_ = value.isInitialState;
					Debug.LogError("Alterador de nombre: " + value.nombre + ". no esta en su default state al iniciar.", this);
				}
			}
		}

		protected abstract bool PuedeActualizar();

		protected abstract void ValoresUpdated();

		public sealed override void OnUpdateEvent1()
		{
			if (PuedeActualizar() && ((autoLoadMapa && mapaDeValores != m_mapaDeValoresUsando) || flagToForceUpdateValores))
			{
				flagToForceUpdateValores = false;
				m_mapaDeValoresUsando = mapaDeValores;
				UpdateValoresWithMap();
			}
		}

		public void UpdateValoresWithMap()
		{
			try
			{
				if (m_mapaDeValoresUsando == null)
				{
					ResetValores();
					return;
				}
				Dictionary<string, Alterador> dictionary = new Dictionary<string, Alterador>(m_dicc);
				foreach (ModificadoresDeAlterador item in m_mapaDeValoresUsando.ObtenerAlteradorModificadores())
				{
					if (m_dicc.TryGetValue(item.alteradorName, out var value))
					{
						dictionary.Remove(item.alteradorName);
						if (!item.defaultsLoaded)
						{
							item.InitDefaults(value);
						}
						item.TryApply(value, m_mapaDeValoresUsando);
					}
				}
				if (dictionary.Count <= 0)
				{
					return;
				}
				List<HolderDeAlteradores> list = new List<HolderDeAlteradores>();
				GetComponentsInChildren(includeInactive: false, list);
				foreach (HolderDeAlteradores item2 in list)
				{
					item2.OnMissingInMap(dictionary);
				}
			}
			finally
			{
				ValoresUpdated();
			}
		}

		public void UpdateValoresWithData(IEnumerable<ModificadoresDeAlterador> data)
		{
			try
			{
				if (data == null || data.Count() == 0)
				{
					ResetValores();
					return;
				}
				foreach (ModificadoresDeAlterador datum in data)
				{
					if (m_dicc.TryGetValue(datum.alteradorName, out var value))
					{
						if (!datum.defaultsLoaded)
						{
							datum.InitDefaults(value);
						}
						datum.TryApply(value, null);
					}
				}
			}
			finally
			{
				ValoresUpdated();
			}
		}

		public void ResetValores()
		{
			foreach (KeyValuePair<string, Alterador> item in m_dicc)
			{
				((IAlteradorEventsInterface)item.Value)?.ResetToStart(forceUpdate: false);
				Alterador value = item.Value;
				if (value.checkearSiEsValorPorDefectoalIniciar && !value.isInitialState)
				{
					_ = value.isInitialState;
					Debug.LogError("Alterador de nombre: " + value.nombre + ". no esta en su default state al iniciar.", this);
				}
			}
		}

		public void SetDefaultValoresToCurrentMap()
		{
			if (mapaDeValores == null)
			{
				throw new ArgumentNullException("m_mapaDeValores", "m_mapaDeValores null reference.");
			}
			IReadOnlyList<ModificadoresDeAlterador> readOnlyList = mapaDeValores.ObtenerAlteradorModificadores();
			foreach (ModificadoresDeAlterador item in readOnlyList)
			{
				if (m_dicc.TryGetValue(item.alteradorName, out var value))
				{
					item.TryApply(value, m_mapaDeValoresUsando, ignorarModificacion: true);
				}
			}
			mapaDeValores.ReemplazarAlteradorModificadores(readOnlyList);
		}

		public override void Save()
		{
			Save(mapaDeValores);
		}

		public virtual void Save(T_Mapa mapaAModificar)
		{
			if (mapaAModificar == null)
			{
				throw new ArgumentNullException("mapaDeValores", "mapaDeValores null reference.");
			}
			mapaAModificar.GenerarValores(this);
			IReadOnlyList<ModificadoresDeAlterador> readOnlyList = mapaAModificar.ObtenerAlteradorModificadores();
			AlteradoresAdmin.ActualizarValoresDeAlteradorModificadores(readOnlyList, m_dicc);
			mapaAModificar.ReemplazarAlteradorModificadores(readOnlyList);
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Reset Alteradores Valores (No modifica mapa)",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			ResetValores();
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Load Defaults a mapa (NO añade nuevos alteradores a mapa)",
				confirmar = true,
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			SetDefaultValoresToCurrentMap();
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Save Current Map (añade nuevos alteradores a mapa)",
				confirmar = true,
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
			Save();
		}

		protected override CustomMonobehaviourBotonConfig Boton5()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Save Alteradores To File",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar5()
		{
			base.OnAplicar5();
		}

		protected abstract void SaveMapToFile();

		protected override void OnAplicar()
		{
			UpdateValoresWithMap();
		}
	}
}
