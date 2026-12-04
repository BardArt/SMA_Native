using System;
using System.Collections;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes;
using Assets._ReusableScripts.CuchiCuchi.Interactables;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Ropa
{
	public sealed class GuiaDeRopaInteractable : GuiaVisualInteractable
	{
		public delegate void OnPiezaChangingWaitForHandler(PiezaDeRopaBase siendoRemovida, ModificableDeBool Or, GuiaDeRopaInteractable sender);

		public delegate void OnPiezaChangingHandler(PiezaDeRopaBase siendoRemovida, PiezaDeRopaBase siendoAdded, GuiaDeRopaInteractable sender);

		public delegate void OnPiezaChangedHandler(AgarranteObjeto agarradoPor, MapaDeRopa.RopaData.Interacciones interaccion, PiezaDeRopaBase siendoRemovida, GuiaDeRopaInteractable sender);

		[ReadOnlyUI]
		[SerializeField]
		private MapaDeRopa.Interaciones m_interaccion;

		[ReadOnlyUI]
		[SerializeField]
		[SerializeReference]
		private MapaDeRopa.RopaData.Interacciones m_currentInteraccion;

		[ReadOnlyUI]
		[SerializeField]
		[SerializeReference]
		private ShapeKey m_currentInteraccionShape;

		[ReadOnlyUI]
		[SerializeField]
		[SerializeReference]
		private List<(ShapeKey, AnimationCurve)> m_currentInteraccionShapeFix;

		[ReadOnlyUI]
		[SerializeField]
		private PiezaDeRopaBase m_interactableCon;

		private PiezasDeRopaLoader m_PiezasDeRopaLoader;

		private IRopaManager m_IRopaManager;

		[ReadOnlyUI]
		[SerializeField]
		private List<RopaCubre> m_currentInteraccionExponiendo = new List<RopaCubre>();

		[ReadOnlyUI]
		[SerializeField]
		private RopaCubre m_currentInteraccionExponiendoFlags;

		private bool m_flagNoActualizarAnimacion;

		protected override float recorridoWeigthToInteract => 0.95f;

		protected override float agarradoWeigthToInteract => 0.95f;

		protected override bool agarrarObjetoPhysicoToInteract => false;

		protected override bool interactuarDespuesDeSoltar => true;

		public override bool interactable => m_interactableCon != null;

		public MapaDeRopa.Interaciones interaccion => m_interaccion;

		public PiezaDeRopaBase interactableCon => m_interactableCon;

		public MapaDeRopa.RopaData.Interacciones currentInteraccion => m_currentInteraccion;

		public IReadOnlyList<RopaCubre> currentInteraccionExponiendo => m_currentInteraccionExponiendo;

		public RopaCubre currentInteraccionExponiendoFlags => m_currentInteraccionExponiendoFlags;

		public event OnPiezaChangingWaitForHandler piezaChangingWaitFor;

		public event OnPiezaChangingHandler piezaChanging;

		public event OnPiezaChangedHandler piezaChanged;

		public void Init(MapaDeRopa.Interaciones Interaccion, Renderer guiaVisualPrefab, Config Config, ModificadorDeBool drawGuiaVisualOnTop, params Transform[] ExtraPuntos)
		{
			if (Interaccion == MapaDeRopa.Interaciones.None)
			{
				throw new InvalidOperationException();
			}
			m_interaccion = Interaccion;
			Init(guiaVisualPrefab, Config, drawGuiaVisualOnTop, Vector3.zero, ExtraPuntos);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_IRopaManager = this.GetComponentEnRoot<IRopaManager>();
			if (m_IRopaManager == null)
			{
				throw new ArgumentNullException("m_IRopaManager", "m_IRopaManager null reference.");
			}
			m_PiezasDeRopaLoader = this.GetComponentEnRoot<PiezasDeRopaLoader>();
			if (m_PiezasDeRopaLoader == null)
			{
				throw new ArgumentNullException("m_PiezasDeRopaLoader", "m_PiezasDeRopaLoader null reference.");
			}
			Subscribe();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				Subscribe();
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_PiezasDeRopaLoader != null)
			{
				m_PiezasDeRopaLoader.changed -= M_PiezasDeRopaLoader_changed;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
		}

		private void Subscribe()
		{
			m_PiezasDeRopaLoader.changed += M_PiezasDeRopaLoader_changed;
		}

		protected override void ClearAgarrando()
		{
			base.ClearAgarrando();
			m_flagNoActualizarAnimacion = false;
		}

		private void M_PiezasDeRopaLoader_changed(RopaCubre last, RopaCubre @new, PiezasDeRopaLoader sender)
		{
			if (base.applicationQuit)
			{
				return;
			}
			ClearCurrentInterracion();
			UpdateTrigger();
			for (int i = 0; i < sender.piezasPuestas.Count; i++)
			{
				PiezaDeRopaBase piezaDeRopaBase = sender.piezasPuestas[i];
				if (!piezaDeRopaBase.isActiveAndEnabled)
				{
					continue;
				}
				for (int j = 0; j < piezaDeRopaBase.dataDeRopa.interacciones.Count; j++)
				{
					MapaDeRopa.RopaData.Interacciones interacciones = piezaDeRopaBase.dataDeRopa.interacciones[j];
					if (!InteraccionDePiezaEsValidaParaGuia(m_IRopaManager, sender, piezaDeRopaBase, this, interacciones, m_currentInteraccionExponiendo))
					{
						continue;
					}
					m_currentInteraccionExponiendoFlags = m_currentInteraccionExponiendo.ListToFlags();
					m_interactableCon = piezaDeRopaBase;
					m_currentInteraccion = interacciones;
					m_currentInteraccionShape = new ShapeKey(interacciones.shapeName);
					m_currentInteraccionShapeFix = new List<(ShapeKey, AnimationCurve)>(m_currentInteraccion.fixes.Count);
					for (int k = 0; k < m_currentInteraccion.fixes.Count; k++)
					{
						MapaDeRopa.RopaData.Interacciones.FixShapes fixShapes = m_currentInteraccion.fixes[k];
						if (string.IsNullOrWhiteSpace(fixShapes.shapeName))
						{
							Debug.LogError("fix de shape no tiene un nombre valido", this);
						}
						else
						{
							m_currentInteraccionShapeFix.Add((new ShapeKey(fixShapes.shapeName), fixShapes.inOut1x1Curve));
						}
					}
				}
			}
		}

		private void ClearCurrentInterracion()
		{
			if (m_interactableCon != null)
			{
				if (m_currentInteraccionShape != null)
				{
					m_currentInteraccionShape.TrySetValor(m_interactableCon.skinnedMeshRenderer, 0f);
				}
				for (int i = 0; i < m_currentInteraccionShapeFix.Count; i++)
				{
					m_currentInteraccionShapeFix[i].Item1.TrySetValor(m_interactableCon.skinnedMeshRenderer, 0f);
				}
			}
			m_interactableCon = null;
			m_currentInteraccion = null;
			m_currentInteraccionShape = null;
			m_currentInteraccionShapeFix = null;
			m_currentInteraccionExponiendo.Clear();
			m_currentInteraccionExponiendoFlags = RopaCubre.None;
		}

		private static bool InteraccionDePiezaEsValidaParaGuia(IRopaManager ropaManager, PiezasDeRopaLoader loader, PiezaDeRopaBase pieza, GuiaDeRopaInteractable guia, MapaDeRopa.RopaData.Interacciones interaccion, IList<RopaCubre> cambioDesvestidasResultado)
		{
			if (guia.m_interaccion != interaccion.id)
			{
				return false;
			}
			LoadExposingPartesDeInteraccion(ropaManager, pieza, interaccion.subPrendaIDString, cambioDesvestidasResultado);
			return EsInteractable(ropaManager, loader, interaccion.subPrendaIDString, cambioDesvestidasResultado);
		}

		private static void LoadExposingPartesDeInteraccion(IRopaManager ropaManager, PiezaDeRopaBase @base, string subPrendaID, IList<RopaCubre> cambioDesvestidasResultado)
		{
			RopaCubre cubreFlag = (AsyncSingleton<RopaParaAvatarUnificado>.instance?.ObtenerData(subPrendaID) ?? throw new ArgumentNullException("subData", "No Se Encontro Sub data para prenda de id " + subPrendaID)).cubreFlag;
			RopaCubre cubreFlag2 = @base.dataDeRopa.cubreFlag;
			IReadOnlyList<int> enumValoresInt = typeof(RopaCubre).GetEnumValoresInt();
			for (int i = 0; i < enumValoresInt.Count; i++)
			{
				int num = enumValoresInt[i];
				if (num != 0 && ((int)cubreFlag2).HasFlag(num) && !((int)cubreFlag).HasFlag(num))
				{
					cambioDesvestidasResultado.Add((RopaCubre)num);
				}
			}
		}

		private static bool EsInteractable(IRopaManager ropaManager, PiezasDeRopaLoader loader, string subPrendaID, IList<RopaCubre> cambioDesvestidasResultado)
		{
			if (cambioDesvestidasResultado.Count == 0)
			{
				throw new NotSupportedException("para esto toca ver las partes que cubre la pieza subPrenda y ver si hay otra pieza de ropa de mayor layer tapando esas partes");
			}
			RopaLayer layer = AsyncSingleton<RopaParaAvatarUnificado>.instance.ObtenerData(subPrendaID).layer;
			for (int i = 0; i < loader.piezasPuestas.Count; i++)
			{
				PiezaDeRopaBase piezaDeRopaBase = loader.piezasPuestas[i];
				if (!piezaDeRopaBase.isActiveAndEnabled)
				{
					continue;
				}
				RopaCubre cubreFlag = piezaDeRopaBase.dataDeRopa.cubreFlag;
				for (int j = 0; j < cambioDesvestidasResultado.Count; j++)
				{
					if (((int)cubreFlag).HasFlag((int)cambioDesvestidasResultado[j]) && piezaDeRopaBase.dataDeRopa.layer > layer)
					{
						return false;
					}
				}
			}
			return true;
		}

		protected override IEnumerator EfectuarInteraccion(AgarranteObjeto agarrante)
		{
			MapaDeRopa.RopaData.Interacciones Inter = m_currentInteraccion;
			PiezaDeRopaBase currentPieza = m_interactableCon;
			ClearAgarrando();
			if (!(currentPieza != null))
			{
				yield break;
			}
			if (Inter != null && currentPieza.materialesData != null)
			{
				m_flagNoActualizarAnimacion = true;
				ModificableDeBool Or = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);
				this.piezaChangingWaitFor?.Invoke(currentPieza, Or, this);
				while (Or.Or(valor: false))
				{
					yield return null;
				}
				yield return m_PiezasDeRopaLoader.AddPiezaAsync(Inter.subPrendaIDString, currentPieza.materialesData, delegate(PiezaDeRopaBase subPieza)
				{
					try
					{
						this.piezaChanging?.Invoke(currentPieza, subPieza, this);
					}
					catch (Exception)
					{
						throw;
					}
					m_flagNoActualizarAnimacion = false;
					m_PiezasDeRopaLoader.RemovePieza(currentPieza.dataDeRopa.stringId, destroy: true, out var _);
				}, showLoadingScreen: false);
			}
			OnCambioDePieza(agarrante, Inter, currentPieza);
		}

		private void OnCambioDePieza(AgarranteObjeto agarradoPor, MapaDeRopa.RopaData.Interacciones interaccion, PiezaDeRopaBase siendoRemovida)
		{
			this.piezaChanged?.Invoke(agarradoPor, interaccion, siendoRemovida, this);
		}

		public override void UpdateInteraction()
		{
			if (m_flagNoActualizarAnimacion || !base.siendoAgarrada || !(m_interactableCon != null))
			{
				return;
			}
			if (m_currentInteraccionShape != null && !m_currentInteraccionShape.TrySetValor(m_interactableCon.skinnedMeshRenderer, base.currentRecorridoWeigth * 100f))
			{
				Debug.LogError("Shape de nombre: " + m_currentInteraccionShape.nombre + " no esta en skin: " + m_interactableCon.skinnedMeshRenderer.name, m_interactableCon.skinnedMeshRenderer);
			}
			for (int i = 0; i < m_currentInteraccionShapeFix.Count; i++)
			{
				(ShapeKey, AnimationCurve) tuple = m_currentInteraccionShapeFix[i];
				float num = tuple.Item2.Evaluate(base.currentRecorridoWeigth);
				if (!tuple.Item1.TrySetValor(m_interactableCon.skinnedMeshRenderer, num * 100f))
				{
					Debug.LogError("Shape de nombre: " + tuple.Item1.nombre + " no esta en skin: " + m_interactableCon.skinnedMeshRenderer.name, m_interactableCon.skinnedMeshRenderer);
				}
			}
		}
	}
}
