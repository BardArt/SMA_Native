using System;
using System.Collections;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Rendering;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

namespace Assets._ReusableScripts.Scenes
{
	public class SceneLoader : Singleton<SceneLoader>, IComponentEnabable, IComponentStartable
	{
		public struct Scena
		{
			public int index;

			public string path;

			public Scene scene;

			public AssetReference address;

			public static Scena @default => new Scena
			{
				index = -1,
				path = null,
				address = null,
				scene = default(Scene)
			};

			public bool isValid
			{
				get
				{
					if (index < 0 && string.IsNullOrWhiteSpace(path) && string.IsNullOrWhiteSpace(address?.AssetGUID))
					{
						return scene.IsValid();
					}
					return true;
				}
			}

			public AsyncOperation Load(LoadSceneMode mode)
			{
				if (!isValid)
				{
					throw new InvalidOperationException();
				}
				if (index >= 0)
				{
					return SceneManager.LoadSceneAsync(index, mode);
				}
				if (!string.IsNullOrWhiteSpace(path))
				{
					return SceneManager.LoadSceneAsync(path, mode);
				}
				if (!string.IsNullOrWhiteSpace(address?.AssetGUID))
				{
					throw new NotImplementedException();
				}
				if (scene.IsValid())
				{
					return SceneManager.LoadSceneAsync(scene.path, mode);
				}
				throw new ArgumentOutOfRangeException();
			}

