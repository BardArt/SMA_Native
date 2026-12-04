using System;
using System.Collections.Generic;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones.MaleInteractions
{
	public class InteraccionesBasicasDeMale : CustomMonobehaviour, IInteraccionesDeCharacterMale, IInteraccionesDeCharacter<InteraccionDeCharacter>, IInteraccionesDeCharacter, IComponentAwakeable
	{
		[Serializable]
		public sealed class InteraccionesParGenerica : InteraccionDeCharacter
		{
			[SerializeField]
			private int m_id;

			[SerializeField]
			private int m_layer;

			public override int id
			{
				get
				{
					return m_id;
				}
				set
				{
					m_id = value;
				}
			}

			public override int layer
			{
				get
				{
					return m_layer;
				}
				set
				{
					m_layer = value;
				}
			}
		}

		[Serializable]
		public sealed class InteraccionesParSegundaria : InteraccionDeCharacter
		{
			[Tooltip("ID")]
			[SerializeField]
			[EnumID(typeof(InteraccionSegundariaName))]
			private int @enum;

			public override int id
			{
				get
				{
					return ((InteraccionSegundariaName)@enum).GetInteractionID();
				}
				set
				{
					throw new NotSupportedException();
				}
			}

			public override int layer
			{
				get
				{
					return 1;
				}
				set
				{
					throw new NotSupportedException();
				}
			}
		}

		[Serializable]
		public sealed class InteraccionesParPrimaria : InteraccionDeCharacter
		{
			[Tooltip("ID")]
			[SerializeField]
			[EnumID(typeof(InteraccionPrimariaName))]
			private int @enum;

			public override int id
			{
				get
				{
					return ((InteraccionPrimariaName)@enum).GetInteractionID();
				}
				set
				{
					throw new NotSupportedException();
				}
			}

			public override int layer
			{
				get
				{
					return 0;
				}
				set
				{
					throw new NotSupportedException();
				}
			}
		}

		public enum InteraccionPrimariaName
		{
			None
		}

		public enum InteraccionSegundariaName
		{
			None,
			massage_R,
			finger_R,
			phone_Cam,
			camera,
			[Obsolete("", true)]
			pick_R,
			grab_R,
			LockShouldersAndBody
		}

		[SerializeField]
		[CoolArrayItem]
		private List<Transform> m_rootsDeInteracionesPorLayer = new List<Transform>();

		[Header("Interacciones Estaticas")]
		[SerializeField]
		private List<InteraccionesParSegundaria> m_ListaDeSegundarias = new List<InteraccionesParSegundaria>();

		[Header("Read Only")]
		[ReadOnlyUI]
		[CoolArrayItem(removable = false, reorderable = false)]
		[SerializeField]
		private List<InteraccionDeCharacter> m_AddedSegundarias = new List<InteraccionDeCharacter>();

		private List<InteraccionDeCharacter> m_interacciones;

		private Dictionary<int, InteraccionDeCharacter> m_InteraccionParEnID;

		private Dictionary<Interaccion, InteraccionDeCharacter> m_InteraccionDecharacterDeInteraccion;

		private Dictionary<int, List<InteraccionDeCharacter>> m_interaccionesDeLayer;

		private Dictionary<int, Dictionary<int, InteraccionDeCharacter>> m_interaccionesDiccDeLayer;

		private ICharacter m_character;

		private IIKUpdater m_updater;

		public IReadOnlyList<InteraccionDeCharacter> interacciones => m_interacciones;

		public IReadOnlyList<InteraccionDeCharacter> interaccionesBases => interacciones;

		public IReadOnlyList<InteraccionDeCharacter> interaccionesPrimarias => null;

		public IReadOnlyList<InteraccionDeCharacter> interaccionesPrimariasBases => interaccionesPrimarias;

		public IReadOnlyList<InteraccionDeCharacter> interaccionesSegundarias => m_ListaDeSegundarias;

		public IReadOnlyList<InteraccionDeCharacter> interaccionesSegundariasBases => interaccionesSegundarias;

		public IReadOnlyDictionary<int, List<InteraccionDeCharacter>> interaccionesDeLayer => m_interaccionesDeLayer;

		public ICharacter character
		{
			get
			{
				if (m_character == null)
				{
					m_character = GetComponentInParent<ICharacter>();
				}
				return m_character;
			}
		}

		public event Action<InteraccionDeCharacter> comenzada;

		public event Action<InteraccionDeCharacter> terminada;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			_ = character;
			m_updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
			UpdateListas();
			foreach (InteraccionesParSegundaria listaDeSegundaria in m_ListaDeSegundarias)
			{
				((InteraccionAddingEvents)listaDeSegundaria.instancia)?.AddedTo((IInteraccionesDeCharacter)this);
			}
			if (m_rootsDeInteracionesPorLayer.Count == 0)
			{
				throw new InvalidOperationException();
			}
		}

		public void UpdateListas()
		{
			m_interacciones = new List<InteraccionDeCharacter>();
			m_InteraccionParEnID = new Dictionary<int, InteraccionDeCharacter>();
			m_InteraccionDecharacterDeInteraccion = new Dictionary<Interaccion, InteraccionDeCharacter>();
			m_interaccionesDeLayer = new Dictionary<int, List<InteraccionDeCharacter>>();
			m_interaccionesDiccDeLayer = new Dictionary<int, Dictionary<int, InteraccionDeCharacter>>();
			for (int num = m_AddedSegundarias.Count - 1; num >= 0; num--)
			{
				if (m_AddedSegundarias[num] == null || m_AddedSegundarias[num].instancia == null || m_AddedSegundarias[num] is InteraccionesParPrimaria || m_AddedSegundarias[num] is InteraccionesParSegundaria)
				{
					m_AddedSegundarias.RemoveAt(num);
				}
			}
			foreach (InteraccionesParSegundaria listaDeSegundaria in m_ListaDeSegundarias)
			{
				if (listaDeSegundaria.instancia == null)
				{
					throw new ArgumentNullException("item.instancia", "item.instancia null reference.");
				}
				try
				{
					m_AddedSegundarias.Add(listaDeSegundaria);
				}
				catch (Exception)
				{
					throw;
				}
			}
			m_interaccionesDeLayer.Add(1, m_AddedSegundarias);
			m_interaccionesDiccDeLayer.Add(0, new Dictionary<int, InteraccionDeCharacter>());
			m_interaccionesDiccDeLayer.Add(1, new Dictionary<int, InteraccionDeCharacter>());
			foreach (InteraccionDeCharacter addedSegundaria in m_AddedSegundarias)
			{
				m_interacciones.Add(addedSegundaria);
				if (m_InteraccionParEnID.ContainsKey(addedSegundaria.id))
				{
					Debug.LogWarning("interaccion: " + addedSegundaria.instancia.name + " con id: " + addedSegundaria.id + ", repetida.", addedSegundaria.instancia);
				}
				else
				{
					m_InteraccionParEnID.Add(addedSegundaria.id, addedSegundaria);
					m_InteraccionDecharacterDeInteraccion.Add(addedSegundaria.instancia, addedSegundaria);
					addedSegundaria.instancia.comenzada += Interaccion_comenzada;
					addedSegundaria.instancia.terminada += Interaccion_terminada;
					m_interaccionesDiccDeLayer[1].Add(addedSegundaria.id, addedSegundaria);
				}
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			foreach (InteraccionDeCharacter interaccione in m_interacciones)
			{
				InteraccionDeCharacter par = interaccione;
				if (par != null && par.setInitial)
				{
					GlobalUpdater.instancia.Invokar(delegate
					{
						par.instancia.Ejecutar(1, -1f, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
					}, 2f);
				}
			}
		}

		public Transform GetRootDeLayer(int layer)
		{
			try
			{
				return m_rootsDeInteracionesPorLayer[layer];
			}
			catch (Exception innerException)
			{
				throw new IndexOutOfRangeException("Layer: " + layer + " no existe en interacciones de: " + m_character.nombreCompleto, innerException);
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			foreach (InteraccionDeCharacter interaccione in m_interacciones)
			{
				Interaccion instancia = interaccione.instancia;
				if (!(instancia == null))
				{
					instancia.comenzada -= Interaccion_comenzada;
					instancia.terminada -= Interaccion_terminada;
				}
			}
			foreach (InteraccionesParSegundaria listaDeSegundaria in m_ListaDeSegundarias)
			{
				InteraccionAddingEvents instancia2 = listaDeSegundaria.instancia;
				if (instancia2 != null)
				{
					instancia2.RemovingFrom(this);
					instancia2.RemovedFrom(this);
				}
			}
		}

		public bool TryAddInteraction(int id, Interaccion interaccion)
		{
			try
			{
				if (interaccion == null)
				{
					if (Application.isEditor || Debug.isDebugBuild)
					{
						Debug.LogWarning("Tratando de añadir una interaccion nulla a: " + m_character.nombreCompleto, this);
					}
					return false;
				}
				int interactionLayer = interaccion.interactionLayer;
				if (m_InteraccionParEnID.ContainsKey(id))
				{
					if (Application.isEditor || Debug.isDebugBuild)
					{
						Debug.LogWarning("Tratando de añadir interaccion: " + interaccion.name + " con id: " + id + ", repetida.", interaccion);
					}
					return false;
				}
				List<InteraccionDeCharacter> list;
				if (m_interaccionesDeLayer.ContainsKey(interactionLayer))
				{
					list = m_interaccionesDeLayer[interactionLayer];
				}
				else
				{
					list = new List<InteraccionDeCharacter>();
					m_interaccionesDeLayer.Add(interactionLayer, list);
				}
				InteraccionesParGenerica interaccionesParGenerica = new InteraccionesParGenerica();
				interaccionesParGenerica.id = id;
				interaccionesParGenerica.layer = interactionLayer;
				interaccionesParGenerica.instancia = interaccion;
				interaccionesParGenerica.setInitial = false;
				list.Add(interaccionesParGenerica);
				m_InteraccionParEnID.Add(id, interaccionesParGenerica);
				m_InteraccionDecharacterDeInteraccion.Add(interaccion, interaccionesParGenerica);
				m_interacciones.Add(interaccionesParGenerica);
				if (m_interaccionesDiccDeLayer.ContainsKey(interactionLayer))
				{
					m_interaccionesDiccDeLayer[interactionLayer].Add(id, interaccionesParGenerica);
				}
				else
				{
					m_interaccionesDiccDeLayer.Add(interactionLayer, new Dictionary<int, InteraccionDeCharacter> { { id, interaccionesParGenerica } });
				}
				((InteraccionAddingEvents)interaccion).AddedTo((IInteraccionesDeCharacter)this);
				interaccion.comenzada += Interaccion_comenzada;
				interaccion.terminada += Interaccion_terminada;
				return true;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex, this);
				throw ex;
			}
		}

		private void Interaccion_comenzada(Interaccion obj)
		{
			if (m_InteraccionDecharacterDeInteraccion.TryGetValue(obj, out var value))
			{
				this.comenzada?.Invoke(value);
			}
			else
			{
				Debug.LogError("Inter No Existia en Character: " + character.nombreCompleto + " inter name: " + obj.name, obj);
			}
		}

		private void Interaccion_terminada(Interaccion obj)
		{
			if (m_InteraccionDecharacterDeInteraccion.TryGetValue(obj, out var value))
			{
				this.terminada?.Invoke(value);
			}
			else
			{
				Debug.LogError("Inter No Existia en Character: " + character.nombreCompleto + " inter name: " + obj.name, obj);
			}
		}

		public bool TryRemoveInteraction(int id)
		{
			try
			{
				if ((Application.isEditor || Debug.isDebugBuild) && m_InteraccionParEnID.ContainsKey(id) && EstaEjecutandose(id))
				{
					Debug.LogWarning("Se esta intando remover una interaccion primaria de id: " + id + ", al esta estarse ejecutando , talvez se generen problemas.");
				}
				bool flag;
				if (m_InteraccionParEnID.TryGetValue(id, out var value))
				{
					flag = true;
					m_InteraccionParEnID.Remove(id);
				}
				else
				{
					flag = false;
				}
				if (flag)
				{
					List<InteraccionDeCharacter> list = m_interaccionesDeLayer[value.layer];
					for (int num = list.Count - 1; num >= 0; num--)
					{
						InteraccionDeCharacter interaccionDeCharacter = list[num];
						if (interaccionDeCharacter.id == id)
						{
							((InteraccionAddingEvents)interaccionDeCharacter.instancia)?.RemovingFrom((IInteraccionesDeCharacter)this);
						}
					}
				}
				if (m_interaccionesDiccDeLayer.TryGetValue(value.layer, out var value2))
				{
					flag = true;
					value2.Remove(id);
				}
				else
				{
					flag = flag;
				}
				if ((object)value?.instancia != null)
				{
					m_InteraccionDecharacterDeInteraccion.Remove(value.instancia);
				}
				for (int num2 = m_interacciones.Count - 1; num2 >= 0; num2--)
				{
					if (m_interacciones[num2].id == id)
					{
						m_interacciones.RemoveAt(num2);
					}
				}
				if (flag)
				{
					List<InteraccionDeCharacter> list2 = m_interaccionesDeLayer[value.layer];
					m_interaccionesDiccDeLayer[value.layer].Remove(id);
					for (int num3 = list2.Count - 1; num3 >= 0; num3--)
					{
						InteraccionDeCharacter interaccionDeCharacter2 = list2[num3];
						if (interaccionDeCharacter2.id == id)
						{
							list2.RemoveAt(num3);
							((InteraccionAddingEvents)interaccionDeCharacter2.instancia)?.RemovedFrom((IInteraccionesDeCharacter)this);
							interaccionDeCharacter2.instancia.comenzada -= Interaccion_comenzada;
							interaccionDeCharacter2.instancia.terminada -= Interaccion_terminada;
						}
					}
				}
				return flag;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex, this);
				throw ex;
			}
		}

		public void GetEjecutandose(int layer, IList<InteraccionDeCharacter> ejecutandose)
		{
			if (!m_interaccionesDeLayer.TryGetValue(layer, out var value))
			{
				return;
			}
			for (int i = 0; i < value.Count; i++)
			{
				InteraccionDeCharacter interaccionDeCharacter = value[i];
				if (EstaEjecutandose(interaccionDeCharacter.id))
				{
					ejecutandose.Add(interaccionDeCharacter);
				}
			}
		}

		public bool Ejecutandose(InteraccionPrimariaName @enum, out Interaccion ejecutandose)
		{
			return EstaEjecutandose(@enum.GetInteractionID(), out ejecutandose);
		}

		public bool Ejecutandose(InteraccionSegundariaName @enum, out Interaccion ejecutandose)
		{
			return EstaEjecutandose(@enum.GetInteractionID(), out ejecutandose);
		}

		public bool EstaEjecutandose(InteraccionPrimariaName @enum)
		{
			Interaccion ejecutandose;
			return Ejecutandose(@enum, out ejecutandose);
		}

		public bool EstaEjecutandose(InteraccionSegundariaName @enum)
		{
			Interaccion ejecutandose;
			return Ejecutandose(@enum, out ejecutandose);
		}

		public bool EstaEjecutandose(int id)
		{
			Interaccion ejecutandose;
			return EstaEjecutandose(id, out ejecutandose);
		}

		public bool EstaEjecutandose(int id, out Interaccion ejecutandose)
		{
			try
			{
				ejecutandose = null;
				if (!m_InteraccionParEnID.TryGetValue(id, out var value))
				{
					return false;
				}
				ejecutandose = value.instancia;
				return ejecutandose.algunaEstaEjecutandose;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex, this);
				throw ex;
			}
		}

		[Obsolete("Ya es compatible con varias primarias ejecutandose al tiempo", true)]
		public InteraccionDeCharacter ObtenerEjecutandosePrimaria()
		{
			try
			{
				if (!m_interaccionesDeLayer.ContainsKey(0))
				{
					return null;
				}
				List<InteraccionDeCharacter> list = m_interaccionesDeLayer[0];
				for (int i = 0; i < list.Count; i++)
				{
					InteraccionDeCharacter interaccionDeCharacter = list[i];
					if (interaccionDeCharacter.instancia.ejecutandose)
					{
						return interaccionDeCharacter;
					}
				}
				return null;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex, this);
				throw ex;
			}
		}

		public void ObtenerEjecutandosePrimaria(IList<InteraccionDeCharacter> result)
		{
			try
			{
				if (!m_interaccionesDeLayer.ContainsKey(0))
				{
					return;
				}
				IReadOnlyList<Component> readOnlyList = m_updater.SortedIKsDeLayer(0);
				List<InteraccionDeCharacter> list = m_interaccionesDeLayer[0];
				for (int i = 0; i < readOnlyList.Count; i++)
				{
					int num = m_updater.IDDeIK(readOnlyList[i]);
					for (int j = 0; j < list.Count; j++)
					{
						InteraccionDeCharacter interaccionDeCharacter = list[j];
						if (interaccionDeCharacter.instancia.ejecutandose && interaccionDeCharacter.instancia.lastInteractionSystemID == num)
						{
							result.Add(interaccionDeCharacter);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex, this);
				throw ex;
			}
		}

		public InteraccionDeCharacter ObtenerFirstEjecutandosePrimaria()
		{
			try
			{
				if (!m_interaccionesDeLayer.ContainsKey(0))
				{
					return null;
				}
				IReadOnlyList<Component> readOnlyList = m_updater.SortedIKsDeLayer(0);
				List<InteraccionDeCharacter> list = m_interaccionesDeLayer[0];
				for (int i = 0; i < readOnlyList.Count; i++)
				{
					int num = m_updater.IDDeIK(readOnlyList[i]);
					for (int j = 0; j < list.Count; j++)
					{
						InteraccionDeCharacter interaccionDeCharacter = list[j];
						if (interaccionDeCharacter.instancia.ejecutandose && interaccionDeCharacter.instancia.lastInteractionSystemID == num)
						{
							return interaccionDeCharacter;
						}
					}
				}
				return null;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex, this);
				throw ex;
			}
		}

		public bool EsValidaParaCurrentAnimControllerBase(InteraccionDeCharacter interaccionPar)
		{
			return true;
		}

		public bool EsValidaParaCurrentAnimController(InteraccionDeCharacter interaccionPar)
		{
			return true;
		}

		public bool TryObtenerSiEsValida(InteraccionPrimariaName @enum, out Interaccion interaccion)
		{
			return TryObtenerSiEsValida(@enum.GetInteractionID(), out interaccion);
		}

		public bool TryObtenerSiEsValida(InteraccionSegundariaName @enum, out Interaccion interaccion)
		{
			return TryObtenerSiEsValida(@enum.GetInteractionID(), out interaccion);
		}

		public bool TryObtenerSiEsValida(int id, out Interaccion interaccion)
		{
			interaccion = null;
			InteraccionDeCharacter interaccionDeCharacter;
			bool result = TryObtenerSiEsValida(id, out interaccionDeCharacter);
			if (interaccionDeCharacter != null)
			{
				interaccion = interaccionDeCharacter.instancia;
			}
			return result;
		}

		public bool TryObtenerSiEsValida(int id, out InteraccionDeCharacter interaccionDeCharacter)
		{
			try
			{
				interaccionDeCharacter = null;
				if (!m_InteraccionParEnID.TryGetValue(id, out var value))
				{
					return false;
				}
				interaccionDeCharacter = value;
				return EsValidaParaCurrentAnimController(value);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex, this);
				throw ex;
			}
		}

		public bool ContieneAndIsValido(int id)
		{
			if (!m_InteraccionParEnID.TryGetValue(id, out var value))
			{
				return false;
			}
			return EsValidaParaCurrentAnimController(value);
		}

		public InteraccionDeCharacter ObtenerBase(int id)
		{
			return Obtener(id);
		}

		public InteraccionDeCharacter Obtener(InteraccionSegundariaName @enum)
		{
			return Obtener(@enum.GetInteractionID());
		}

		public InteraccionDeCharacter Obtener(int id)
		{
			if (!m_InteraccionParEnID.TryGetValue(id, out var value))
			{
				return null;
			}
			return value;
		}

		public bool Contiene(int id)
		{
			if (!m_InteraccionParEnID.TryGetValue(id, out var value))
			{
				return false;
			}
			if (value.instancia.owner != this)
			{
				UnityEngine.Object obj = value.instancia.owner as UnityEngine.Object;
				Debug.LogError("Interaccion de id: " + id + " estaba añadida pero el owner no era " + base.name + " si no " + (obj ? obj.name : "NULL", this).ToString());
				TryRemoveInteraction(id);
				return false;
			}
			return true;
		}

		bool IComponentAwakeable.isAwaken => base.isAwaken;

		void IComponentAwakeable.ManualAwake()
		{
			ManualAwake();
		}
	}
}
