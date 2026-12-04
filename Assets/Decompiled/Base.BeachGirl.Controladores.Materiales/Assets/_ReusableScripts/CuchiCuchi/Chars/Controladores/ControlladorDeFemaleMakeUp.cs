using System;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Adresables.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Controladores
{
	public sealed class ControlladorDeFemaleMakeUp : AplicableBehaviour
	{
		public const int defaultTextureIndex = 0;

		[Header("Indices")]
		[SerializeField]
		private int m_indexDeTexture = -1;

		private LoadAssetAsyncQueueByIndexSimple<Texture> m_Loader;

		[SerializeField]
		private MapaDeMaterialesDeFemaleQueSonPiel.Par info = new MapaDeMaterialesDeFemaleQueSonPiel.Par();

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_fileds2 = new MaterialFieldsDeLayerIDs();

		[ReadOnlyUI]
		[SerializeField]
		private Material m_Material;

		private ICharacter m_character;

		[Header("Valores")]
		[Obsolete("reemplazaod por color completo", true)]
		private ControlladorDeFemalePiel.WeightFlotanteBaseLibre m_alpha = new ControlladorDeFemalePiel.WeightFlotanteBaseLibre();

		[SerializeField]
		private ValorDeColorHSV m_color = new ValorDeColorHSV();

		private ModificadorDeFloat m_modificadorSegunValueDePiel_ValueMakeUp;

		private ControlladorDeFemalePiel m_ControlladorDeFemalePiel;

		public static int cantidadDeTexturasStatic => MapaSingleton<MapaSingletonDeFemaleMakeUp>.instance.Count;

		public int cantidadDeTexturas => MapaSingleton<MapaSingletonDeFemaleMakeUp>.instance.Count;

		public int indexDeTexture => m_indexDeTexture;

		public MapaSingletonDeFemaleMakeUp.MakeUpItem currentMakeUp
		{
			get
			{
				if (!MapaSingleton<MapaSingletonDeFemaleMakeUp>.instance.makeUps.ContieneIndexReadOnly(indexDeTexture))
				{
					return null;
				}
				return MapaSingleton<MapaSingletonDeFemaleMakeUp>.instance.makeUps[indexDeTexture];
			}
		}

		public WeightFlotanteBaseLibre alpha => m_color.alpha;

		public void ChangeTo(int index)
		{
			m_Loader.ChangeTo(index);
		}

		protected sealed override void AwakeUnityEvent()
		{
			m_indexDeTexture = 0;
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<ICharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_character.loadingApareienciaFisica += M_character_stared;
		}

		private void M_character_stared(ICharacter obj)
		{
			m_ControlladorDeFemalePiel = this.GetComponentEnRoot<ControlladorDeFemalePiel>();
			if (m_ControlladorDeFemalePiel == null)
			{
				throw new ArgumentNullException("m_ControlladorDeFemalePiel", "m_ControlladorDeFemalePiel null reference.");
			}
			m_ControlladorDeFemalePiel.colorDePielUpdated += M_ControlladorDeFemalePiel_colorDePielUpdated;
			if (Singleton<MaterialesFieldsNombres>.instance.tipo == MaterialesFieldsNombres.Tipo.hdrp)
			{
				ClampRange range = alpha.range;
				range.maxValue = 0.07f;
				alpha.range = range;
				alpha.ObtenerModificadorNotNull(this).valor.valor = 0.07f;
			}
			m_Loader = new LoadAssetAsyncQueueByIndexSimple<Texture>();
			m_Loader.Init(MapaSingleton<MapaSingletonDeFemaleMakeUp>.instance, delegate(Texture tex, int i)
			{
				m_indexDeTexture = i;
				MapaSingletonDeFemaleMakeUp.Load(info.rendererName, new string[1] { info.materialName }, m_character.bodyAnimator, tex, new int[1] { m_fileds2.texture });
			});
			Animator bodyAnimator = m_character.bodyAnimator;
			MapaDeMaterialFields mapaDeMaterialFields = Singleton<MaterialesFieldsNombres>.instance.Obtener();
			ControlladorDeFemalePiel.LoadMaterial(info, bodyAnimator, this, ref m_Material);
			m_fileds2.Load(mapaDeMaterialFields.layer2);
			LoadDefaults();
			ActualizarMateriales();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_Loader.Dispose();
			if (m_ControlladorDeFemalePiel != null)
			{
				m_ControlladorDeFemalePiel.colorDePielUpdated -= M_ControlladorDeFemalePiel_colorDePielUpdated;
			}
		}

		private void LoadDefaults()
		{
			m_modificadorSegunValueDePiel_ValueMakeUp = m_color.value.ObtenerModificadorNotNull(this);
			ValoresFlotantesMateriales.LoadDefaultColor(m_Material, m_fileds2.textureColor, m_color, this);
			if (m_indexDeTexture < 0)
			{
				Debug.LogError("la textura no esta en el mapa, se reiniciara a zero", this);
				m_indexDeTexture = 0;
			}
			if (Singleton<MaterialesFieldsNombres>.instance.tipo == MaterialesFieldsNombres.Tipo.uber && alpha.@base != 0.666f)
			{
				alpha.SetBase(0.666f);
				ActualizarMateriales();
			}
			if (Singleton<MaterialesFieldsNombres>.instance.tipo == MaterialesFieldsNombres.Tipo.hdrp)
			{
				alpha.SetBase(alpha.@base / 0.06f);
			}
		}

		private void M_ControlladorDeFemalePiel_colorDePielUpdated()
		{
			ActualizarMateriales();
		}

		public void ActualizarMateriales()
		{
			m_modificadorSegunValueDePiel_ValueMakeUp.valor.valor = Mathf.Lerp(0.25f, 1f, m_ControlladorDeFemalePiel.colorDePiel.value.@base);
			ValoresFlotantesMateriales.Set(m_Material, m_fileds2.textureColor, m_color.colorCalculado, this);
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "ActualizarMateriales"
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			ActualizarMateriales();
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Change Textura Next"
			};
		}

		protected sealed override void OnAplicar3()
		{
			base.OnAplicar3();
			ChangeTo(cantidadDeTexturas.NextIndexSafe(m_indexDeTexture));
		}
	}
}
