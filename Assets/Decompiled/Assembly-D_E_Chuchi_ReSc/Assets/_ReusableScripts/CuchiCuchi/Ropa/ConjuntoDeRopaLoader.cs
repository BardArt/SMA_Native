using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Clases;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Globales;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	[RequireComponent(typeof(PiezasDeRopaLoader))]
	public sealed class ConjuntoDeRopaLoader : AplicableBehaviour, IAnusBlocker, IVagBlocker, IBocaBlocker, IPenisBlocker, IRopaManager, IComponentStartable, IRopaLoaderFrameData
	{
		[ReadOnlyUI]
		[SerializeField]
		private bool m_isLoadingConjunto;

		[SerializeReference]
		private List<IConjuntoDeRopa> m_conjuntosToLoad;

		[NonSerialized]
		private IConjuntoDeRopa m_current;

		[SerializeReference]
		private ModificadorDeBool m_isLoaded;

		private Character m_character;

		[Header("pieza id o conjunto id")]
		public string flagPiezaId;

		[ReadOnlyUI]
		[SerializeField]
		private List<SiendoDesvestidoFrameData> m_removidosEnFrame = new List<SiendoDesvestidoFrameData>();

		private PiezasDeRopaLoader m_piezasLoader;

		public bool isLoadingConjunto => m_isLoadingConjunto;

		public IRopaManager manager => this;

		public override int updateEvent1Index => 69;

		public string FlagPiezaID
		{
			get
			{
				return flagPiezaId;
			}
			set
			{
				flagPiezaId = value;
			}
		}

		[Obsolete("Se unificaron los mapas", true)]
		public RopaTipoDeSingleton ropaTipoDeSingleton => m_piezasLoader.ropaTipoDeSingleton;

		public IConjuntoDeRopa conjuntoToLoad
		{
			get
			{
				return m_conjuntosToLoad.FirstOrDefault();
			}
			set
			{
				m_conjuntosToLoad.Add(value);
			}
		}

		public IConjuntoDeRopa loadedConjunto => m_current;

		public Character character
		{
			get
			{
				if (m_character == null)
				{
					m_character = GetComponentInParent<Character>();
				}
				return m_character;
			}
		}

		public IReadOnlyList<PiezaDeRopaBase> piezasPuestas => m_piezasLoader.piezasPuestas;

		public IReadOnlyDictionary<string, PiezaDeRopaBase> piezasPuestasPorId => m_piezasLoader.piezasPuestasPorId;

		public RopaCubre cubriendoFlags => m_piezasLoader.cubriendoFlags;

		public IReadOnlyList<SiendoDesvestidoFrameData> enRemoverFrame => m_removidosEnFrame;

		public PiezasDeRopaLoader piezasLoader => m_piezasLoader;

		bool IAnusBlocker.blocked => ((int)m_piezasLoader.cubriendoFlags).HasFlag(32);

		bool IVagBlocker.blocked => ((int)m_piezasLoader.cubriendoFlags).HasFlag(8);

		bool IBocaBlocker.blocked => ((int)m_piezasLoader.cubriendoFlags).HasFlag(1024);

		bool IPenisBlocker.blocked => ((int)m_piezasLoader.cubriendoFlags).HasFlag(2048);

		public sealed override string aplicarButtonString => "Cargar Conjunto";

		public event OnRopaManagerChangedHandler changed;

		public event Action<IRopaManager> conjuntoLoaded;

		public event Action<ConjuntoDeRopaLoader> cleaningFrameData;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_piezasLoader = GetComponent<PiezasDeRopaLoader>();
			if (m_piezasLoader == null)
			{
				throw new ArgumentNullException("m_piezasLoader", "m_piezasLoader null reference.");
			}
			if (character == null)
			{
				throw new ArgumentNullException("character", "character null reference.");
			}
			SetYieldStart();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_piezasLoader.changed += M_piezasLoader_changed;
			m_isLoaded = character.isLoadedAND.ObtenerModificadorNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_piezasLoader != null)
			{
				m_piezasLoader.changed -= M_piezasLoader_changed;
			}
			m_isLoaded?.TryRemoverDeOwner();
			m_isLoaded = null;
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			m_isLoaded.valor.valor = false;
			yield return AsyncSingleton<RopaParaAvatarUnificado>.TryIniciar();
			yield return AsyncSingleton<MaterialesParaRopa>.TryIniciar();
			yield return StartCoroutine(LoadConjunto());
			Singleton<ConfiguracionGeneralDeGamePlay>.instance.changed += Instance_changed;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (Singleton<ConfiguracionGeneralDeGamePlay>.IsInScene)
			{
				Singleton<ConfiguracionGeneralDeGamePlay>.instance.changed += Instance_changed;
			}
		}

		private void Instance_changed(ConfiguracionGeneralDeGamePlay obj)
		{
			IConjuntoDeRopa conjuntoDeRopa = conjuntoToLoad;
			if (conjuntoDeRopa == null || conjuntoDeRopa.piezas.Count == 0)
			{
				return;
			}
			List<Material> list = new List<Material>();
			foreach (Pieza pieza in conjuntoDeRopa.piezas)
			{
				PiezaDeRopaBase piezaDeRopaBase = m_piezasLoader.ObtenerPieza(pieza.ropaIDString);
				if (piezaDeRopaBase == null)
				{
					continue;
				}
				try
				{
					piezaDeRopaBase.skinnedMeshRenderer.GetSharedMaterials(list);
					foreach (SlotDeMaterialDeRopa materiale in pieza.materiales)
					{
						MaterialParaRopaData materialParaRopaData = AsyncSingleton<MaterialesParaRopa>.instance.ObtenerData(materiale.materialIDString);
						if (materialParaRopaData != null && materialParaRopaData.puedeTenerCustomColor && list.ContieneIndex(materiale.materialSlot))
						{
							Material material = list[materiale.materialSlot];
							Color color = material.GetColor(PiezasDeRopaLoader._BaseColorID);
							switch (piezaDeRopaBase.dataDeRopa.layer)
							{
							case RopaLayer.debajoDeRopaInterior:
							case RopaLayer.ropaInterior:
								color = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.underwearHueConstraint.Apply(color);
								break;
							case RopaLayer.debajoDeRopa:
							case RopaLayer.ropa:
							case RopaLayer.debajoDeAccesorios:
							case RopaLayer.debajoDeAbrigo:
							case RopaLayer.abrigo:
								color = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.clothingHueConstraint.Apply(color);
								break;
							default:
								throw new ArgumentOutOfRangeException(piezaDeRopaBase.dataDeRopa.layer.ToString());
							case RopaLayer.accesorios:
								break;
							}
							material.SetColor(PiezasDeRopaLoader._BaseColorID, color);
						}
					}
				}
				finally
				{
					list.Clear();
				}
			}
		}

		public override void OnUpdateEvent1()
		{
			this.cleaningFrameData?.Invoke(this);
			m_removidosEnFrame.Clear();
		}

		public T GenerarConjuntoDePiezasConEstadoActual<T>() where T : IConjuntoDeRopaMutable, new()
		{
			T result = new T();
			if (result.piezas == null)
			{
				List<Pieza> piezas = new List<Pieza>();
				result.piezas = piezas;
			}
			if (m_piezasLoader?.piezasPuestas == null)
			{
				return result;
			}
			foreach (PiezaDeRopaBase piezasPuesta in m_piezasLoader.piezasPuestas)
			{
				if (string.IsNullOrWhiteSpace(piezasPuesta?.dataDeRopa?.stringId))
				{
					continue;
				}
				string stringId = piezasPuesta.dataDeRopa.stringId;
				if (m_piezasLoader.Usando(stringId, ignorarOcultas: true))
				{
					Pieza pieza = new Pieza();
					pieza.ropaIDString = stringId;
					pieza.materiales = piezasPuesta.materialesData.Select((SlotDeMaterialDeRopa d) => d.Clone()).ToList();
					result.piezas.Add(pieza);
				}
			}
			return result;
		}

		public void ObtenerPiezasIDs(ICollection<string> resultado, bool ignorarOcultas)
		{
			m_piezasLoader.ObtenerPiezasIDs(resultado, ignorarOcultas);
		}

		public bool Usando(string PiezaID, bool ignorarOcultas)
		{
			return m_piezasLoader.Usando(PiezaID, ignorarOcultas);
		}

		public int CantidadPiezasCubriendo(RopaCubre flags, bool ignorarOcultas, IList<string> IDsResultado = null)
		{
			return m_piezasLoader.CantidadPiezasCubriendo(flags, ignorarOcultas, IDsResultado);
		}

		public int CantidadPiezas(RopaLayer layer, bool ignorarOcultas, IList<string> IDsResultado = null)
		{
			return m_piezasLoader.CantidadPiezas(layer, ignorarOcultas, IDsResultado);
		}

		public int CantidadPiezas(RopaPosicion posicion, bool ignorarOcultas, IList<string> IDsResultado = null)
		{
			return m_piezasLoader.CantidadPiezas(posicion, ignorarOcultas, IDsResultado);
		}

		public RopaCubre CurrentPiezaCubreFlags(string ignorandoPiezaID, bool ignorarOcultas)
		{
			return m_piezasLoader.CurrentCubriendoFlagsIgnorandoOMenorPrioridad(ignorandoPiezaID, ignorarOcultas);
		}

		public RopaCubre CurrentPiezaCubreFlags(string ignorandoPiezaID, RopaCubre mask, bool ignorarOcultas)
		{
			return m_piezasLoader.SimularRemocionDePieza(ignorandoPiezaID, mask, ignorarOcultas);
		}

		public RopaCubre PiezaCubreFlags(string piezaID, bool ignorarSiEstaOculta)
		{
			return m_piezasLoader.PiezaCubreFlags(piezaID, ignorarSiEstaOculta);
		}

		[Obsolete("", true)]
		public IRopaParaAvatar ObtenerMapa()
		{
			return m_piezasLoader.ObtenerMapa();
		}

		public IEnumerator UpdateMaterialAsync(string pendaID, string newMaterialID, int materialSlot, Color color, Action<bool> output)
		{
			return m_piezasLoader.UpdateMaterialRutine(pendaID, newMaterialID, materialSlot, color, output);
		}

		public IEnumerator AddPiezaAsync<T_PiezaDeRopaAbstract>(Pieza piezaPrefab, Action<T_PiezaDeRopaAbstract> output, bool showLoadingScreen) where T_PiezaDeRopaAbstract : PiezaDeRopaBase
		{
			return m_piezasLoader.AddPiezaAsync(piezaPrefab, output, showLoadingScreen);
		}

		public IEnumerator AddPiezaAsync<T_PiezaDeRopaAbstract>(string ropaId, IReadOnlyList<SlotDeMaterialDeRopa> materiales, Action<T_PiezaDeRopaAbstract> output, bool showLoadingScreen) where T_PiezaDeRopaAbstract : PiezaDeRopaBase
		{
			return m_piezasLoader.AddPiezaAsync(ropaId, materiales, output, showLoadingScreen);
		}

		private IEnumerator AddPieza<T_PiezaDeRopaAbstract, T_PiezaDeRopa>(Action<T_PiezaDeRopaAbstract> output) where T_PiezaDeRopaAbstract : PiezaDeRopaBase
		{
			try
			{
				if (string.IsNullOrWhiteSpace(flagPiezaId))
				{
					Debug.LogWarning("no se puede añadir pieza de ropa con id zero");
					output(null);
				}
				yield return m_piezasLoader.AddPiezaAsync(flagPiezaId, null, output, showLoadingScreen: true);
			}
			finally
			{
				flagPiezaId = string.Empty;
			}
		}

		public bool RemovePieza(string ropaId, bool destroy, UnityEngine.Object by)
		{
			flagPiezaId = ropaId;
			return RemovePieza(destroy, by);
		}

		public bool OcultarPieza(string ropaId, bool ocultar, UnityEngine.Object by)
		{
			flagPiezaId = ropaId;
			return OcultarPieza(ocultar, by);
		}

		public bool OcultarPiezasCubriendo(RopaCubre flags, bool ocultar, UnityEngine.Object by = null)
		{
			bool result = false;
			for (int i = 0; i < piezasPuestas.Count; i++)
			{
				PiezaDeRopaBase piezaDeRopaBase = piezasPuestas[i];
				if (((int)piezaDeRopaBase.cubreFlags).IsAnyFlagSet((int)flags))
				{
					flagPiezaId = piezaDeRopaBase.dataDeRopa.stringId;
					if (OcultarPieza(ocultar, by))
					{
						result = true;
					}
				}
			}
			return result;
		}

		public bool OcultarPieza(bool ocultar, UnityEngine.Object by)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(flagPiezaId))
				{
					return false;
				}
				PiezaDeRopaBase paraCambiarEstado;
				bool num = m_piezasLoader.OcultarPieza(flagPiezaId, ocultar, out paraCambiarEstado);
				if (num && ocultar && by != null && SiendoDesvestidoFrameData.TryObtenerCharacter(by, out var result))
				{
					m_removidosEnFrame.Add(new SiendoDesvestidoFrameData(result, flagPiezaId, character, paraCambiarEstado, esParcial: false, SoloUnaVez: true));
				}
				return num;
			}
			finally
			{
				flagPiezaId = string.Empty;
			}
		}

		private bool RemovePieza(bool destroy, UnityEngine.Object by)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(flagPiezaId))
				{
					return false;
				}
				if (m_piezasLoader.RemovePieza(flagPiezaId, destroy, out var removida))
				{
					if (by != null && SiendoDesvestidoFrameData.TryObtenerCharacter(by, out var result))
					{
						m_removidosEnFrame.Add(new SiendoDesvestidoFrameData(result, flagPiezaId, character, removida, esParcial: false, SoloUnaVez: true));
					}
					return true;
				}
				return false;
			}
			finally
			{
				flagPiezaId = string.Empty;
			}
		}

		public void InyectData(ref SiendoDesvestidoFrameData data)
		{
			m_removidosEnFrame.Add(data);
		}

		public PiezaDeRopaBase ObtenerPieza(string id)
		{
			return m_piezasLoader.ObtenerPieza(id);
		}

		public IEnumerator LoadConjunto(Action onEnd = null, bool showLoadingScreen = true)
		{
			onEnd = (Action)Delegate.Remove(onEnd, new Action(OnLoadConjuntoEnd));
			onEnd = (Action)Delegate.Combine(onEnd, new Action(OnLoadConjuntoEnd));
			if (m_isLoadingConjunto)
			{
				yield return new WaitUntil(() => !m_isLoadingConjunto);
			}
			IConjuntoDeRopa conjuntoToLoad = this.conjuntoToLoad;
			if (m_conjuntosToLoad.Count > 0)
			{
				m_conjuntosToLoad.RemoveAt(0);
			}
			if (conjuntoToLoad == m_current)
			{
				onEnd?.Invoke();
				m_isLoaded.valor.valor = true;
				yield break;
			}
			if (conjuntoToLoad == null)
			{
				RemoverConjunto(null);
				onEnd?.Invoke();
				m_isLoaded.valor.valor = true;
				yield break;
			}
			m_isLoaded.valor.valor = false;
			m_isLoadingConjunto = true;
			if (m_current != null)
			{
				RemoverConjunto(null);
			}
			List<string> aInstanciar = new List<string>(conjuntoToLoad.piezas.Count);
			Queue<ManualCorrutina> aEsperar = new Queue<ManualCorrutina>(conjuntoToLoad.piezas.Count);
			HashSet<string> aInstanciadas = new HashSet<string>();
			foreach (Pieza pieza in conjuntoToLoad.piezas)
			{
				aInstanciar.Add(pieza.ropaIDString);
				GlobalUpdater.Corrutina item = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.onAI4, this, m_piezasLoader.AddPiezaAsync(pieza, delegate(PiezaDeRopaBase r)
				{
					if ((bool)r)
					{
						aInstanciadas.Add(r.dataDeRopa.stringId);
					}
				}, showLoadingScreen));
				aEsperar.Enqueue(item);
			}
			while (aEsperar.Count > 0)
			{
				ManualCorrutina manualCorrutina = aEsperar.Dequeue();
				if (!manualCorrutina.finalizada)
				{
					aEsperar.Enqueue(manualCorrutina);
					yield return null;
				}
			}
			if (aInstanciadas.Count != aInstanciar.Count)
			{
				for (int num = 0; num < aInstanciar.Count; num++)
				{
					string text = aInstanciar[num];
					if (!aInstanciadas.Contains(text))
					{
						Debug.LogError("Pieza con id: " + text + ". NO se instancio", this);
					}
				}
			}
			m_current = conjuntoToLoad;
			if (m_isLoaded != null)
			{
				m_isLoaded.valor.valor = true;
			}
			m_isLoadingConjunto = false;
			onEnd?.Invoke();
		}

		public IEnumerator LoadConjuntoAsset(IConjuntoDeRopa conjuntoAsset, bool removerExistentes, Action onEnd = null, bool showLoadingScreen = true)
		{
			onEnd = (Action)Delegate.Remove(onEnd, new Action(OnLoadConjuntoEnd));
			onEnd = (Action)Delegate.Combine(onEnd, new Action(OnLoadConjuntoEnd));
			while (!base.isStared)
			{
				yield return null;
			}
			conjuntoToLoad = conjuntoAsset;
			List<Pieza> copiaDePiezas = conjuntoAsset.piezas.Select((Pieza p) => p.Clone()).ToList();
			if (m_isLoadingConjunto || conjuntoToLoad != conjuntoAsset)
			{
				yield return new WaitUntil(() => !m_isLoadingConjunto);
			}
			if (!base.isDestroyed)
			{
				RemoverConjunto(null);
				if (removerExistentes)
				{
					piezasLoader.RemoverTodo();
				}
				this.GetComponentInChildrenNotNull<MapaLocalConjuntoDeRopa>().piezas = copiaDePiezas;
				yield return LoadConjunto(onEnd, showLoadingScreen);
			}
		}

		private void OnLoadConjuntoEnd()
		{
			this.conjuntoLoaded?.Invoke(this);
		}

		private void M_piezasLoader_changed(RopaCubre last, RopaCubre @new, PiezasDeRopaLoader sender)
		{
			this.changed?.Invoke(last, @new, this);
		}

		public void RemoverConjunto(UnityEngine.Object by)
		{
			if (m_current == null || m_current.piezas == null)
			{
				m_current = null;
				return;
			}
			foreach (Pieza pieza in m_current.piezas)
			{
				try
				{
					flagPiezaId = pieza.ropaIDString;
					RemovePieza(destroy: true, by);
				}
				catch (Exception exception)
				{
					Debug.LogException(exception, this);
				}
			}
			m_current = null;
		}

		public void RemoverTodo()
		{
			piezasLoader.RemoverTodo();
		}

		public void ToggleTodo(bool ocultar)
		{
			piezasLoader.ToggleTodo(ocultar);
		}

		protected sealed override void OnAplicar()
		{
			base.OnAplicar();
			if (!string.IsNullOrWhiteSpace(flagPiezaId) && AsyncSingleton<ConjuntosDeRopa>.IsInScene)
			{
				MapaConjuntoDeRopa conjunto = AsyncSingleton<ConjuntosDeRopa>.instance.GetConjunto(flagPiezaId);
				if (conjunto != null)
				{
					conjuntoToLoad = conjunto;
				}
			}
			StartCoroutine(LoadConjunto());
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				editorTimeVisible = false,
				text = "Remover Conjunto"
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			RemoverConjunto(null);
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				editorTimeVisible = false,
				text = "Add Pieza en flag"
			};
		}

		protected sealed override void OnAplicar3()
		{
			base.OnAplicar3();
			PiezaDeRopaBase r = null;
			AddPieza<PiezaDeRopaBase, PiezaDeRopa>(delegate(PiezaDeRopaBase p)
			{
				r = p;
			});
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				editorTimeVisible = false,
				text = "Remove Pieza en flag"
			};
		}

		protected sealed override void OnAplicar4()
		{
			base.OnAplicar4();
			RemovePieza(destroy: true, MainChar.current);
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton5()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				editorTimeVisible = false,
				text = "Mostrar Pieza en flag"
			};
		}

		protected sealed override void OnAplicar5()
		{
			base.OnAplicar5();
			OcultarPieza(ocultar: false, MainChar.current);
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton6()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				editorTimeVisible = false,
				text = "Ocultar Pieza en flag"
			};
		}

		protected sealed override void OnAplicar6()
		{
			base.OnAplicar6();
			OcultarPieza(ocultar: true, MainChar.current);
		}
	}
}
