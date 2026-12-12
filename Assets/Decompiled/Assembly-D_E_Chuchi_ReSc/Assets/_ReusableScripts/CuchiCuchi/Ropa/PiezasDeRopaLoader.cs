using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Adresables.Runtime.Globales;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public class PiezasDeRopaLoader : AplicableCustomMonobehaviour
	{
		public delegate void OnChangedHandler(RopaCubre last, RopaCubre @new, PiezasDeRopaLoader sender);

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct DEF_CharacterMeshConfig : ICharacterSkinMeshConfig
		{
			bool ICharacterSkinMeshConfig.arreglaNormalesMagnitud => false;

			bool ICharacterSkinMeshConfig.copiaShapeKeys => false;

			bool ICharacterSkinMeshConfig.recalculaNormales => false;
		}

		public static readonly int _BaseColorID = Shader.PropertyToID("_BaseColor");

		[Obsolete("Se unificaron los mapas", true)]
		private RopaTipoDeSingleton map;

		[SerializeField]
		private RopaCubre m_cubriendoFlags;

		private Character m_character;

		[ReadOnlyUI]
		[SerializeField]
		private List<PiezaDeRopaBase> m_piezasPuestas;

		private Dictionary<string, PiezaDeRopaBase> m_piezasPuestasPorId = new Dictionary<string, PiezaDeRopaBase>();

		private Dictionary<string, List<SlotDeMaterialDeRopa>> m_piezasPuestasDeConjuntoMaterialesPorId = new Dictionary<string, List<SlotDeMaterialDeRopa>>();

		[SerializeReference]
		private ModificadorDeBool m_hideLoadingPanel;

		private static List<PiezaDeRopaBase> m_TempPiezasPuestas = new List<PiezaDeRopaBase>();

		private static List<PiezaDeRopaBase> m_TEMP_SYNC_ONLY = new List<PiezaDeRopaBase>();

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

		[Obsolete("Se unificaron los mapas", true)]
		public RopaTipoDeSingleton ropaTipoDeSingleton => map;

		public IReadOnlyList<PiezaDeRopaBase> piezasPuestas => m_piezasPuestas;

		public IReadOnlyDictionary<string, PiezaDeRopaBase> piezasPuestasPorId => m_piezasPuestasPorId;

		public RopaCubre cubriendoFlags => m_cubriendoFlags;

		public event OnChangedHandler changed;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (Singleton<LoadingPanel>.IsInScene)
			{
				m_hideLoadingPanel = Singleton<LoadingPanel>.instance.hidingModificable.ObtenerModificadorNotNull(this);
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_hideLoadingPanel != null)
			{
				m_hideLoadingPanel.valor.valor = true;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_hideLoadingPanel?.TryRemoverDeOwner();
			m_hideLoadingPanel = null;
			RemoverTodo();
		}

		public void RemoverTodo()
		{
			try
			{
				m_TempPiezasPuestas.AddRange(m_piezasPuestas);
				for (int i = 0; i < m_TempPiezasPuestas.Count; i++)
				{
					PiezaDeRopaBase piezaDeRopaBase = m_TempPiezasPuestas[i];
					if (piezaDeRopaBase != null)
					{
						RemovePieza(piezaDeRopaBase.dataDeRopa.stringId, destroy: true, out var _);
					}
				}
			}
			finally
			{
				m_TempPiezasPuestas.Clear();
			}
		}

		public void ToggleTodo(bool ocultar)
		{
			try
			{
				m_TempPiezasPuestas.AddRange(m_piezasPuestas);
				for (int i = 0; i < m_TempPiezasPuestas.Count; i++)
				{
					PiezaDeRopaBase piezaDeRopaBase = m_TempPiezasPuestas[i];
					if (piezaDeRopaBase != null && piezaDeRopaBase.enabled == ocultar)
					{
						OcultarPieza(piezaDeRopaBase.dataDeRopa.stringId, ocultar, out var _);
					}
				}
			}
			finally
			{
				m_TempPiezasPuestas.Clear();
			}
		}

		public bool Usando(string PiezaID, bool ignorarOcultas)
		{
			if (!m_piezasPuestasPorId.TryGetValue(PiezaID, out var value))
			{
				return false;
			}
			if (!value.enabled)
			{
				return !ignorarOcultas;
			}
			return true;
		}

		public void UpdateCubrindoPartes()
		{
			m_cubriendoFlags = RopaCubre.None;
			for (int i = 0; i < m_piezasPuestas.Count; i++)
			{
				PiezaDeRopaBase piezaDeRopaBase = m_piezasPuestas[i];
				if (piezaDeRopaBase.isActiveAndEnabled)
				{
					m_cubriendoFlags |= piezaDeRopaBase.cubreFlags;
				}
			}
		}

		public PiezaDeRopaBase ObtenerPieza(string id)
		{
			if (m_piezasPuestasPorId.TryGetValue(id, out var value))
			{
				return value;
			}
			return null;
		}

		public void ObtenerPiezasIDs(ICollection<string> resultado, bool ignorarOcultas)
		{
			for (int i = 0; i < m_piezasPuestas.Count; i++)
			{
				PiezaDeRopaBase piezaDeRopaBase = m_piezasPuestas[i];
				if (piezaDeRopaBase.enabled || !ignorarOcultas)
				{
					resultado.Add(piezaDeRopaBase.dataDeRopa.stringId);
				}
			}
		}

		public int CantidadPiezas(RopaPosicion posicion, bool ignorarOcultas, IList<string> IDsResultado = null)
		{
			int num = 0;
			for (int i = 0; i < m_piezasPuestas.Count; i++)
			{
				PiezaDeRopaBase piezaDeRopaBase = m_piezasPuestas[i];
				if (piezaDeRopaBase.dataDeRopa.posicion == posicion && (piezaDeRopaBase.enabled || !ignorarOcultas))
				{
					num++;
					IDsResultado?.Add(piezaDeRopaBase.dataDeRopa.stringId);
				}
			}
			return num;
		}

		public int CantidadPiezas(RopaLayer layer, bool ignorarOcultas, IList<string> IDsResultado = null)
		{
			int num = 0;
			for (int i = 0; i < m_piezasPuestas.Count; i++)
			{
				PiezaDeRopaBase piezaDeRopaBase = m_piezasPuestas[i];
				if (piezaDeRopaBase.dataDeRopa.layer == layer && (piezaDeRopaBase.enabled || !ignorarOcultas))
				{
					num++;
					IDsResultado?.Add(piezaDeRopaBase.dataDeRopa.stringId);
				}
			}
			return num;
		}

		public int CantidadPiezasCubriendo(RopaCubre flags, bool ignorarOcultas, IList<string> IDsResultado = null)
		{
			try
			{
				m_TEMP_SYNC_ONLY.AddRange(m_piezasPuestas);
				m_TEMP_SYNC_ONLY.Sort(delegate(PiezaDeRopaBase x, PiezaDeRopaBase y)
				{
					int layer = (int)y.dataDeRopa.layer;
					return layer.CompareTo((int)x.dataDeRopa.layer);
				});
				int num = 0;
				for (int num2 = 0; num2 < m_TEMP_SYNC_ONLY.Count; num2++)
				{
					PiezaDeRopaBase piezaDeRopaBase = m_TEMP_SYNC_ONLY[num2];
					if (((int)piezaDeRopaBase.cubreFlags).IsAnyFlagSet((int)flags) && (piezaDeRopaBase.enabled || !ignorarOcultas))
					{
						num++;
						IDsResultado?.Add(piezaDeRopaBase.dataDeRopa.stringId);
					}
				}
				return num;
			}
			finally
			{
				m_TEMP_SYNC_ONLY.Clear();
			}
		}

		public RopaCubre CurrentCubriendoFlagsIgnorandoOMenorPrioridad(string ignorandoPiezaID, bool ignorarOcultas)
		{
			RopaCubre ropaCubre = RopaCubre.None;
			RopaParaAvatarUnificado instance = AsyncSingleton<RopaParaAvatarUnificado>.instance;
			for (int i = 0; i < piezasPuestas.Count; i++)
			{
				PiezaDeRopaBase piezaDeRopaBase = piezasPuestas[i];
				if (!(ignorandoPiezaID == piezaDeRopaBase.dataDeRopa.stringId) && !(!piezaDeRopaBase.enabled && ignorarOcultas))
				{
					ropaCubre |= piezaDeRopaBase.dataDeRopa.cubreFlag;
				}
			}
			MapaDeRopa.RopaData ropaData = instance.ObtenerData(ignorandoPiezaID);
			if (ropaData.cubreFlag == RopaCubre.None)
			{
				return RopaCubre.None;
			}
			RopaCubre ropaCubre2 = ropaData.cubreFlag & ~ropaCubre;
			if (ropaCubre2 == RopaCubre.None)
			{
				ropaCubre2 = ropaData.cubreFlag.ObtenerLaDeMenorPrioridad(m_character.sexo);
			}
			return ropaCubre2;
		}

		public RopaCubre SimularRemocionDePieza(string removiendoPiezaID, RopaCubre remocionAccion, bool ignorarOcultas)
		{
			RopaCubre ropaCubre = RopaCubre.None;
			RopaParaAvatarUnificado instance = AsyncSingleton<RopaParaAvatarUnificado>.instance;
			for (int i = 0; i < piezasPuestas.Count; i++)
			{
				PiezaDeRopaBase piezaDeRopaBase = piezasPuestas[i];
				if (!(removiendoPiezaID == piezaDeRopaBase.dataDeRopa.stringId) && !(!piezaDeRopaBase.enabled && ignorarOcultas))
				{
					ropaCubre |= piezaDeRopaBase.dataDeRopa.cubreFlag;
				}
			}
			MapaDeRopa.RopaData ropaData = instance.ObtenerData(removiendoPiezaID);
			if (ropaData.cubreFlag == RopaCubre.None)
			{
				return RopaCubre.None;
			}
			RopaCubre ropaCubre2 = ropaData.cubreFlag & remocionAccion & ~ropaCubre;
			if (ropaCubre2 == RopaCubre.None)
			{
				ropaCubre2 = ropaData.cubreFlag.ObtenerLaDeMenorPrioridad(m_character.sexo);
			}
			return ropaCubre2;
		}

		public RopaCubre PiezaCubreFlags(string piezaID, bool ignorarOcultas)
		{
			RopaParaAvatarUnificado instance = AsyncSingleton<RopaParaAvatarUnificado>.instance;
			if (!piezasPuestasPorId.TryGetValue(piezaID, out var value) || (!value.enabled && ignorarOcultas))
			{
				return RopaCubre.None;
			}
			return instance.ObtenerData(piezaID).cubreFlag;
		}

		public static void Comparar(RopaCubre last, RopaCubre nuevas, ICollection<RopaCubre> coveredResult, ICollection<RopaCubre> exposedResult)
		{
			foreach (RopaCubre item in typeof(RopaCubre).GetEnumValoresObject())
			{
				if (item != RopaCubre.None)
				{
					bool flag = ((int)last).HasFlag((int)item);
					bool flag2 = ((int)nuevas).HasFlag((int)item);
					if (flag && !flag2 && exposedResult != null && !exposedResult.Contains(item))
					{
						exposedResult.Add(item);
					}
					if (flag2 && !flag && coveredResult != null && !coveredResult.Contains(item))
					{
						coveredResult.Add(item);
					}
				}
			}
		}

		[Obsolete("", true)]
		public IRopaParaAvatar ObtenerMapa()
		{
			return GeneradorDeConjuntosDeRopaAleatoriosFemeninos.ObtenerMapa();
		}

		private void Subscribe(PiezaDeRopaBase pieza)
		{
			pieza.onEnabled += Pieza_onEnabled;
			pieza.onDisabled += Pieza_onDisabled;
			pieza.onDestroyed += Pieza_onDestroyed;
		}

		private void UnSubscribe(PiezaDeRopaBase pieza)
		{
			pieza.onEnabled -= Pieza_onEnabled;
			pieza.onDisabled -= Pieza_onDisabled;
			pieza.onDestroyed -= Pieza_onDestroyed;
		}

		private void Pieza_onDestroyed(object obj)
		{
			if (!base.applicationQuit)
			{
				PiezaDeRopaBase piezaDeRopaBase = obj as PiezaDeRopaBase;
				RemovePieza(piezaDeRopaBase.dataDeRopa.stringId, destroy: true, out var _);
			}
		}

		private void Pieza_onDisabled(object obj)
		{
			OnPiezasChanged();
		}

		private void Pieza_onEnabled(object obj)
		{
			OnPiezasChanged();
		}

		private void OnPiezasChanged()
		{
			RopaCubre last = m_cubriendoFlags;
			UpdateCubrindoPartes();
			this.changed?.Invoke(last, m_cubriendoFlags, this);
		}

		public bool OcultarPiezasCubriendo(RopaCubre flags, bool ocultar)
		{
			bool result = false;
			for (int i = 0; i < m_piezasPuestas.Count; i++)
			{
				PiezaDeRopaBase piezaDeRopaBase = m_piezasPuestas[i];
				if (((int)piezaDeRopaBase.cubreFlags).IsAnyFlagSet((int)flags) && OcultarPieza(piezaDeRopaBase.dataDeRopa.stringId, ocultar, out var _))
				{
					result = true;
				}
			}
			return result;
		}

		public bool OcultarPieza(string piezaId, bool ocultar, out PiezaDeRopaBase paraCambiarEstado)
		{
			paraCambiarEstado = null;
			if (string.IsNullOrWhiteSpace(piezaId))
			{
				return false;
			}
			bool flag = m_piezasPuestasPorId.TryGetValue(piezaId, out paraCambiarEstado);
			if (flag)
			{
				flag = paraCambiarEstado.enabled == ocultar;
				if (!flag)
				{
					Debug.Log("pieza: " + piezaId + " no se puede ocultar/mostrar, por que ya tiene el estado deseado.");
				}
			}
			if (flag)
			{
				UnSubscribe(paraCambiarEstado);
				paraCambiarEstado.enabled = !ocultar;
				if (ocultar)
				{
					OnPiezasChanged();
				}
				else
				{
					OnPiezasChanged();
				}
				Subscribe(paraCambiarEstado);
			}
			return flag;
		}

		public bool RemovePieza(string piezaId, bool destroy, out PiezaDeRopaBase removida)
		{
			removida = null;
			try
			{
				Animator bodyAnimator = character.bodyAnimator;
				if (!m_piezasPuestasPorId.TryGetValue(piezaId, out removida))
				{
					return true;
				}
				m_piezasPuestasPorId.Remove(piezaId);
				m_piezasPuestas.RemoveAll((PiezaDeRopaBase p) => p.dataDeRopa.stringId == piezaId);
				UnSubscribe(removida);
				OnPiezasChanged();
				if (destroy && removida != null)
				{
					if (Application.isPlaying)
					{
						UnityEngine.Object.Destroy(removida.gameObject, 0.01f);
					}
					else
					{
						UnityEngine.Object.Destroy(removida.gameObject);
					}
				}
				if (bodyAnimator == null)
				{
					return false;
				}
				ArmatureSkins componentInParent = bodyAnimator.GetComponentInParent<ArmatureSkins>();
				if (componentInParent != null)
				{
					componentInParent.RemoveSkin(removida, destroy: false, unparent: false);
				}
				IRopaParaAvatar ropaParaAvatar = (AsyncSingleton<RopaParaAvatarUnificado>.IsInScene ? AsyncSingleton<RopaParaAvatarUnificado>.instance : null);
				if (ropaParaAvatar == null)
				{
					return false;
				}
				MapaDeRopa.RopaData ropaData = ropaParaAvatar.ObtenerData(piezaId);
				if (ropaData == null)
				{
					Debug.LogWarning("removiendo ropa de id " + piezaId + " a " + bodyAnimator.name + ", fallo, pieza no esta en singleton de IDs");
					return false;
				}
				Transform transform = bodyAnimator.transform.FindDeepChild(ropaData.skinName);
				if (transform == null)
				{
					Debug.LogError("removiendo ropa de id " + piezaId + " a " + bodyAnimator.name + ", fallo, No se encontro Pieza con nombre: " + ropaData.skinName);
					return false;
				}
				if (!destroy)
				{
					transform.parent = null;
				}
				else if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(transform.gameObject, 0.01f);
				}
				else
				{
					UnityEngine.Object.Destroy(transform.gameObject);
				}
				return true;
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				try
				{
					List<SlotDeMaterialDeRopa> value = null;
					if (m_piezasPuestasDeConjuntoMaterialesPorId.TryGetValue(piezaId, out value))
					{
						m_piezasPuestasDeConjuntoMaterialesPorId.Remove(piezaId);
					}
					ReleaseGameObjects(removida);
					ReleaseMaterials(removida, value);
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

		private void ReleaseGameObjects(PiezaDeRopaBase owner)
		{
			if (!(owner != null) || owner.instantiatedAssets == null || owner.instantiatedAssets.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < owner.instantiatedAssets.Count; i++)
			{
				try
				{
					if (!Singleton<AdresablesInstanciador>.IsInScene || !Application.isPlaying || !Singleton<AdresablesInstanciador>.instance.ReleaseInstance(owner.instantiatedAssets[i]))
					{
						if (Application.isPlaying)
						{
							UnityEngine.Object.Destroy(owner.instantiatedAssets[i]);
						}
						else
						{
							UnityEngine.Object.Destroy(owner.instantiatedAssets[i]);
						}
					}
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

		private void ReleaseMaterials(PiezaDeRopaBase owner, List<SlotDeMaterialDeRopa> materialesDePieza)
		{
			if (owner != null && materialesDePieza != null)
			{
				for (int i = 0; i < materialesDePieza.Count; i++)
				{
					ReleaseMaterial(owner, materialesDePieza[i]);
				}
			}
		}

		private void ReleaseMaterial(PiezaDeRopaBase owner, SlotDeMaterialDeRopa materialDePieza)
		{
			if (owner != null && materialDePieza != null)
			{
				Material[] sharedMaterials = owner.skinnedMeshRenderer.sharedMaterials;
				if (((IReadOnlyCollection<Material>)(object)sharedMaterials).ContieneIndexReadOnly(materialDePieza.materialSlot))
				{
					Material material = sharedMaterials[materialDePieza.materialSlot];
					if (material != null)
					{
						try
						{
							if ((!Singleton<AdresablesInstanciador>.IsInScene || !Singleton<AdresablesInstanciador>.instance.ReleaseInstance(material)) && !TValleEditorTools.IsPersistent(material))
							{
								TValleEditorTools.Destroy(material);
							}
						}
						catch (Exception exception)
						{
							Debug.LogException(exception, this);
						}
					}
				}
			}
			if (!(materialDePieza?.customDiffusionProfileSettings != null))
			{
				return;
			}
			try
			{
				if ((!Singleton<AdresablesInstanciador>.IsInScene || !Singleton<AdresablesInstanciador>.instance.ReleaseInstance(materialDePieza.customDiffusionProfileSettings)) && !TValleEditorTools.IsPersistent(materialDePieza.customDiffusionProfileSettings))
				{
					TValleEditorTools.Destroy(materialDePieza.customDiffusionProfileSettings);
					materialDePieza.customDiffusionProfileSettings = null;
				}
			}
			catch (Exception exception2)
			{
				Debug.LogException(exception2, this);
			}
		}

		public static void ChangeMainColor(Material material, Color color, MaterialParaRopaData data, SlotDeMaterialDeRopa config)
		{
			Color color2 = material.GetColor(_BaseColorID);
			Color value = color2;
			if (data.puedeTenerCustomColor)
			{
				value = color;
				material.SetColor(_BaseColorID, value);
			}
			if (!data.esTransparente)
			{
				value.a = color2.a;
				material.SetColor(_BaseColorID, value);
			}
			config.color = color;
		}

		public static void SetTessellationCongig(MapaDeRopa.RopaData dataRopa, PiezaDeRopaBase pieza)
		{
			var materials = pieza.skinnedMeshRenderer.sharedMaterials;
			BindClothingShaders(materials, pieza.owner);
			if (!dataRopa.skinConfig.usarTessellation)
			{
				return;
			}
			MaterialFieldsDeTessellationIDs materialFieldsDeTessellationIDs = new MaterialFieldsDeTessellationIDs();
			materialFieldsDeTessellationIDs.Load(Singleton<MaterialesFieldsNombres>.instance.Obtener()?.tessellation);
			ConfiguracionGeneralDeGraficos.TesselationConfig skinsTesselationConfig = Singleton<ConfiguracionGeneralDeGraficos>.instance.graficas.skinsTesselationConfig;
			foreach (Material mat in materials)
			{
				if (Singleton<ConfiguracionGeneralDeGraficos>.instance.graficas.usarTesselation)
				{
					TessellationDeMaterial.Set(mat, materialFieldsDeTessellationIDs, skinsTesselationConfig.amount, skinsTesselationConfig.phongSmoothing, skinsTesselationConfig.minCameraDistance, skinsTesselationConfig.maxCameraDistance);
				}
				else
				{
					TessellationDeMaterial.TurnOff(mat, materialFieldsDeTessellationIDs);
				}
			}
		}

		private static void BindClothingShaders(Material[] Materials, ArmatureSkins Owner)
		{
			var lit = (GraphicsSettings.currentRenderPipeline as HDRenderPipelineAsset)?.defaultShader;
			if (lit == null)
			{
				return;
			}

			const string tessellationName = "HDRP/LitTessellation";
			Shader tessellation = null;
			foreach (var material in Materials)
			{
				var shader = material != null ? material.shader : null;
				if (shader == null || shader == lit)
				{
					continue;
				}

				if (shader.name == tessellationName && tessellation == null)
				{
					var body = Owner?.mainSkin?.skinnedMeshRenderer;
					if (body != null)
					{
						foreach (var bodyMaterial in body.sharedMaterials)
						{
							if (bodyMaterial != null && bodyMaterial.shader != null && bodyMaterial.shader.name == tessellationName)
							{
								tessellation = bodyMaterial.shader;
								break;
							}
						}
					}
					tessellation ??= lit;
				}

				var replacement = shader.name == lit.name ? lit : shader.name == tessellationName ? tessellation : null;
				if (replacement != null && replacement != shader)
				{
					material.shader = replacement;
					HDMaterial.ValidateMaterial(material);
				}
			}
		}

		public IEnumerator UpdateMaterialRutine(string pendaID, string newMaterialID, int materialSlot, Color color, Action<bool> output)
		{
			if (string.IsNullOrWhiteSpace(pendaID) || !m_piezasPuestasPorId.TryGetValue(pendaID, out var pieza))
			{
				Debug.LogError("no esta usando pieza: " + pendaID, this);
				output?.Invoke(obj: false);
				yield break;
			}
			if (pieza == null)
			{
				Debug.LogError("pieza: " + pendaID + " ya fue destruida", this);
				output?.Invoke(obj: false);
				yield break;
			}
			if (string.IsNullOrWhiteSpace(newMaterialID) || !pieza.materialesData.ContieneIndexReadOnly(materialSlot))
			{
				Debug.LogError("material: " + newMaterialID + " no se puede actualizar.", this);
				output?.Invoke(obj: false);
				yield break;
			}
			MaterialParaRopaData dataMaterial = AsyncSingleton<MaterialesParaRopa>.instance.ObtenerData(newMaterialID);
			if (dataMaterial == null)
			{
				Debug.LogWarning("material id: " + newMaterialID + ". no tiene data.", this);
				output?.Invoke(obj: false);
				yield break;
			}
			MapaDeRopa.RopaData dataRopa = AsyncSingleton<RopaParaAvatarUnificado>.instance.ObtenerData(pendaID);
			if (dataRopa == null)
			{
				Debug.LogWarning("ropa id: " + pendaID + ". no tiene data.", this);
				output?.Invoke(obj: false);
				yield break;
			}
			SlotDeMaterialDeRopa current = pieza.materialesData[materialSlot];
			SlotDeMaterialDeRopa newOne = current.Clone();
			newOne.añadirUnaCopia = true;
			newOne.SetMaterialID(newMaterialID);
			Material copia = null;
			yield return Singleton<AdresablesInstanciador>.instance.Instanciate(dataMaterial.address, instanceNameIsAssetName: false, delegate(Material ins)
			{
				copia = ins;
			});
			if (copia == null)
			{
				Debug.LogError("fallo la instanciacion del material: " + newMaterialID, this);
			}
			if (!string.IsNullOrWhiteSpace(dataMaterial.diffusionProfile?.AssetGUID))
			{
				DiffusionProfileSettings diffusionProfileSettings = null;
				yield return Singleton<AdresablesInstanciador>.instance.Instanciate(dataMaterial.diffusionProfile, instanceNameIsAssetName: false, delegate(DiffusionProfileSettings ins)
				{
					diffusionProfileSettings = ins;
				});
				if (diffusionProfileSettings != null)
				{
					newOne.customDiffusionProfileSettings = diffusionProfileSettings;
				}
			}
			ReleaseMaterial(pieza, current);
			if (!m_piezasPuestasDeConjuntoMaterialesPorId.TryGetValue(pendaID, out var value))
			{
				value = new List<SlotDeMaterialDeRopa>();
				m_piezasPuestasDeConjuntoMaterialesPorId.Add(pendaID, value);
			}
			value.RemoveAll((SlotDeMaterialDeRopa s) => s.materialIDString == current.materialIDString);
			value.Add(newOne);
			if (copia != null)
			{
				ChangeMainColor(copia, color, dataMaterial, newOne);
				pieza.ChangeMaterial(materialSlot, newOne, copia);
			}
			SetTessellationCongig(dataRopa, pieza);
			output?.Invoke(obj: true);
		}

		private IEnumerator LoaderMaterialesRutine(IReadOnlyList<SlotDeMaterialDeRopa> pares, Renderer render, Action<List<SlotDeMaterialDeRopa>> output)
		{
			if (pares == null)
			{
				Debug.LogError("pares es null", render);
				output(null);
				yield break;
			}
			if (pares.Count == 0)
			{
				output(null);
				yield break;
			}
			Material[] shared = render.sharedMaterials;
			List<SlotDeMaterialDeRopa> added = new List<SlotDeMaterialDeRopa>(pares.Count);
			List<MaterialParaRopaData> validos_TEMP = new List<MaterialParaRopaData>();
			List<int> indexvalidos_TEMP = new List<int>();
			HashSet<int> hashSet = new HashSet<int>();
			for (int i = 0; i < pares.Count; i++)
			{
				SlotDeMaterialDeRopa slotDeMaterialDeRopa = pares[i];
				if (slotDeMaterialDeRopa == null)
				{
					Debug.LogWarning("MaterialDataIDSlotPar es nullo", this);
					continue;
				}
				if (slotDeMaterialDeRopa.materialSlot < 0)
				{
					Debug.LogWarning("MaterialDataIDSlotPar: material slot no es valido", this);
					continue;
				}
				if (hashSet.Contains(slotDeMaterialDeRopa.materialSlot))
				{
					Debug.LogWarning("MaterialDataIDSlotPar: material repetido", this);
					continue;
				}
				if (slotDeMaterialDeRopa.materialSlot >= shared.Length)
				{
					Debug.LogWarning("MaterialDataIDSlotPar: largo de arrays de materiales no es el mismo", this);
					continue;
				}
				MaterialParaRopaData materialParaRopaData = AsyncSingleton<MaterialesParaRopa>.instance.ObtenerData(slotDeMaterialDeRopa.materialIDString);
				if (materialParaRopaData == null)
				{
					Debug.LogWarning("MaterialDataIDSlotPar: material id: " + slotDeMaterialDeRopa.materialIDString + ". no tiene data.", this);
					continue;
				}
				indexvalidos_TEMP.Add(i);
				hashSet.Add(slotDeMaterialDeRopa.materialSlot);
				validos_TEMP.Add(materialParaRopaData);
				added.Add(slotDeMaterialDeRopa);
			}
			for (int j = 0; j < indexvalidos_TEMP.Count; j++)
			{
				int index = indexvalidos_TEMP[j];
				MaterialParaRopaData data = validos_TEMP[j];
				SlotDeMaterialDeRopa par = pares[index];
				if (par.añadirUnaCopia)
				{
					Material copia = null;
					yield return Singleton<AdresablesInstanciador>.instance.Instanciate(data.address, instanceNameIsAssetName: false, delegate(Material ins)
					{
						copia = ins;
					});
					if (copia == null)
					{
						Debug.LogError("fallo la instanciacion del material: " + data.stringDisplayId, this);
						continue;
					}
					if (!string.IsNullOrWhiteSpace(data.diffusionProfile?.AssetGUID))
					{
						DiffusionProfileSettings diffusionProfileSettings = null;
						yield return Singleton<AdresablesInstanciador>.instance.Instanciate(data.diffusionProfile, instanceNameIsAssetName: false, delegate(DiffusionProfileSettings ins)
						{
							diffusionProfileSettings = ins;
						});
						if (diffusionProfileSettings != null)
						{
							par.customDiffusionProfileSettings = diffusionProfileSettings;
						}
					}
					shared[par.materialSlot] = copia;
					Color color = copia.GetColor(_BaseColorID);
					Color value = color;
					if (data.puedeTenerCustomColor)
					{
						value = par.color;
						copia.SetColor(_BaseColorID, value);
					}
					if (!data.esTransparente)
					{
						value.a = color.a;
						copia.SetColor(_BaseColorID, value);
					}
					continue;
				}
				throw new NotSupportedException("Todos los materiales deben ser instancias");
			}
			render.sharedMaterials = shared;
			for (int num = 0; num < validos_TEMP.Count; num++)
			{
				validos_TEMP[num]?.OnUsed();
			}
			output(added);
		}

		private IEnumerator InstanciatorSingleRutine(MapaDeRopa.RopaData data, Animator anim, Action<GameObject, GameObject> output)
		{
			GameObject instancia = null;
			switch (data.comoInstanciar)
			{
			case MapaDeRopa.RopaData.InstanceOptions.todoElPrefab:
			{
				if (data.inGamePrefab != null)
				{
					instancia = UnityEngine.Object.Instantiate(data.inGamePrefab, anim.transform, worldPositionStays: false);
					if (string.IsNullOrEmpty(data.skinName))
					{
						data.SetSkinName(data.inGamePrefab);
					}
				}
				else
				{
					yield return Singleton<AdresablesInstanciador>.instance.Instanciate(data.prefabAddress, instanceNameIsAssetName: true, delegate(GameObject r)
					{
						instancia = r;
					}, anim.transform, false);
					if (instancia == null)
					{
						Debug.LogError("cant Instanciate: " + data.stringDisplayId);
						output(null, null);
						break;
					}
					if (string.IsNullOrEmpty(data.skinName))
					{
						data.SetSkinName(instancia);
					}
				}
				instancia.name = data.skinName;
				Transform instanciaArmature = null;
				Vector3 localPosFormInstance = default(Vector3);
				Quaternion localRotFormInstance = Quaternion.identity;
				if (!string.IsNullOrEmpty(data.armatureAddress.AssetGUID))
				{
					yield return Singleton<AdresablesInstanciador>.instance.Instanciate(data.armatureAddress, instanceNameIsAssetName: false, delegate(GameObject r)
					{
						instanciaArmature = r?.transform;
					}, instancia.transform, false);
					GameObject asset = null;
					yield return Singleton<AdresablesInstanciador>.instance.LoadParAsset(data.prefabAddress, delegate(GameObject a)
					{
						asset = a;
					});
					GameObject armatureAsset = null;
					yield return Singleton<AdresablesInstanciador>.instance.LoadParAsset(data.armatureAddress, delegate(GameObject a)
					{
						armatureAsset = a;
					});
					if (asset != null && armatureAsset != null)
					{
						localPosFormInstance = asset.transform.InverseTransformPoint(armatureAsset.transform.position);
						localRotFormInstance = Quaternion.Inverse(asset.transform.rotation) * armatureAsset.transform.rotation;
					}
					if (instanciaArmature != null && armatureAsset != null)
					{
						instanciaArmature.name = armatureAsset.name;
					}
					Singleton<AdresablesInstanciador>.instance.CheckRelease(data.prefabAddress);
					Singleton<AdresablesInstanciador>.instance.CheckRelease(data.armatureAddress);
					if (instanciaArmature != null)
					{
						Skin.MountToSkeleton(instancia, instanciaArmature);
					}
				}
				instancia.transform.localPosition = Vector3.zero;
				instancia.transform.localRotation = Quaternion.identity;
				instancia.transform.localScale = Vector3.one;
				if (instanciaArmature != null)
				{
					instanciaArmature.position = instancia.transform.TransformPoint(localPosFormInstance);
					instanciaArmature.rotation = instancia.transform.rotation * localRotFormInstance;
					instanciaArmature.localScale = Vector3.one;
				}
				output(instancia, instanciaArmature?.gameObject);
				break;
			}
			case MapaDeRopa.RopaData.InstanceOptions.soloSkinnedMeshRenderer:
				throw new NotSupportedException();
			case MapaDeRopa.RopaData.InstanceOptions.soloSkinnedMeshRendererGameObject:
				throw new NotSupportedException();
			default:
				Debug.LogError(data.comoInstanciar.ToString() + " no es soportado", this);
				output(null, null);
				break;
			}
		}

		public IEnumerator AddPiezaAsync<T_PiezaDeRopaAbstract>(Pieza piezaPrefab, Action<T_PiezaDeRopaAbstract> output, bool showLoadingScreen) where T_PiezaDeRopaAbstract : PiezaDeRopaBase
		{
			return AddPiezaAsync(piezaPrefab.ropaIDString, piezaPrefab.materiales, output, showLoadingScreen);
		}

		public IEnumerator AddPiezaAsync<T_PiezaDeRopaAbstract>(string ropaId, IReadOnlyList<SlotDeMaterialDeRopa> materiales, Action<T_PiezaDeRopaAbstract> output, bool showLoadingScreen) where T_PiezaDeRopaAbstract : PiezaDeRopaBase
		{
			while (!base.isStared)
			{
				yield return null;
			}
			if (string.IsNullOrWhiteSpace(ropaId))
			{
				Debug.LogError("no se puede añadir pieza de ropa con id zero", this);
				output?.Invoke(null);
				yield break;
			}
			Animator anim = character.bodyAnimator;
			if (anim == null)
			{
				Debug.LogError("anim null reference.", this);
				output?.Invoke(null);
				yield break;
			}
			ArmatureSkins armature = anim.GetComponentInParent<ArmatureSkins>();
			if (armature == null)
			{
				Debug.LogError("armature null reference.", this);
				output?.Invoke(null);
				yield break;
			}
			while (!AsyncSingleton<RopaParaAvatarUnificado>.instanceInitiated)
			{
				Debug.LogWarning("Waiting for RopaParaAvatarUnificado to init", this);
				yield return null;
			}
			IRopaParaAvatar instance = AsyncSingleton<RopaParaAvatarUnificado>.instance;
			if (instance == null)
			{
				Debug.LogError("instance de RopaParaAvatar singleton es null reference.", this);
				output?.Invoke(null);
				yield break;
			}
			MapaDeRopa.RopaData data = instance.ObtenerData(ropaId);
			if (data == null)
			{
				Debug.LogError("añadiendo ropa de id " + ropaId + " a " + anim.name + ", fallo. Pieza no esta en singleton de IDs", output?.Target as UnityEngine.Object);
				output?.Invoke(null);
				yield break;
			}
			if (showLoadingScreen)
			{
				m_hideLoadingPanel.valor.valor = false;
			}
			GameObject ropaInstanciada = null;
			GameObject armatureGOInstanciada = null;
			yield return InstanciatorSingleRutine(data, anim, delegate(GameObject r, GameObject a)
			{
				ropaInstanciada = r;
				armatureGOInstanciada = a;
			});
			if (ropaInstanciada == null)
			{
				Debug.LogError("no se pudo instanciar: " + ropaId, this);
				output?.Invoke(null);
				yield break;
			}
			SkinnedMeshRenderer componentInChildren = ropaInstanciada.GetComponentInChildren<SkinnedMeshRenderer>();
			ICharacterSkinMeshConfig characterSkinMeshConfig = anim.transform.GetComponentEnRoot<ICharacterSkinMeshConfig>();
			if (characterSkinMeshConfig == null)
			{
				characterSkinMeshConfig = default(DEF_CharacterMeshConfig);
			}
			List<ICustomClothingItemScript> customScripts = new List<ICustomClothingItemScript>();
			foreach (MapaDeRopa.RopaData.CustomScript customScript in data.customScripts)
			{
				try
				{
					Type type = Type.GetType(customScript.assemblyQualifiedName);
					if (type == null)
					{
						Singleton<ModalWindow>.instance.AcumularErrores("Could not load custom modding script of type " + customScript.assemblyQualifiedName);
						Debug.LogError("No se pudo cargar script de tipo: " + customScript.assemblyQualifiedName);
					}
					else if (!typeof(ICustomClothingItemScript).IsAssignableFrom(type))
					{
						Debug.LogError("Type : " + type.Name + " no implementa " + typeof(ICustomClothingItemScript).Name);
					}
					else
					{
						Component component = ropaInstanciada.AddComponent(type);
						customScripts.Add(component as ICustomClothingItemScript);
					}
				}
				catch (Exception exception)
				{
					Debug.LogException(exception, this);
				}
			}
			T_PiezaDeRopaAbstract nuevaPieza = armature.AddSkin((data.tipo?.type == null) ? typeof(PiezaDeRopa) : data.tipo.type, componentInChildren, data.skinConfig, changeTransform: false, skinEsRendererParent: false, characterSkinMeshConfig, delegate(T_PiezaDeRopaAbstract sk)
			{
				sk.InitPiezaDeRopa(data, armatureGOInstanciada?.transform, new GameObject[2] { ropaInstanciada, armatureGOInstanciada }, materiales, customScripts);
			}, data, armatureGOInstanciada?.transform);
			if (nuevaPieza == null)
			{
				m_hideLoadingPanel.valor.valor = true;
				Debug.LogError("añadiendo ropa de id " + ropaId + " a " + anim.name + ", fallo", this);
				output?.Invoke(null);
				yield break;
			}
			if (materiales != null && materiales.Count > 0)
			{
				List<SlotDeMaterialDeRopa> matAdded = null;
				yield return LoaderMaterialesRutine(materiales, nuevaPieza.skinnedMeshRenderer, delegate(List<SlotDeMaterialDeRopa> r)
				{
					matAdded = r;
				});
				int count = matAdded.Count;
				int count2 = materiales.Count;
				if (count != count2)
				{
					Debug.LogError("añadiendo materiales a " + anim.name + " con ropa de id a " + ropaId + " fallo en todos o algunos", this);
				}
				if (!m_piezasPuestasDeConjuntoMaterialesPorId.TryGetValue(ropaId, out var value))
				{
					value = new List<SlotDeMaterialDeRopa>();
					m_piezasPuestasDeConjuntoMaterialesPorId.Add(ropaId, value);
				}
				if (matAdded != null)
				{
					value.AddRange(matAdded);
				}
			}
			SetTessellationCongig(data, nuevaPieza);
			try
			{
				customScripts.ForEach(delegate(ICustomClothingItemScript cS)
				{
					cS.OnMaterialsAdded();
				});
			}
			catch (Exception exception2)
			{
				Debug.LogException(exception2, this);
			}
			m_piezasPuestas.Add(nuevaPieza);
			m_piezasPuestasPorId.Add(ropaId, nuevaPieza);
			Subscribe(nuevaPieza);
			OnPiezasChanged();
			m_hideLoadingPanel.valor.valor = true;
			if (base.isDestroyed)
			{
				RemovePieza(ropaId, destroy: true, out var _);
				output?.Invoke(null);
			}
			else
			{
				output?.Invoke(nuevaPieza);
				data.OnUsed();
			}
		}
	}
}