			public AsyncOperation Unload()
			{
				if (!isValid)
				{
					throw new InvalidOperationException();
				}
				if (index >= 0)
				{
					return SceneManager.UnloadSceneAsync(index, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
				}
				if (scene.IsValid())
				{
					return SceneManager.UnloadSceneAsync(scene, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
				}
				if (!string.IsNullOrWhiteSpace(path))
				{
					return SceneManager.UnloadSceneAsync(path, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
				}
				if (!string.IsNullOrWhiteSpace(address?.AssetGUID))
				{
					throw new NotImplementedException();
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		public class Pedido
		{
			public Scena scene;

			public bool doLoadOrDoUnload;

			private bool m_finalizado;

			[Obsolete]
			public bool puedeMostrarLoadingPanel;

			[Obsolete]
			public bool puedeOcultarLoadingPanel;

			public static Pedido @default => new Pedido
			{
				doLoadOrDoUnload = true,
				scene = Scena.@default
			};

			[Obsolete("usar scene")]
			public int scenaIndex => scene.index;

			public bool finalizado => m_finalizado;

			[Obsolete("Use doLoadOrDoUnload: true to load , false to unload scene")]
			public bool load
			{
				get
				{
					return doLoadOrDoUnload;
				}
				set
				{
					doLoadOrDoUnload = value;
				}
			}

			public event Action<Pedido> onPedidoFinalizado;

			internal void PedidoFinalizado()
			{
				m_finalizado = true;
				this.onPedidoFinalizado?.Invoke(this);
			}
		}

		private Dictionary<AssetReference, AsyncOperationHandle> m_preloadedScenes = new Dictionary<AssetReference, AsyncOperationHandle>();

		public const int dummySceneIndex = 8;

		[SerializeField]
		private bool m_disableIniitalLoads;

		[SerializeField]
		private int m_defaultScenaBuildIndex;

		[SerializeField]
		private List<int> m_extraDefaultScenes = new List<int>();

		[NonSerialized]
		private AsyncOperation m_defaultScenaOperation;

		[NonSerialized]
		private bool m_waitingDefaultScena;

		private Queue<Pedido> m_colaDePedidos = new Queue<Pedido>();

		[NonSerialized]
		private AsyncOperation m_pedidoScenaOperation;

		[NonSerialized]
		private bool m_waitingPedido;

		[NonSerialized]
		private Pedido m_currentPedido;

		[SerializeField]
		private ModificadorDeBool m_hidingLoadingUI;

		[NonSerialized]
		private bool m_isStared;

		private CoroutineCapsuleGeneric<SceneLoader> m_coroutine;

		[Header("-> DEBUG <-")]
		[SerializeField]
		private bool m_debugDoLoad;

		[SerializeField]
		private int m_debugSceneIndex;

		public bool initialLoadsDisabled => m_disableIniitalLoads;

		public bool isLoading
		{
			get
			{
				if (!m_waitingDefaultScena && !m_waitingPedido)
				{
					return m_colaDePedidos.Count > 0;
				}
				return true;
			}
		}

		public bool isStared => m_isStared;

		public event Action<object> onEnabled;

		public event Action<object> onDisabled;

		public event CustomMonobehaviourEventHandler staring;

		public event CustomMonobehaviourEventHandler justStared;

		public event CustomMonobehaviourEventHandler stared;

		public IEnumerator PreloadScene(AssetReference sceneAsset)
		{
			if (!m_preloadedScenes.TryGetValue(sceneAsset, out var value) || !value.IsValid())
			{
				AsyncOperationHandle handle = Addressables.DownloadDependenciesAsync(sceneAsset);
				yield return handle;
				m_preloadedScenes[sceneAsset] = handle;
			}
		}

		private void OnEnable()
		{
			this.onEnabled?.Invoke(this);
		}

		private void OnDisable()
		{
			if (!destroyingCopy)
			{
				this.onDisabled?.Invoke(this);
			}
		}

		private void Start()
		{
			this.staring?.Invoke(this);
			if (!m_disableIniitalLoads && m_defaultScenaBuildIndex > 0)
			{
				LoadDefault();
			}
			m_isStared = true;
			this.justStared?.Invoke(this);
			this.justStared = null;
			this.stared?.Invoke(this);
			this.stared = null;
			if (m_coroutine == null)
			{
				throw new ArgumentNullException("m_coroutine", "m_coroutine null reference.");
			}
			m_coroutine.Start(UpdateSceneLoader());
		}

		public void ManualStart()
		{
			Start();
		}

		public void AddPedido(Pedido pedido)
		{
			m_colaDePedidos.Enqueue(pedido);
		}

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime)
			{
				m_coroutine = new CoroutineCapsuleGeneric<SceneLoader>(this, new CoroutineCapsuleConfig
				{
					autoRestart = true
				});
			}
		}

		protected override void DoAwake()
		{
			base.DoAwake();
			m_hidingLoadingUI = Singleton<LoadingPanel>.instance.hidingModificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			m_hidingLoadingUI?.TryRemoverDeOwner();
		}

		public static bool EscenaYaEstaCargada(int buildIndex)
		{
			return EscenaYaEstaCargada(new Scena
			{
				index = buildIndex
			});
		}

		public static bool EscenaYaEstaCargada(Scena scena)
		{
			if (scena.index >= 0)
			{
				for (int i = 0; i < SceneManager.sceneCount; i++)
				{
					if (scena.index == SceneManager.GetSceneAt(i).buildIndex)
					{
						return true;
					}
				}
			}
			else if (!string.IsNullOrWhiteSpace(scena.path))
			{
				for (int j = 0; j < SceneManager.sceneCount; j++)
				{
					if (scena.path == SceneManager.GetSceneAt(j).path)
					{
						return true;
					}
				}
			}
			else
			{
				if (!string.IsNullOrWhiteSpace(scena.address?.AssetGUID))
				{
					return scena.address.IsDone;
				}
				if (scena.scene.IsValid())
				{
					return scena.scene.isLoaded;
				}
			}
			return false;
		}

		public static bool EscenaYaEstaCerrada(int buildIndex)
		{
			return EscenaYaEstaCerrada(new Scena
			{
				index = buildIndex
			});
		}

		public static bool EscenaYaEstaCerrada(Scena scena)
		{
			if (scena.index >= 0)
			{
				for (int i = 0; i < SceneManager.sceneCount; i++)
				{
					if (scena.index == SceneManager.GetSceneAt(i).buildIndex)
					{
						return false;
					}
				}
			}
			else if (!string.IsNullOrWhiteSpace(scena.path))
			{
				for (int j = 0; j < SceneManager.sceneCount; j++)
				{
					if (scena.path == SceneManager.GetSceneAt(j).path)
					{
						return false;
					}
				}
			}
			else
			{
				if (!string.IsNullOrWhiteSpace(scena.address?.AssetGUID))
				{
					return !scena.address.IsDone;
				}
				if (scena.scene.IsValid())
				{
					return !scena.scene.isLoaded;
				}
			}
			return true;
		}

		private void LoadDefault()
		{
			m_waitingDefaultScena = true;
			m_hidingLoadingUI.valor.valor = false;
			Singleton<LoadingPanel>.instance.Update();
			if (!EscenaYaEstaCargada(new Scena
			{
				index = m_defaultScenaBuildIndex
			}))
			{
				m_defaultScenaOperation = SceneManager.LoadSceneAsync(m_defaultScenaBuildIndex, LoadSceneMode.Additive);
			}
		}

		public static AsyncOperation UnloadUnusedAssets()
		{
			var probeVolume = ProbeReferenceVolume.instance;
			if (probeVolume.isInitialized)
			{
				// Release queued probe cells before Unity can evict their baking set.
				probeVolume.PerformPendingOperations();
			}
			return Resources.UnloadUnusedAssets();
		}

		private IEnumerator UpdateSceneLoader()
		{
			while (true)
			{
				if (m_waitingDefaultScena)
				{
					if (m_defaultScenaOperation == null || m_defaultScenaOperation.isDone)
					{
						m_waitingDefaultScena = false;
						m_defaultScenaOperation = null;
						m_hidingLoadingUI.valor.valor = true;
						foreach (int extraDefaultScene in m_extraDefaultScenes)
						{
							if (!m_disableIniitalLoads)
							{
								Pedido pedido = Pedido.@default;
								pedido.scene.index = extraDefaultScene;
								AddPedido(pedido);
							}
						}
						m_extraDefaultScenes.Clear();
					}
					yield return null;
					continue;
				}
				if (m_colaDePedidos.Count == 0 && !m_waitingPedido)
				{
					m_hidingLoadingUI.valor.valor = true;
				}
				if (m_waitingPedido)
				{
					if (m_pedidoScenaOperation == null || m_pedidoScenaOperation.isDone)
					{
						m_waitingPedido = false;
						m_pedidoScenaOperation = null;
						Pedido finalizado = m_currentPedido;
						m_currentPedido = null;
						if (!finalizado.doLoadOrDoUnload)
						{
							yield return UnloadUnusedAssets();
						}
						finalizado.PedidoFinalizado();
					}
					yield return null;
					continue;
				}
				if (m_colaDePedidos.Count > 0)
				{
					Pedido finalizado = m_colaDePedidos.Dequeue();
					if (finalizado.doLoadOrDoUnload)
					{
						if (!EscenaYaEstaCargada(finalizado.scene))
						{
							m_currentPedido = finalizado;
							m_waitingPedido = true;
							m_hidingLoadingUI.valor.valor = false;
							if (Singleton<LoadingPanel>.IsInScene)
							{
								Singleton<LoadingPanel>.instance.Update();
							}
							yield return null;
							if (finalizado.scene.index == 0)
							{
								yield return null;
								yield return SceneManager.LoadSceneAsync(0, LoadSceneMode.Additive);
								m_hidingLoadingUI = Singleton<LoadingPanel>.instance.hidingModificable.ObtenerModificadorNotNull(this);
								yield return SceneManager.UnloadSceneAsync(8);
								yield return null;
								yield return UnloadUnusedAssets();
								m_pedidoScenaOperation = null;
							}
							else
							{
								m_pedidoScenaOperation = finalizado.scene.Load(LoadSceneMode.Additive);
							}
						}
						else
						{
							finalizado.PedidoFinalizado();
						}
					}
					else if (!finalizado.doLoadOrDoUnload)
					{
						if (!EscenaYaEstaCerrada(finalizado.scene))
						{
							m_currentPedido = finalizado;
							m_waitingPedido = true;
							m_hidingLoadingUI.valor.valor = false;
							if (Singleton<LoadingPanel>.IsInScene)
							{
								Singleton<LoadingPanel>.instance.Update();
							}
							yield return null;
							if (finalizado.scene.index == 0)
							{
								yield return null;
								yield return SceneManager.LoadSceneAsync(8, LoadSceneMode.Additive);
								m_hidingLoadingUI?.TryRemoverDeOwner();
								yield return SceneManager.UnloadSceneAsync(0);
								yield return null;
								yield return UnloadUnusedAssets();
								m_pedidoScenaOperation = null;
							}
							else
							{
								m_pedidoScenaOperation = finalizado.scene.Unload();
							}
						}
						else
						{
							finalizado.PedidoFinalizado();
						}
					}
				}
				yield return null;
			}
		}

		public override void Aplicar2()
		{
			AddPedido(new Pedido
			{
				doLoadOrDoUnload = m_debugDoLoad,
				scene = new Scena
				{
					index = m_debugSceneIndex
				}
			});
		}

		public override SingletonEditorBotones Boton2()
		{
			return new SingletonEditorBotones
			{
				editorTimeVisible = false,
				text = "Do Debug Load/Unload"
			};
		}

		bool IComponentEnabable.isActiveAndEnabled => base.isActiveAndEnabled;
	}
}
