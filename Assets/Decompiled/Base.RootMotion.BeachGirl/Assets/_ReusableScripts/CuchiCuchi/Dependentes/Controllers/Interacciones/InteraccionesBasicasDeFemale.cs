using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public sealed class InteraccionesBasicasDeFemale : CustomUpdatedMonobehaviourBase, IInteraccionesDeCharacterFemenino, IInteraccionesDeCharacter<InteraccionDeCharacterFemenino>, IInteraccionesDeCharacter, IComponentAwakeable
	{
		[Serializable]
		public sealed class InteraccionesParGenerica : InteraccionDeCharacterFemenino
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
		public sealed class InteraccionesParSegundaria : InteraccionDeCharacterFemenino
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
		public sealed class InteraccionesParPrimaria : InteraccionDeCharacterFemenino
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

		[SerializeField]
		[CoolArrayItem]
		private List<Transform> m_rootsDeInteracionesPorLayer = new List<Transform>();

		[Header("Interacciones Estaticas")]
		[CoolArrayItem]
		[SerializeField]
		private List<InteraccionesParPrimaria> m_ListaDePrimarias = new List<InteraccionesParPrimaria>();

		[CoolArrayItem]
		[SerializeField]
		private List<InteraccionesParSegundaria> m_ListaDeSegundarias = new List<InteraccionesParSegundaria>();

		[Header("Read Only")]
		[ReadOnlyUI]
		[CoolArrayItem(removable = false, reorderable = false)]
		[SerializeField]
		private List<InteraccionDeCharacterFemenino> m_AddedPrimarias = new List<InteraccionDeCharacterFemenino>();

		[ReadOnlyUI]
		[CoolArrayItem(removable = false, reorderable = false)]
		[SerializeField]
		private List<InteraccionDeCharacterFemenino> m_AddedSegundarias = new List<InteraccionDeCharacterFemenino>();

		[ReadOnlyUI]
		[CoolArrayItem(removable = false, reorderable = false)]
		[SerializeField]
		private List<InteraccionDeCharacterFemenino> m_AddedTerciarias = new List<InteraccionDeCharacterFemenino>();

		[ReadOnlyUI]
		[CoolArrayItem(removable = false, reorderable = false)]
		[SerializeField]
		private List<InteraccionDeCharacterFemenino> m_AddedCuaternarias = new List<InteraccionDeCharacterFemenino>();

		private List<InteraccionDeCharacterFemenino> m_interaccionesDeFemale;

		private Dictionary<int, InteraccionDeCharacterFemenino> m_InteraccionEnID;

		private Dictionary<Interaccion, InteraccionDeCharacter> m_InteraccionDecharacterDeInteraccion;

		private Dictionary<int, List<InteraccionDeCharacterFemenino>> m_interaccionesDeLayer;

		private Dictionary<int, Dictionary<int, InteraccionDeCharacterFemenino>> m_interaccionesDiccDeLayer;

		private AnimController m_poseController;

		private ICharacter m_character;

		private IIKUpdater m_updater;

		public IReadOnlyList<InteraccionDeCharacter> interaccionesBases => interacciones;

		public IReadOnlyList<InteraccionDeCharacterFemenino> interacciones => m_interaccionesDeFemale;

		public IReadOnlyList<InteraccionDeCharacterFemenino> interaccionesPrimarias => m_AddedPrimarias;

		public IReadOnlyList<InteraccionDeCharacterFemenino> interaccionesSegundarias => m_AddedSegundarias;

		public IReadOnlyList<InteraccionDeCharacter> interaccionesPrimariasBases => interaccionesPrimarias;

		public IReadOnlyList<InteraccionDeCharacter> interaccionesSegundariasBases => interaccionesSegundarias;

		public IReadOnlyDictionary<int, InteraccionDeCharacterFemenino> interaccionPrimariaDeID => m_interaccionesDiccDeLayer[0];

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
			m_poseController = this.GetComponentEnRoot<AnimController>();
			m_updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
			UpdateListas();
			foreach (InteraccionesParPrimaria listaDePrimaria in m_ListaDePrimarias)
			{
				((InteraccionAddingEvents)listaDePrimaria.instancia)?.AddedTo((IInteraccionesDeCharacter)this);
			}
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
			m_interaccionesDeFemale = new List<InteraccionDeCharacterFemenino>();
			m_InteraccionEnID = new Dictionary<int, InteraccionDeCharacterFemenino>();
			m_InteraccionDecharacterDeInteraccion = new Dictionary<Interaccion, InteraccionDeCharacter>();
			m_interaccionesDeLayer = new Dictionary<int, List<InteraccionDeCharacterFemenino>>();
			m_interaccionesDiccDeLayer = new Dictionary<int, Dictionary<int, InteraccionDeCharacterFemenino>>();
			for (int num = m_AddedPrimarias.Count - 1; num >= 0; num--)
			{
				if (m_AddedPrimarias[num] == null || m_AddedPrimarias[num].instancia == null || m_AddedPrimarias[num] is InteraccionesParPrimaria || m_AddedPrimarias[num] is InteraccionesParSegundaria)
				{
					m_AddedPrimarias.RemoveAt(num);
				}
			}
			for (int num2 = m_AddedSegundarias.Count - 1; num2 >= 0; num2--)
			{
				if (m_AddedSegundarias[num2] == null || m_AddedSegundarias[num2].instancia == null || m_AddedSegundarias[num2] is InteraccionesParPrimaria || m_AddedSegundarias[num2] is InteraccionesParSegundaria)
				{
					m_AddedSegundarias.RemoveAt(num2);
				}
			}
			foreach (InteraccionesParPrimaria listaDePrimaria in m_ListaDePrimarias)
			{
				if (listaDePrimaria.instancia == null)
				{
					throw new ArgumentNullException("item.instancia", "item.instancia null reference.");
				}
				try
				{
					m_AddedPrimarias.Add(listaDePrimaria);
				}
				catch (Exception)
				{
					throw;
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
			m_interaccionesDeLayer.Add(0, m_AddedPrimarias);
			m_interaccionesDeLayer.Add(1, m_AddedSegundarias);
			m_interaccionesDeLayer.Add(2, m_AddedTerciarias);
			m_interaccionesDeLayer.Add(3, m_AddedCuaternarias);
			m_interaccionesDiccDeLayer.Add(0, new Dictionary<int, InteraccionDeCharacterFemenino>());
			m_interaccionesDiccDeLayer.Add(1, new Dictionary<int, InteraccionDeCharacterFemenino>());
			m_interaccionesDiccDeLayer.Add(2, new Dictionary<int, InteraccionDeCharacterFemenino>());
			m_interaccionesDiccDeLayer.Add(3, new Dictionary<int, InteraccionDeCharacterFemenino>());
			foreach (InteraccionDeCharacterFemenino addedPrimaria in m_AddedPrimarias)
			{
				m_interaccionesDeFemale.Add(addedPrimaria);
				if (m_InteraccionEnID.ContainsKey(addedPrimaria.id))
				{
					Debug.LogWarning("interaccion: " + addedPrimaria.instancia.name + " con id: " + addedPrimaria.id + ", repetida.", addedPrimaria.instancia);
				}
				else
				{
					m_InteraccionEnID.Add(addedPrimaria.id, addedPrimaria);
					m_InteraccionDecharacterDeInteraccion.Add(addedPrimaria.instancia, addedPrimaria);
					addedPrimaria.instancia.comenzada += Interaccion_comenzada;
					addedPrimaria.instancia.terminada += Interaccion_terminada;
					m_interaccionesDiccDeLayer[0].Add(addedPrimaria.id, addedPrimaria);
				}
			}
			foreach (InteraccionDeCharacterFemenino addedSegundaria in m_AddedSegundarias)
			{
				m_interaccionesDeFemale.Add(addedSegundaria);
				if (m_InteraccionEnID.ContainsKey(addedSegundaria.id))
				{
					Debug.LogWarning("interaccion: " + addedSegundaria.instancia.name + " con id: " + addedSegundaria.id + ", repetida.", addedSegundaria.instancia);
				}
				else
				{
					m_InteraccionEnID.Add(addedSegundaria.id, addedSegundaria);
					m_InteraccionDecharacterDeInteraccion.Add(addedSegundaria.instancia, addedSegundaria);
					addedSegundaria.instancia.comenzada += Interaccion_comenzada;
					addedSegundaria.instancia.terminada += Interaccion_terminada;
					m_interaccionesDiccDeLayer[1].Add(addedSegundaria.id, addedSegundaria);
				}
			}
			foreach (InteraccionDeCharacterFemenino addedTerciaria in m_AddedTerciarias)
			{
				m_interaccionesDeFemale.Add(addedTerciaria);
				if (m_InteraccionEnID.ContainsKey(addedTerciaria.id))
				{
					Debug.LogWarning("interaccion: " + addedTerciaria.instancia.name + " con id: " + addedTerciaria.id + ", repetida.", addedTerciaria.instancia);
				}
				else
				{
					m_InteraccionEnID.Add(addedTerciaria.id, addedTerciaria);
					m_InteraccionDecharacterDeInteraccion.Add(addedTerciaria.instancia, addedTerciaria);
					addedTerciaria.instancia.comenzada += Interaccion_comenzada;
					addedTerciaria.instancia.terminada += Interaccion_terminada;
					m_interaccionesDiccDeLayer[2].Add(addedTerciaria.id, addedTerciaria);
				}
			}
			foreach (InteraccionDeCharacterFemenino addedCuaternaria in m_AddedCuaternarias)
			{
				m_interaccionesDeFemale.Add(addedCuaternaria);
				if (m_InteraccionEnID.ContainsKey(addedCuaternaria.id))
				{
					Debug.LogWarning("interaccion: " + addedCuaternaria.instancia.name + " con id: " + addedCuaternaria.id + ", repetida.", addedCuaternaria.instancia);
				}
				else
				{
					m_InteraccionEnID.Add(addedCuaternaria.id, addedCuaternaria);
					m_InteraccionDecharacterDeInteraccion.Add(addedCuaternaria.instancia, addedCuaternaria);
					addedCuaternaria.instancia.comenzada += Interaccion_comenzada;
					addedCuaternaria.instancia.terminada += Interaccion_terminada;
					m_interaccionesDiccDeLayer[3].Add(addedCuaternaria.id, addedCuaternaria);
				}
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			foreach (InteraccionDeCharacterFemenino item in m_interaccionesDeFemale)
			{
				InteraccionDeCharacterFemenino par = item;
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
			foreach (InteraccionDeCharacterFemenino item in m_interaccionesDeFemale)
			{
				Interaccion instancia = item.instancia;
				if (!(instancia == null))
				{
					instancia.comenzada -= Interaccion_comenzada;
					instancia.terminada -= Interaccion_terminada;
				}
			}
			foreach (InteraccionesParPrimaria listaDePrimaria in m_ListaDePrimarias)
			{
				InteraccionAddingEvents instancia2 = listaDePrimaria.instancia;
				if (instancia2 != null)
				{
					instancia2.RemovingFrom(this);
					instancia2.RemovedFrom(this);
				}
			}
			foreach (InteraccionesParSegundaria listaDeSegundaria in m_ListaDeSegundarias)
			{
				InteraccionAddingEvents instancia3 = listaDeSegundaria.instancia;
				if (instancia3 != null)
				{
					instancia3.RemovingFrom(this);
					instancia3.RemovedFrom(this);
				}
			}
		}

		public bool TryAddInteraction(int id, Interaccion interaccion)
		{
			return TryAddInteraction(id, interaccion, TipoDePose.None);
		}

		public bool TryAddInteraction(int id, Interaccion interaccion, TipoDePose invalidas)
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
				Dictionary<int, InteraccionDeCharacterFemenino> interaccionEnID = m_InteraccionEnID;
				if (interaccionEnID.ContainsKey(id))
				{
					if (Application.isEditor || Debug.isDebugBuild)
					{
						Debug.LogWarning("Tratando de añadir interaccion: " + interaccion.name + " con id: " + id + ", repetida.", interaccion);
					}
					return false;
				}
				List<InteraccionDeCharacterFemenino> list;
				if (m_interaccionesDeLayer.ContainsKey(interactionLayer))
				{
					list = m_interaccionesDeLayer[interactionLayer];
				}
				else
				{
					list = new List<InteraccionDeCharacterFemenino>();
					m_interaccionesDeLayer.Add(interactionLayer, list);
				}
				InteraccionesParGenerica interaccionesParGenerica = new InteraccionesParGenerica();
				interaccionesParGenerica.id = id;
				interaccionesParGenerica.layer = interactionLayer;
				interaccionesParGenerica.instancia = interaccion;
				interaccionesParGenerica.posesNoValidas = invalidas;
				interaccionesParGenerica.setInitial = false;
				list.Add(interaccionesParGenerica);
				interaccionEnID.Add(id, interaccionesParGenerica);
				m_InteraccionDecharacterDeInteraccion.Add(interaccion, interaccionesParGenerica);
				if (m_interaccionesDiccDeLayer.ContainsKey(interactionLayer))
				{
					m_interaccionesDiccDeLayer[interactionLayer].Add(id, interaccionesParGenerica);
				}
				else
				{
					m_interaccionesDiccDeLayer.Add(interactionLayer, new Dictionary<int, InteraccionDeCharacterFemenino> { { id, interaccionesParGenerica } });
				}
				m_interaccionesDeFemale.Add(interaccionesParGenerica);
				interaccion.comenzada += Interaccion_comenzada;
				interaccion.terminada += Interaccion_terminada;
				((InteraccionAddingEvents)interaccion).AddedTo((IInteraccionesDeCharacter)this);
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
		}

		public bool TryRemoveInteraction(int id)
		{
			try
			{
				Dictionary<int, InteraccionDeCharacterFemenino> interaccionEnID = m_InteraccionEnID;
				if ((Application.isEditor || Debug.isDebugBuild) && interaccionEnID.ContainsKey(id) && EstaEjecutandose(id))
				{
					Debug.LogWarning("Se esta intando remover una interaccion primaria de id: " + id + ", al esta estarse ejecutando , talvez se generen problemas.");
				}
				bool flag;
				if (interaccionEnID.TryGetValue(id, out var value))
				{
					flag = true;
					interaccionEnID.Remove(id);
				}
				else
				{
					flag = false;
				}
				if (flag)
				{
					List<InteraccionDeCharacterFemenino> list = m_interaccionesDeLayer[value.layer];
					for (int num = list.Count - 1; num >= 0; num--)
					{
						InteraccionDeCharacterFemenino interaccionDeCharacterFemenino = list[num];
						if (interaccionDeCharacterFemenino.id == id)
						{
							((InteraccionAddingEvents)interaccionDeCharacterFemenino.instancia)?.RemovingFrom((IInteraccionesDeCharacter)this);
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
				for (int num2 = m_interaccionesDeFemale.Count - 1; num2 >= 0; num2--)
				{
					if (m_interaccionesDeFemale[num2].id == id)
					{
						m_interaccionesDeFemale.RemoveAt(num2);
					}
				}
				if (flag)
				{
					List<InteraccionDeCharacterFemenino> list2 = m_interaccionesDeLayer[value.layer];
					m_interaccionesDiccDeLayer[value.layer].Remove(id);
					for (int num3 = list2.Count - 1; num3 >= 0; num3--)
					{
						InteraccionDeCharacterFemenino interaccionDeCharacterFemenino2 = list2[num3];
						if (interaccionDeCharacterFemenino2.id == id)
						{
							list2.RemoveAt(num3);
							((InteraccionAddingEvents)interaccionDeCharacterFemenino2.instancia)?.RemovedFrom((IInteraccionesDeCharacter)this);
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
				if (!m_InteraccionEnID.TryGetValue(id, out var value))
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
				List<InteraccionDeCharacterFemenino> list = m_interaccionesDeLayer[0];
				for (int i = 0; i < list.Count; i++)
				{
					InteraccionDeCharacterFemenino interaccionDeCharacterFemenino = list[i];
					if (interaccionDeCharacterFemenino.instancia.ejecutandose)
					{
						return interaccionDeCharacterFemenino;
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
				List<InteraccionDeCharacterFemenino> list = m_interaccionesDeLayer[0];
				for (int i = 0; i < readOnlyList.Count; i++)
				{
					int num = m_updater.IDDeIK(readOnlyList[i]);
					for (int j = 0; j < list.Count; j++)
					{
						InteraccionDeCharacterFemenino interaccionDeCharacterFemenino = list[j];
						if (interaccionDeCharacterFemenino.instancia.ejecutandose && interaccionDeCharacterFemenino.instancia.lastInteractionSystemID == num)
						{
							result.Add(interaccionDeCharacterFemenino);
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
				List<InteraccionDeCharacterFemenino> list = m_interaccionesDeLayer[0];
				for (int i = 0; i < readOnlyList.Count; i++)
				{
					int num = m_updater.IDDeIK(readOnlyList[i]);
					for (int j = 0; j < list.Count; j++)
					{
						InteraccionDeCharacterFemenino interaccionDeCharacterFemenino = list[j];
						if (interaccionDeCharacterFemenino.instancia.ejecutandose && interaccionDeCharacterFemenino.instancia.lastInteractionSystemID == num)
						{
							return interaccionDeCharacterFemenino;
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
			if (!(interaccionPar is InteraccionDeCharacterFemenino interaccionPar2))
			{
				return false;
			}
			return EsValidaParaCurrentAnimController(interaccionPar2);
		}

		public bool EsValidaParaCurrentAnimController(InteraccionDeCharacterFemenino interaccionPar)
		{
			int currentPose = (int)m_poseController.currentPose;
			return !((int)interaccionPar.posesNoValidas).HasFlag(currentPose);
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
			InteraccionDeCharacterFemenino interaccionDeCharacter;
			bool result = TryObtenerSiEsValida(id, out interaccionDeCharacter);
			if (interaccionDeCharacter != null)
			{
				interaccion = interaccionDeCharacter.instancia;
			}
			return result;
		}

		public bool TryObtenerSiEsValida(int id, out InteraccionDeCharacterFemenino interaccionDeCharacter)
		{
			try
			{
				interaccionDeCharacter = null;
				if (!m_InteraccionEnID.TryGetValue(id, out var value))
				{
					return false;
				}
				if (m_poseController == null)
				{
					interaccionDeCharacter = value;
					return true;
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
			if (!m_InteraccionEnID.TryGetValue(id, out var value))
			{
				return false;
			}
			if (m_poseController == null)
			{
				return true;
			}
			return EsValidaParaCurrentAnimController(value);
		}

		public InteraccionDeCharacter ObtenerBase(int id)
		{
			return Obtener(id);
		}

		public InteraccionDeCharacterFemenino Obtener(int id)
		{
			if (!m_InteraccionEnID.TryGetValue(id, out var value))
			{
				return null;
			}
			return value;
		}

		public bool Contiene(int id)
		{
			if (!m_InteraccionEnID.TryGetValue(id, out var value))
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

		public void GetEjecutandose(int layer, IList<InteraccionDeCharacter> ejecutandose)
		{
			if (!m_interaccionesDeLayer.TryGetValue(layer, out var value))
			{
				return;
			}
			for (int i = 0; i < value.Count; i++)
			{
				InteraccionDeCharacterFemenino interaccionDeCharacterFemenino = value[i];
				if (EstaEjecutandose(interaccionDeCharacterFemenino.id))
				{
					ejecutandose.Add(interaccionDeCharacterFemenino);
				}
			}
		}

		bool IComponentAwakeable.isAwaken => base.isAwaken;

		void IComponentAwakeable.ManualAwake()
		{
			ManualAwake();
		}
	}
}
