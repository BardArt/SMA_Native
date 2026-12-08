using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Adresables.Runtime;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace Assets._ReusableScripts.CuchiCuchi.Characters
{
	public sealed class ControlladorDeMalePiel : AplicableBehaviour
	{
		public ValorDeColorHSV colorDePiel = new ValorDeColorHSV();

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_noLayeredFileds = new MaterialFieldsDeLayerIDs();

		[Header("Materiales")]
		[ReadOnlyUI]
		[SerializeField]
		private List<Material> m_materialesPiel = new List<Material>();

		[ReadOnlyUI]
		[SerializeField]
		private List<Material> m_materialesPielUnlit = new List<Material>();

		[ReadOnlyUI]
		[SerializeField]
		private List<Material> m_materialesPielInternal = new List<Material>();

		[ReadOnlyUI]
		[SerializeField]
		private Material m_PenisHeadMat;

		[ReadOnlyUI]
		[SerializeField]
		private Material m_PenisInnerMat;

		[ReadOnlyUI]
		[SerializeField]
		private List<Material> m_materialesTransparent = new List<Material>();

		private ICharacter m_character;

		private IPene m_pene;

		[ReadOnlyUI]
		[SerializeField]
		private Color m_mainColorDef;

		[ReadOnlyUI]
		[SerializeField]
		private Color m_mainColorPenisHeadDef;

		[ReadOnlyUI]
		[SerializeField]
		private Color m_mainColorPenisInnerDef;

		public const int defaultTextureDiffuseIndex = 0;

		[Header("Indices")]
		[SerializeField]
		[ReadOnlyUI]
		private int m_indexDeMainTexture = -1;

		private const float defaultIntenralsAlpha = 20f;

		private static readonly int s_SurfaceTypeId = Shader.PropertyToID("_SurfaceType");

		private static readonly int s_AlphaCutoffEnableId = Shader.PropertyToID("_AlphaCutoffEnable");

		private static readonly int s_AlphaCutoffId = Shader.PropertyToID("_AlphaCutoff");

		private static readonly int s_UseShadowThresholdId = Shader.PropertyToID("_UseShadowThreshold");

		private static readonly int s_AlphaCutoffShadowId = Shader.PropertyToID("_AlphaCutoffShadow");

		[NonSerialized]
		private readonly List<Material> m_materialesSuperficieDinamica = new List<Material>();

		private bool? m_usandoSuperficieTransparente;

		private LoadAssetAsyncQueueByIndex<Texture> m_toLoadTorzoNormal;

		private LoadAssetAsyncQueueByIndex<Texture> m_toLoadTorzoDiffuse;

		private int? m_ChangeSkinTexToIndexTemp;

		public int indexDeMainTexture => m_indexDeMainTexture;

		public int cantidadDeMainTexture => Singleton<ConjuntosDeMaterialesDeMalePiel>.instance.Count;

		public MapaDeConjuntosDeMaterialesDePielMasculinos.Conjunto currentConjunto
		{
			get
			{
				if (!Singleton<ConjuntosDeMaterialesDeMalePiel>.instance.conjuntos.ContieneIndexReadOnly(indexDeMainTexture))
				{
					return null;
				}
				return Singleton<ConjuntosDeMaterialesDeMalePiel>.instance.conjuntos[indexDeMainTexture];
			}
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<ICharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (!m_character.apareienciaFisicaLoaded)
			{
				yield return null;
			}
			int intentos = 10;
			WaitForSeconds w = new WaitForSeconds(0.05f);
			List<IPene> m_penes = new List<IPene>();
			do
			{
				yield return w;
				this.GetComponentsEnRoot(includeInactive: true, m_penes);
				intentos--;
			}
			while (m_penes.Count < 2 && intentos > 0);
			for (int i = 0; i < m_penes.Count; i++)
			{
				if (!m_penes[i].isStared)
				{
					yield return null;
				}
			}
			StartAddressables();
			Animator bodyAnimator = m_character.bodyAnimator;
			MapaDeMaterialesDeMaleQueSonPiel instance = MapaSingleton<MapaDeMaterialesDeMaleQueSonPiel>.instance;
			foreach (MapaDeMaterialesDeMaleQueSonPiel.Par materialesDeSkin in instance.materialesDeSkins)
			{
				Material material = null;
				ControlladorDeFemalePiel.LoadMaterial(materialesDeSkin, bodyAnimator, this, ref material);
				if ((bool)material)
				{
					m_materialesPiel.Add(material);
				}
			}
			ControlladorDeFemalePiel.LoadMaterial(instance.penisHead, bodyAnimator, this, ref m_PenisHeadMat);
			ControlladorDeFemalePiel.LoadMaterial(instance.penisInner, bodyAnimator, this, ref m_PenisInnerMat);
			foreach (MapaDeMaterialesDeMaleQueSonPiel.Par item in instance.materialesDeSkinsUnlit)
			{
				Material material2 = null;
				ControlladorDeFemalePiel.LoadMaterial(item, bodyAnimator, this, ref material2);
				if ((bool)material2)
				{
					m_materialesPielUnlit.Add(material2);
				}
			}
			foreach (MapaDeMaterialesDeMaleQueSonPiel.Par item2 in instance.materialesDeSkinsInternal)
			{
				Material material3 = null;
				ControlladorDeFemalePiel.LoadMaterial(item2, bodyAnimator, this, ref material3);
				if ((bool)material3)
				{
					m_materialesPielInternal.Add(material3);
				}
			}
			foreach (MapaDeMaterialesDeMaleQueSonTransparent.Par materialesDeSkin2 in MapaSingleton<MapaDeMaterialesDeMaleQueSonTransparent>.instance.materialesDeSkins)
			{
				Material material4 = null;
				ControlladorDeFemalePiel.LoadMaterial(materialesDeSkin2, bodyAnimator, this, ref material4);
				if ((bool)material4)
				{
					m_materialesTransparent.Add(material4);
					if (EsMaterialSuperficieDinamica(material4))
					{
						m_materialesSuperficieDinamica.Add(material4);
					}
				}
			}
			MapaDeMaterialFields mapaDeMaterialFields = Singleton<MaterialesFieldsNombres>.instance.Obtener();
			m_noLayeredFileds.Load(mapaDeMaterialFields.noLayered);
			LoadDefaults();
			ActualizarPiel();
		}

		protected override void AfterStartUnityEvent()
		{
			base.AfterStartUnityEvent();
			AfterStartAddressables();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			if (m_usandoSuperficieTransparente == true)
			{
				ActualizarModoSuperficie(transparente: false);
			}
			base.OnDestroyUnityEvent(quitting);
			DestroyAddressables();
		}

		private void LoadDefaults()
		{
			Color promedioColor = ValoresFlotantesMateriales.GetPromedioColor(m_materialesPiel, m_noLayeredFileds.textureColor, this);
			Color promedioColor2 = ValoresFlotantesMateriales.GetPromedioColor(m_materialesTransparent, m_noLayeredFileds.textureColor, this);
			m_mainColorDef = promedioColor;
			m_mainColorDef.a = promedioColor2.a;
			colorDePiel.InitBase(m_mainColorDef);
			if (m_PenisHeadMat != null)
			{
				m_mainColorPenisHeadDef = ValoresFlotantesMateriales.GetColor(m_PenisHeadMat, m_noLayeredFileds.textureColor, this);
			}
			else
			{
				m_mainColorPenisHeadDef = Color.black;
			}
			if (m_PenisInnerMat != null)
			{
				m_mainColorPenisInnerDef = ValoresFlotantesMateriales.GetColor(m_PenisInnerMat, m_noLayeredFileds.textureColor, this);
			}
			else
			{
				m_mainColorPenisInnerDef = Color.black;
			}
			m_indexDeMainTexture = 0;
			if (m_indexDeMainTexture < 0)
			{
				Debug.LogError("mapa de conjuntos de texturas de piel no contiene la textura actual, se reiniciara", this);
				m_indexDeMainTexture = 0;
			}
		}

		public void ActualizarPiel()
		{
			ActualizarColor();
			ActualizarTransparencia();
		}

		public void ActualizarTransparencia()
		{
			Color colorCalculado = colorDePiel.colorCalculado;
			ActualizarModoSuperficie(colorCalculado.a < 0.999f);
			for (int i = 0; i < m_materialesTransparent.Count; i++)
			{
				ValoresFlotantesMateriales.SetAlpha(m_materialesTransparent[i], m_noLayeredFileds.textureColor, colorCalculado.a, this);
			}
			float valor = 0.2f * colorCalculado.a;
			for (int j = 0; j < m_materialesPielInternal.Count; j++)
			{
				ValoresFlotantesMateriales.SetAlpha(m_materialesPielInternal[j], m_noLayeredFileds.textureColor, valor, this);
			}
		}

		private static bool EsMaterialSuperficieDinamica(Material material)
		{
			if (material == null || !material.HasProperty(s_SurfaceTypeId))
			{
				return false;
			}
			if (material.HasProperty(s_AlphaCutoffId) && material.GetFloat(s_AlphaCutoffId) > 0.001f)
			{
				return false;
			}
			return true;
		}

		private void ActualizarModoSuperficie(bool transparente)
		{
			if (m_usandoSuperficieTransparente.HasValue && m_usandoSuperficieTransparente.Value == transparente)
			{
				return;
			}
			m_usandoSuperficieTransparente = transparente;
			for (int i = 0; i < m_materialesSuperficieDinamica.Count; i++)
			{
				Material material = m_materialesSuperficieDinamica[i];
				if (material == null)
				{
					continue;
				}
				if (material.HasProperty(s_AlphaCutoffEnableId))
				{
					material.SetFloat(s_AlphaCutoffEnableId, transparente ? 1f : 0f);
				}
				if (material.HasProperty(s_UseShadowThresholdId))
				{
					material.SetFloat(s_UseShadowThresholdId, transparente ? 1f : 0f);
				}
				if (material.HasProperty(s_AlphaCutoffShadowId))
				{
					material.SetFloat(s_AlphaCutoffShadowId, 0.95f);
				}
				HDMaterial.SetSurfaceType(material, transparente);
				if (transparente)
				{
					HDMaterial.SetRenderingPass(material, HDMaterial.RenderingPass.BeforeRefraction);
					HDMaterial.ValidateMaterial(material);
				}
			}
		}

		public void ActualizarColor()
		{
			Color colorCalculado = colorDePiel.colorCalculado;
			ValoresFlotantesMateriales.Set(m_materialesPiel, m_noLayeredFileds.textureColor, colorCalculado, this);
			Color color = colorCalculado;
			color.a = 1f;
			ValoresFlotantesMateriales.Set(m_materialesPielUnlit, m_noLayeredFileds.textureColorUnlit, color, this);
			Color color2 = colorCalculado;
			color2.a = 0.2f * colorCalculado.a;
			ValoresFlotantesMateriales.Set(m_materialesPielInternal, m_noLayeredFileds.textureColor, color2, this);
			Color color3 = Color.Lerp(m_mainColorPenisHeadDef, colorCalculado, 0.55f);
			color3.a = colorCalculado.a;
			Color color4 = Color.Lerp(m_mainColorPenisInnerDef, colorCalculado, 0.75f);
			color4.a = colorCalculado.a;
			if (m_PenisHeadMat != null)
			{
				ValoresFlotantesMateriales.Set(m_PenisHeadMat, m_noLayeredFileds.textureColor, color3, this);
			}
			if (m_PenisInnerMat != null)
			{
				ValoresFlotantesMateriales.Set(m_PenisInnerMat, m_noLayeredFileds.textureColor, color4, this);
			}
		}

		private void StartAddressables()
		{
			m_toLoadTorzoNormal = new LoadAssetAsyncQueueByIndex<Texture>(Singleton<ConjuntosDeMaterialesDeMalePiel>.instance.torzoNormalAdresable);
			m_toLoadTorzoDiffuse = new LoadAssetAsyncQueueByIndex<Texture>(Singleton<ConjuntosDeMaterialesDeMalePiel>.instance.torzoDiffuseAdresable);
			m_toLoadTorzoNormal.completed += m_toLoadTorzoNormal_completed;
			m_toLoadTorzoDiffuse.completed += m_toLoadTorzoDiffuse_completed;
		}

		private void AfterStartAddressables()
		{
			if (m_ChangeSkinTexToIndexTemp.HasValue)
			{
				ChangeSkinTexTo(m_ChangeSkinTexToIndexTemp.Value);
			}
		}

		private void DestroyAddressables()
		{
			if (m_toLoadTorzoNormal != null)
			{
				m_toLoadTorzoNormal.completed -= m_toLoadTorzoNormal_completed;
				m_toLoadTorzoNormal.Dispose();
				m_toLoadTorzoNormal = null;
			}
			if (m_toLoadTorzoDiffuse != null)
			{
				m_toLoadTorzoDiffuse.completed -= m_toLoadTorzoDiffuse_completed;
				m_toLoadTorzoDiffuse.Dispose();
				m_toLoadTorzoDiffuse = null;
			}
		}

		public void ChangeSkinTexTo(int index)
		{
			if (!base.isStared)
			{
				m_ChangeSkinTexToIndexTemp = index;
				return;
			}
			try
			{
				m_toLoadTorzoNormal.EnQueue(index);
				m_toLoadTorzoDiffuse.EnQueue(index);
			}
			catch (Exception)
			{
				throw;
			}
		}

		private void m_toLoadTorzoNormal_completed(Texture obj, int index)
		{
			m_indexDeMainTexture = index;
			switch (Singleton<MaterialesFieldsNombres>.instance.tipo)
			{
			case MaterialesFieldsNombres.Tipo.uber:
				throw new NotImplementedException();
			case MaterialesFieldsNombres.Tipo.hdrp:
				Singleton<ConjuntosDeMaterialesDeMalePiel>.instance.LoadTorzo(index, m_character.bodyAnimator, obj, m_noLayeredFileds.normalTexture);
				break;
			default:
				throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString());
			}
		}

		private void m_toLoadTorzoDiffuse_completed(Texture obj, int index)
		{
			m_indexDeMainTexture = index;
			switch (Singleton<MaterialesFieldsNombres>.instance.tipo)
			{
			case MaterialesFieldsNombres.Tipo.uber:
				throw new NotImplementedException();
			case MaterialesFieldsNombres.Tipo.hdrp:
				Singleton<ConjuntosDeMaterialesDeMalePiel>.instance.LoadTorzo(index, m_character.bodyAnimator, obj, m_noLayeredFileds.texture);
				break;
			default:
				throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString());
			}
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "ActualizarPiel"
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			ActualizarPiel();
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Change Textura Piel Next"
			};
		}

		protected sealed override void OnAplicar3()
		{
			base.OnAplicar2();
			ChangeSkinTexTo(cantidadDeMainTexture.NextIndexSafe(m_indexDeMainTexture));
		}
	}
}
