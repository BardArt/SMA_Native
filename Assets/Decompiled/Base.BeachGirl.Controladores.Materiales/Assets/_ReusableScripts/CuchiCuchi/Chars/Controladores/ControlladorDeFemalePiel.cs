using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.BeachGirl.Controladores.Shapes.Runtime;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Adresables.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Globales;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Controladores
{
	public sealed class ControlladorDeFemalePiel : AplicableBehaviour
	{
		[Serializable]
		public class MaterialesDePiel : IFemalePiel<Material>
		{
			public Material body;

			public Material head;

			public Material labios;

			public Material pezones;

			public Material vag;

			public Material anus;

			Material IFemalePiel<Material>.head
			{
				get
				{
					return head;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			Material IFemalePiel<Material>.labios
			{
				get
				{
					return labios;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			Material IFemalePiel<Material>.body
			{
				get
				{
					return body;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			Material IFemalePiel<Material>.pezones
			{
				get
				{
					return pezones;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			Material IFemalePiel<Material>.vag
			{
				get
				{
					return vag;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			Material IFemalePiel<Material>.anus
			{
				get
				{
					return anus;
				}
				set
				{
					throw new NotImplementedException();
				}
			}
		}

		[Serializable]
		public class ValorFlotante : Assets.ValorFlotante
		{
		}

		[Serializable]
		public class ValorFlotanteDoble : Assets.ValorFlotanteDoble
		{
		}

		[Serializable]
		public class WeightFlotante : Assets.WeightFlotante
		{
		}

		[Serializable]
		public class WeightFlotanteBaseLibre : Assets.WeightFlotanteBaseLibre
		{
		}

		[Serializable]
		public class ValorDeColorHSV : Assets.ValorDeColorHSV
		{
		}

		[Serializable]
		public class ParParInfo
		{
			public MapaDeMaterialesDeFemaleQueSonPiel.Par a;

			public MapaDeMaterialesDeFemaleQueSonPiel.Par b;
		}

		public const int defaultTexturePezonesIndex = 0;

		[Header("Indices")]
		[SerializeField]
		private int m_indexDePezonesTexture = -1;

		private LoadAssetAsyncQueueByIndexSimple<Texture> m_LoaderPezonesDiffuse;

		private LoadAssetAsyncQueueByIndexSimple<Texture> m_LoaderPezonesNormal;

		[ReadOnlyUI]
		[SerializeField]
		private MapaSingletonDeFemalePezonesTextures.Conjunto m_currentConjuntoDePezones;

		private List<ValorFlotanteBaseLibre> m_valoresDeShapePezones = new List<ValorFlotanteBaseLibre>();

		public const int defaultTextureDiffuseIndex = 0;

		public ParParInfo dientesInfo = new ParParInfo();

		public ParParInfo nailsInfo = new ParParInfo();

		public MapaDeMaterialesDeFemaleQueSonPiel.Par anusInternalsInfo = new MapaDeMaterialesDeFemaleQueSonPiel.Par();

		public MapaDeMaterialesDeFemaleQueSonPiel.Par vagInternalsInfo = new MapaDeMaterialesDeFemaleQueSonPiel.Par();

		private ICharacter m_character;

		[Obsolete]
		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsIDs m_fileds = new MaterialFieldsIDs();

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_noLayeredFileds = new MaterialFieldsDeLayerIDs();

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_fileds1 = new MaterialFieldsDeLayerIDs();

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_fileds2 = new MaterialFieldsDeLayerIDs();

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_fileds3 = new MaterialFieldsDeLayerIDs();

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_fileds4 = new MaterialFieldsDeLayerIDs();

		[Header("Materiales")]
		[ReadOnlyUI]
		[SerializeField]
		private List<Material> m_materialesPiel = new List<Material>();

		[ReadOnlyUI]
		[SerializeField]
		private Material m_labiosMaterial;

		[ReadOnlyUI]
		[SerializeField]
		private Material m_pezonesMaterial;

		[ReadOnlyUI]
		[SerializeField]
		private Material m_vagMaterial;

		[ReadOnlyUI]
		[SerializeField]
		private Material m_anusMaterial;

		[ReadOnlyUI]
		[SerializeField]
		private Material m_dientesMaterialInf;

		[ReadOnlyUI]
		[SerializeField]
		private Material m_dientesMaterialSup;

		[ReadOnlyUI]
		[SerializeField]
		private Material m_fingerNailsMaterial;

		[ReadOnlyUI]
		[SerializeField]
		private Material m_toeNailsMaterial;

		[ReadOnlyUI]
		[SerializeField]
		private Material m_vagInternalsMaterial;

		[ReadOnlyUI]
		[SerializeField]
		private Material m_anusInternalsMaterial;

		[NonSerialized]
		[Header("Valores")]
		[Obsolete("Usar el especifico")]
		public ValorFlotante normal;

		public WeightFlotante oclusion = new WeightFlotante();

		public ValorDeColorHSV colorDePiel = new ValorDeColorHSV();

		public ValorDeColorHSV colorDeLabios = new ValorDeColorHSV();

		public ValorDeColorHSV colorDePezones = new ValorDeColorHSV();

		public ValorDeColorHSV colorDeVag = new ValorDeColorHSV();

		public ValorDeColorHSV colorDeAnus = new ValorDeColorHSV();

		public ValorDeColorHSV colorDeDientes = new ValorDeColorHSV();

		public ValorDeColorHSV colorDeFingerNails = new ValorDeColorHSV();

		public ValorDeColorHSV colorDeToeNails = new ValorDeColorHSV();

		public ValorDeColorHSV colorDeVagInternals = new ValorDeColorHSV();

		public ValorDeColorHSV colorDeAnusInternals = new ValorDeColorHSV();

		[Header("Indices")]
		[SerializeField]
		[ReadOnlyUI]
		private int m_indexDeMainTexture = -1;

		private ModificadorDeFloat m_modificadorSegunValueDePiel_ValueLabios;

		private ModificadorDeFloat m_modificadorSegunValueDePiel_ValuePezones;

		private ModificadorDeFloat m_modificadorSegunValueDePiel_ValueVag;

		private ModificadorDeFloat m_modificadorSegunValueDePiel_ValueAnus;

		private LoadAssetAsyncQueueByIndex<Texture> m_toLoadHeadDiffuse;

		private LoadAssetAsyncQueueByIndex<Texture> m_toLoadTorzoDiffuse;

		private int? m_ChangeSkinTexToIndexTemp;

		public int cantidadDeTexturasPezones => MapaSingleton<MapaSingletonDeFemalePezonesTextures>.instance.Count;

		public int indexDePezonesTexture => m_indexDePezonesTexture;

		public MapaSingletonDeFemalePezonesTextures.Conjunto currentConjuntoDePezones => m_currentConjuntoDePezones;

		private float modificadorDeLabiosAlpha => Singleton<MaterialesFieldsNombres>.instance.tipo switch
		{
			MaterialesFieldsNombres.Tipo.uber => 1f, 
			MaterialesFieldsNombres.Tipo.hdrp => 0.07f, 
			_ => throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString()), 
		};

		private bool aplicarNormalFurezaATodosLosLayers => Singleton<MaterialesFieldsNombres>.instance.tipo switch
		{
			MaterialesFieldsNombres.Tipo.uber => false, 
			MaterialesFieldsNombres.Tipo.hdrp => true, 
			_ => throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString()), 
		};

		private bool aplicarOclusionFurezaATodosLosLayers => Singleton<MaterialesFieldsNombres>.instance.tipo switch
		{
			MaterialesFieldsNombres.Tipo.uber => false, 
			MaterialesFieldsNombres.Tipo.hdrp => true, 
			_ => throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString()), 
		};

		private bool invertirOclusion => Singleton<MaterialesFieldsNombres>.instance.tipo switch
		{
			MaterialesFieldsNombres.Tipo.uber => false, 
			MaterialesFieldsNombres.Tipo.hdrp => true, 
			_ => throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString()), 
		};

		public int indexDeMainTexture => m_indexDeMainTexture;

		public int cantidadDeMainTexture => Singleton<ConjuntosDeMaterialesDeFemalePiel>.instance.Count;

		public MapaDeConjuntosDeMaterialesDePielFemeninos.Conjunto currentConjunto
		{
			get
			{
				if (!Singleton<ConjuntosDeMaterialesDeFemalePiel>.instance.conjuntos.ContieneIndexReadOnly(indexDeMainTexture))
				{
					return null;
				}
				return Singleton<ConjuntosDeMaterialesDeFemalePiel>.instance.conjuntos[indexDeMainTexture];
			}
		}

		public Color colorDeLabiosSinModificaciones
		{
			get
			{
				m_modificadorSegunValueDePiel_ValueLabios.TryRemoverDeOwner(limpiarOwner: false);
				try
				{
					return colorDeLabios.colorCalculadoAlphaNormalizado;
				}
				finally
				{
					m_modificadorSegunValueDePiel_ValueLabios.TryLoadToOwner();
				}
			}
		}

		public Color colorDePezonesSinModificaciones
		{
			get
			{
				m_modificadorSegunValueDePiel_ValuePezones.TryRemoverDeOwner(limpiarOwner: false);
				try
				{
					return colorDePezones.colorCalculadoAlphaNormalizado;
				}
				finally
				{
					m_modificadorSegunValueDePiel_ValuePezones.TryLoadToOwner();
				}
			}
		}

		public Color colorDeVagSinModificaciones
		{
			get
			{
				m_modificadorSegunValueDePiel_ValueVag.TryRemoverDeOwner(limpiarOwner: false);
				try
				{
					return colorDeVag.colorCalculadoAlphaNormalizado;
				}
				finally
				{
					m_modificadorSegunValueDePiel_ValueVag.TryLoadToOwner();
				}
			}
		}

		public Color colorDeAnusSinModificaciones
		{
			get
			{
				m_modificadorSegunValueDePiel_ValueAnus.TryRemoverDeOwner(limpiarOwner: false);
				try
				{
					return colorDeAnus.colorCalculadoAlphaNormalizado;
				}
				finally
				{
					m_modificadorSegunValueDePiel_ValueAnus.TryLoadToOwner();
				}
			}
		}

		public event Action<ControlladorDeFemalePiel> pezonesTextureUpdated;

		public event Action colorDePielUpdated;

		public void ChangePezonesTexturesTo(int index)
		{
			m_LoaderPezonesDiffuse.ChangeTo(index);
			m_LoaderPezonesNormal.ChangeTo(index);
		}

		private void RemoveAllPezonShapes()
		{
			for (int i = 0; i < m_valoresDeShapePezones.Count; i++)
			{
				m_valoresDeShapePezones[i]?.SetBase(0f);
			}
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_indexDePezonesTexture = 0;
			ClampRange range = colorDeLabios.alpha.range;
			range.maxValue = modificadorDeLabiosAlpha;
			colorDeLabios.alpha.range = range;
			colorDeLabios.alpha.ObtenerModificadorNotNull(this).valor.valor = modificadorDeLabiosAlpha;
			ClampRange range2 = colorDePezones.alpha.range;
			range2.maxValue = 0.04f;
			colorDePezones.alpha.range = range2;
			colorDePezones.alpha.ObtenerModificadorNotNull(this).valor.valor = 0.04f;
			ControlladorDeShapeDeTipoDePezones componentEnRoot = this.GetComponentEnRoot<ControlladorDeShapeDeTipoDePezones>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("m_controlladorDeShapes", "m_controlladorDeShapes null reference.");
			}
			if (!componentEnRoot.isAwaken)
			{
				componentEnRoot.ManualAwake();
			}
			IReadOnlyList<string> shapesDeConjuntos = MapaSingleton<MapaSingletonDeFemalePezonesTextures>.instance.shapesDeConjuntos;
			for (int i = 0; i < shapesDeConjuntos.Count; i++)
			{
				string text = shapesDeConjuntos[i];
				if (string.IsNullOrEmpty(text))
				{
					m_valoresDeShapePezones.Add(null);
					continue;
				}
				string shapeName = MapaSingleton<MapaDeFemaleBlendShapes>.instance.ObtenerValorDeField(text);
				m_valoresDeShapePezones.Add(componentEnRoot.GetModificablesDeShape(shapeName));
			}
			m_character = GetComponentInParent<ICharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_character.loadingApareienciaFisica += M_character_loadingApareienciaFisica;
		}

		private void M_character_loadingApareienciaFisica(ICharacter obj)
		{
			StartAddressables();
			m_LoaderPezonesDiffuse = new LoadAssetAsyncQueueByIndexSimple<Texture>();
			m_LoaderPezonesNormal = new LoadAssetAsyncQueueByIndexSimple<Texture>();
			m_LoaderPezonesDiffuse.Init(MapaSingleton<MapaSingletonDeFemalePezonesTextures>.instance.diffuses, delegate(Texture tex, int i)
			{
				m_indexDePezonesTexture = i;
				MapaSingletonDeFemalePezonesTextures.Load(m_character.bodyAnimator, tex, m_fileds2.texture);
				m_currentConjuntoDePezones = MapaSingleton<MapaSingletonDeFemalePezonesTextures>.instance.conjuntos[i];
				RemoveAllPezonShapes();
				if (m_valoresDeShapePezones.ContieneIndex(m_indexDePezonesTexture))
				{
					m_valoresDeShapePezones[m_indexDePezonesTexture]?.SetBase(100f);
				}
				this.pezonesTextureUpdated?.Invoke(this);
			});
			m_LoaderPezonesNormal.Init(MapaSingleton<MapaSingletonDeFemalePezonesTextures>.instance.normales, delegate(Texture tex, int i)
			{
				m_indexDePezonesTexture = i;
				MapaSingletonDeFemalePezonesTextures.Load(m_character.bodyAnimator, tex, m_fileds2.normalTexture);
				m_currentConjuntoDePezones = MapaSingleton<MapaSingletonDeFemalePezonesTextures>.instance.conjuntos[i];
			});
			m_modificadorSegunValueDePiel_ValueLabios = colorDeLabios.value.ObtenerModificadorNotNull(this);
			m_modificadorSegunValueDePiel_ValuePezones = colorDePezones.value.ObtenerModificadorNotNull(this);
			m_modificadorSegunValueDePiel_ValueVag = colorDeVag.value.ObtenerModificadorNotNull(this);
			m_modificadorSegunValueDePiel_ValueAnus = colorDeAnus.value.ObtenerModificadorNotNull(this);
			Animator bodyAnimator = m_character.bodyAnimator;
			MapaDeMaterialFields mapaDeMaterialFields = Singleton<MaterialesFieldsNombres>.instance.Obtener();
			MapaDeMaterialesDeFemaleQueSonPiel instance = MapaSingleton<MapaDeMaterialesDeFemaleQueSonPiel>.instance;
			foreach (MapaDeMaterialesDeFemaleQueSonPiel.Par materialesDeSkin in instance.materialesDeSkins)
			{
				Material material = null;
				LoadMaterial(materialesDeSkin, bodyAnimator, this, ref material);
				if ((bool)material)
				{
					m_materialesPiel.Add(material);
				}
			}
			LoadMaterial(instance.labios, bodyAnimator, this, ref m_labiosMaterial);
			LoadMaterial(instance.pezones, bodyAnimator, this, ref m_pezonesMaterial);
			LoadMaterial(instance.vag, bodyAnimator, this, ref m_vagMaterial);
			LoadMaterial(instance.anus, bodyAnimator, this, ref m_anusMaterial);
			LoadMaterial(dientesInfo.a, bodyAnimator, this, ref m_dientesMaterialSup);
			LoadMaterial(dientesInfo.b, bodyAnimator, this, ref m_dientesMaterialInf);
			LoadMaterial(nailsInfo.a, bodyAnimator, this, ref m_fingerNailsMaterial);
			LoadMaterial(nailsInfo.b, bodyAnimator, this, ref m_toeNailsMaterial);
			LoadMaterial(vagInternalsInfo, bodyAnimator, this, ref m_vagInternalsMaterial);
			LoadMaterial(anusInternalsInfo, bodyAnimator, this, ref m_anusInternalsMaterial);
			m_noLayeredFileds.Load(mapaDeMaterialFields.noLayered);
			m_fileds1.Load(mapaDeMaterialFields.layer1);
			m_fileds2.Load(mapaDeMaterialFields.layer2);
			m_fileds3.Load(mapaDeMaterialFields.layer3);
			m_fileds4.Load(mapaDeMaterialFields.layer4);
			LoadDefaults();
			ActualizarPiel();
			AfterStartAddressables();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			DestroyAddressables();
			RemoveAllPezonShapes();
		}

		private void StartAddressables()
		{
			m_toLoadHeadDiffuse = new LoadAssetAsyncQueueByIndex<Texture>(Singleton<ConjuntosDeMaterialesDeFemalePiel>.instance.headDiffuseAdresable);
			m_toLoadTorzoDiffuse = new LoadAssetAsyncQueueByIndex<Texture>(Singleton<ConjuntosDeMaterialesDeFemalePiel>.instance.torzoDiffuseAdresable);
			m_toLoadHeadDiffuse.completed += M_toLoadHeadDiffuse_completed;
			m_toLoadTorzoDiffuse.completed += M_toLoadBodyDiffuse_completed;
		}

		private void AfterStartAddressables()
		{
			if (m_ChangeSkinTexToIndexTemp.HasValue)
			{
				ChangeDiffuseTo(m_ChangeSkinTexToIndexTemp.Value);
			}
		}

		private void DestroyAddressables()
		{
			if (m_toLoadHeadDiffuse != null)
			{
				m_toLoadHeadDiffuse.completed -= M_toLoadHeadDiffuse_completed;
				m_toLoadHeadDiffuse.Dispose();
				m_toLoadHeadDiffuse = null;
			}
			if (m_toLoadTorzoDiffuse != null)
			{
				m_toLoadTorzoDiffuse.completed -= M_toLoadBodyDiffuse_completed;
				m_toLoadTorzoDiffuse.Dispose();
				m_toLoadTorzoDiffuse = null;
			}
		}

		public void ChangeDiffuseTo(int index)
		{
			if (!base.isStared)
			{
				m_ChangeSkinTexToIndexTemp = index;
				return;
			}
			try
			{
				m_toLoadHeadDiffuse.EnQueue(index);
				m_toLoadTorzoDiffuse.EnQueue(index);
			}
			catch (Exception)
			{
				throw;
			}
		}

		private void M_toLoadHeadDiffuse_completed(Texture obj, int index)
		{
			m_indexDeMainTexture = index;
			switch (Singleton<MaterialesFieldsNombres>.instance.tipo)
			{
			case MaterialesFieldsNombres.Tipo.uber:
				Singleton<ConjuntosDeMaterialesDeFemalePiel>.instance.LoadHead(index, m_character.bodyAnimator, obj, new int[1] { m_fileds1.texture });
				break;
			case MaterialesFieldsNombres.Tipo.hdrp:
				Singleton<ConjuntosDeMaterialesDeFemalePiel>.instance.LoadHead(index, m_character.bodyAnimator, obj, new int[1] { m_fileds1.texture });
				break;
			default:
				throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString());
			}
		}

		private void M_toLoadBodyDiffuse_completed(Texture obj, int index)
		{
			m_indexDeMainTexture = index;
			switch (Singleton<MaterialesFieldsNombres>.instance.tipo)
			{
			case MaterialesFieldsNombres.Tipo.uber:
				Singleton<ConjuntosDeMaterialesDeFemalePiel>.instance.LoadTorzo(index, m_character.bodyAnimator, obj, new int[1] { m_fileds1.texture });
				break;
			case MaterialesFieldsNombres.Tipo.hdrp:
				Singleton<ConjuntosDeMaterialesDeFemalePiel>.instance.LoadTorzo(index, m_character.bodyAnimator, obj, new int[1] { m_fileds2.texture }, new HashSet<string> { "cuerpo", "pezones" });
				Singleton<ConjuntosDeMaterialesDeFemalePiel>.instance.LoadTorzo(index, m_character.bodyAnimator, obj, new int[1] { m_fileds1.texture });
				break;
			default:
				throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString());
			}
		}

		private void LoadDefaults()
		{
			float num = ValoresFlotantesMateriales.GetPromedioFloat(m_materialesPiel, m_fileds1.oclusionMin, this);
			Color promedioColor = ValoresFlotantesMateriales.GetPromedioColor(m_materialesPiel, m_fileds1.textureColor, this);
			if (invertirOclusion)
			{
				num = 1f - Mathf.Clamp01(num);
			}
			oclusion.InitBase(num);
			colorDePiel.InitBase(promedioColor);
			ValoresFlotantesMateriales.LoadDefaultColor(m_labiosMaterial, m_fileds2.textureColor, colorDeLabios, this);
			ValoresFlotantesMateriales.LoadDefaultColor(m_pezonesMaterial, m_fileds2.textureColor, colorDePezones, this);
			ValoresFlotantesMateriales.LoadDefaultColor(m_vagMaterial, m_fileds2.textureColor, colorDeVag, this);
			ValoresFlotantesMateriales.LoadDefaultColor(m_anusMaterial, m_fileds2.textureColor, colorDeAnus, this);
			ValoresFlotantesMateriales.LoadDefaultColor(m_dientesMaterialSup, m_noLayeredFileds.textureColor, colorDeDientes, this);
			ValoresFlotantesMateriales.LoadDefaultColor(m_fingerNailsMaterial, m_noLayeredFileds.textureColor, colorDeFingerNails, this);
			ValoresFlotantesMateriales.LoadDefaultColor(m_toeNailsMaterial, m_noLayeredFileds.textureColor, colorDeToeNails, this);
			ValoresFlotantesMateriales.LoadDefaultColor(m_vagInternalsMaterial, m_fileds2.textureColor, colorDeVagInternals, this);
			ValoresFlotantesMateriales.LoadDefaultColor(m_anusInternalsMaterial, m_fileds2.textureColor, colorDeAnusInternals, this);
			colorDeLabios.alpha.SetBase(colorDeLabios.alpha.@base / modificadorDeLabiosAlpha);
			m_indexDeMainTexture = 0;
			if (m_indexDeMainTexture < 0)
			{
				Debug.LogError("mapa de conjuntos de texturas de piel no contiene la textura actual, se reiniciara", this);
				m_indexDeMainTexture = 0;
			}
			m_indexDePezonesTexture = -1;
		}

		public void ActualizarPiel()
		{
			ActualizarColorLabios();
			ActualizarColorPezones();
			ActualizarColorVag();
			ActualizarColorAnus();
			ActualizarColorDientes();
			ActualizarColorFingerNails();
			ActualizarColorToeNails();
			ActualizarOclusion();
			ActualizarColorPrincipal();
		}

		public void ActualizarColorFingerNails()
		{
			Color colorCalculado = colorDeFingerNails.colorCalculado;
			ValoresFlotantesMateriales.Set(m_fingerNailsMaterial, m_noLayeredFileds.textureColor, colorCalculado, this);
		}

		public void ActualizarColorToeNails()
		{
			Color colorCalculado = colorDeToeNails.colorCalculado;
			ValoresFlotantesMateriales.Set(m_toeNailsMaterial, m_noLayeredFileds.textureColor, colorCalculado, this);
		}

		public void ActualizarColorDientes()
		{
			Color colorCalculado = colorDeDientes.colorCalculado;
			ValoresFlotantesMateriales.Set(m_dientesMaterialSup, m_noLayeredFileds.textureColor, colorCalculado, this);
			ValoresFlotantesMateriales.Set(m_dientesMaterialInf, m_noLayeredFileds.textureColor, colorCalculado, this);
		}

		public void ActualizarColorLabios()
		{
			m_modificadorSegunValueDePiel_ValueLabios.valor.valor = Mathf.Lerp(0.33f, 1f, colorDePiel.value.@base);
			ValoresFlotantesMateriales.Set(m_labiosMaterial, m_fileds2.textureColor, colorDeLabios.colorCalculado, this);
		}

		public void ActualizarColorPezones()
		{
			m_modificadorSegunValueDePiel_ValuePezones.valor.valor = Mathf.Lerp(0.25f, 1f, colorDePiel.value.@base);
			ValoresFlotantesMateriales.Set(m_pezonesMaterial, m_fileds2.textureColor, colorDePezones.colorCalculado, this);
		}

		public void ActualizarColorVag()
		{
			m_modificadorSegunValueDePiel_ValueVag.valor.valor = Mathf.Lerp(0.25f, 1f, colorDePiel.value.@base);
			ValoresFlotantesMateriales.Set(m_vagMaterial, m_fileds2.textureColor, colorDeVag.colorCalculado, this);
			ValoresFlotantesMateriales.Set(m_vagInternalsMaterial, m_fileds1.textureColor, colorDeVag.colorCalculado, this);
			Color color = Color.Lerp(colorDeVag.colorCalculado, colorDeVagInternals.colorInicial, 0.666f);
			color.a = 1f;
			ValoresFlotantesMateriales.Set(m_vagInternalsMaterial, m_fileds2.textureColor, color, this);
			ValoresFlotantesMateriales.Set(m_vagInternalsMaterial, m_fileds3.textureColor, color, this);
			ValoresFlotantesMateriales.Set(m_vagInternalsMaterial, m_fileds4.textureColor, color, this);
		}

		public void ActualizarColorAnus()
		{
			m_modificadorSegunValueDePiel_ValueAnus.valor.valor = Mathf.Lerp(0.25f, 1f, colorDePiel.value.@base);
			ValoresFlotantesMateriales.Set(m_anusMaterial, m_fileds2.textureColor, colorDeAnus.colorCalculado, this);
			ValoresFlotantesMateriales.Set(m_anusInternalsMaterial, m_fileds1.textureColor, colorDeAnus.colorCalculado, this);
			Color color = Color.Lerp(colorDeAnus.colorCalculado, colorDeAnusInternals.colorInicial, 0.666f);
			color.a = 1f;
			ValoresFlotantesMateriales.Set(m_anusInternalsMaterial, m_fileds2.textureColor, color, this);
			ValoresFlotantesMateriales.Set(m_anusInternalsMaterial, m_fileds3.textureColor, color, this);
			ValoresFlotantesMateriales.Set(m_anusInternalsMaterial, m_fileds4.textureColor, color, this);
		}

		[Obsolete("Usar el especifico")]
		public void ActualizarNormal()
		{
			throw new NotSupportedException();
		}

		public void ActualizarOclusion()
		{
			float num = oclusion.valorCalculado;
			if (invertirOclusion)
			{
				num = 1f - Mathf.Clamp01(num);
			}
			ValoresFlotantesMateriales.Set(m_materialesPiel, m_fileds1.oclusionMin, num, this);
			if (aplicarOclusionFurezaATodosLosLayers)
			{
				ValoresFlotantesMateriales.Set(m_materialesPiel, m_fileds2.oclusionMin, num, this);
			}
		}

		public void ActualizarColorPrincipal()
		{
			Color colorCalculado = colorDePiel.colorCalculado;
			ValoresFlotantesMateriales.Set(m_materialesPiel, m_fileds1.textureColor, colorCalculado, this);
			ActualizarColorLabios();
			ActualizarColorPezones();
			ActualizarColorVag();
			ActualizarColorAnus();
			this.colorDePielUpdated?.Invoke();
		}

		[Obsolete("", true)]
		public void ActualizarTexturaPrincipal()
		{
			throw new NotSupportedException();
		}

		public static void LoadMaterial(IPielPar par, Animator anim, Component instance, ref Material material, string pre = null, string post = null)
		{
			LoadMaterial(par, anim, instance, ref material, out var _, pre, post);
		}

		public static void LoadMaterial(string rendererName, string materialName, Animator anim, Component instance, ref Material material, string pre = null, string post = null)
		{
			LoadMaterial(rendererName, materialName, anim, instance, ref material, out var _, pre, post);
		}

		public static void LoadMaterial(string rendererName, string materialName, Animator anim, Component instance, ref Material material, out Renderer renderer, string pre = null, string post = null)
		{
			renderer = null;
			if (pre == null)
			{
				pre = string.Empty;
			}
			if (post == null)
			{
				post = string.Empty;
			}
			rendererName = pre + rendererName + post;
			Transform transform = anim.transform.FindDeepChild(rendererName);
			if (transform != null)
			{
				renderer = transform.GetComponent<Renderer>();
			}
			if (renderer == null)
			{
				Debug.LogWarning("no se encontro renderer con nombre " + rendererName, instance);
				return;
			}
			materialName = pre + materialName + post;
			material = renderer.sharedMaterials.FirstOrDefault((Material n) => n.name.StartsWith(materialName, StringComparison.Ordinal));
			if (material == null)
			{
				Debug.LogWarning("no se encontro material con nombre " + materialName + " en renderer " + renderer.name, renderer);
			}
		}

		public static void LoadMaterial(IPielPar par, Animator anim, Component instance, ref Material material, out Renderer renderer, string pre = null, string post = null)
		{
			renderer = null;
			if (!par.isValid)
			{
				material = null;
			}
			else
			{
				LoadMaterial(par.rendererName, par.materialName, anim, instance, ref material, out renderer, pre, post);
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
			ChangeDiffuseTo(cantidadDeMainTexture.NextIndexSafe(m_indexDeMainTexture));
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Change Pezones Textura Next"
			};
		}

		protected sealed override void OnAplicar4()
		{
			base.OnAplicar4();
			ChangePezonesTexturesTo(cantidadDeTexturasPezones.NextIndexSafe(m_indexDePezonesTexture));
		}
	}
}
