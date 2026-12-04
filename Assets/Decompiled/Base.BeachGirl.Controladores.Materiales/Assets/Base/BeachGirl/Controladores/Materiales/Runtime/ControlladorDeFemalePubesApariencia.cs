using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Adresables.Runtime;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.Base.BeachGirl.Controladores.Materiales.Runtime
{
	public class ControlladorDeFemalePubesApariencia : AplicableBehaviour
	{
		public const int defaultTextureIndex = 3;

		[Header("Indices")]
		[SerializeField]
		private int m_indexDeMainTexture = -1;

		private LoadAssetAsyncQueueByIndexSimple<Texture> m_LoaderDiffuse;

		private LoadAssetAsyncQueueByIndexSimple<Texture> m_LoaderNormal;

		public MapaDeMaterialesDeFemaleQueSonPiel.Par pubesInfo = new MapaDeMaterialesDeFemaleQueSonPiel.Par();

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_fileds = new MaterialFieldsDeLayerIDs();

		[ReadOnlyUI]
		[SerializeField]
		private Material m_pubesMaterial;

		private List<Material> m_materialesDePubes;

		[ReadOnlyUI]
		[SerializeField]
		private MapaSingletonDeFemalePubesTextures.Conjunto m_currentConjunto;

		private ICharacter m_character;

		private Renderer m_pubesRenderer;

		[Header("Valores")]
		public ControlladorDeFemalePiel.ValorFlotante normal = new ControlladorDeFemalePiel.ValorFlotante();

		public ControlladorDeFemalePiel.ValorDeColorHSV colorDePubes = new ControlladorDeFemalePiel.ValorDeColorHSV();

		private ModificadorDeFloat m_modificadorSegunValueDePiel_ValuePubes;

		private ControlladorDeFemalePiel m_ControlladorDeFemalePiel;

		public int cantidadDeTexturas => MapaSingleton<MapaSingletonDeFemalePubesTextures>.instance.Count;

		public int indexDeMainTexture => m_indexDeMainTexture;

		public Renderer pubesRenderer => m_pubesRenderer;

		public MapaSingletonDeFemalePubesTextures.Conjunto currentConjunto => m_currentConjunto;

		public Color colorDePubesSinModificaciones
		{
			get
			{
				m_modificadorSegunValueDePiel_ValuePubes.TryRemoverDeOwner(limpiarOwner: false);
				try
				{
					return colorDePubes.colorCalculadoAlphaNormalizado;
				}
				finally
				{
					m_modificadorSegunValueDePiel_ValuePubes.TryLoadToOwner();
				}
			}
		}

		public void ChangeTo(int index)
		{
			m_LoaderDiffuse.ChangeTo(index);
			m_LoaderNormal.ChangeTo(index);
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_indexDeMainTexture = 3;
			m_character = GetComponentInParent<ICharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_character.loadingApareienciaFisica += M_character_loadingApareienciaFisica;
		}

		private void M_character_loadingApareienciaFisica(ICharacter obj)
		{
			m_ControlladorDeFemalePiel = this.GetComponentEnRoot<ControlladorDeFemalePiel>();
			if (m_ControlladorDeFemalePiel == null)
			{
				throw new ArgumentNullException("m_ControlladorDeFemalePiel", "m_ControlladorDeFemalePiel null reference.");
			}
			m_ControlladorDeFemalePiel.colorDePielUpdated += M_ControlladorDeFemalePiel_colorDePielUpdated;
			m_LoaderDiffuse = new LoadAssetAsyncQueueByIndexSimple<Texture>();
			m_LoaderNormal = new LoadAssetAsyncQueueByIndexSimple<Texture>();
			m_LoaderDiffuse.Init(MapaSingleton<MapaSingletonDeFemalePubesTextures>.instance.diffuses, delegate(Texture tex, int i)
			{
				m_indexDeMainTexture = i;
				MapaSingletonDeFemalePubesTextures.Load(m_character.bodyAnimator, tex, m_fileds.texture);
				m_currentConjunto = MapaSingleton<MapaSingletonDeFemalePubesTextures>.instance.conjuntos[i];
			});
			m_LoaderNormal.Init(MapaSingleton<MapaSingletonDeFemalePubesTextures>.instance.normales, delegate(Texture tex, int i)
			{
				m_indexDeMainTexture = i;
				MapaSingletonDeFemalePubesTextures.Load(m_character.bodyAnimator, tex, m_fileds.normalTexture);
				m_currentConjunto = MapaSingleton<MapaSingletonDeFemalePubesTextures>.instance.conjuntos[i];
			});
			Animator bodyAnimator = m_character.bodyAnimator;
			MapaDeMaterialFields mapaDeMaterialFields = Singleton<MaterialesFieldsNombres>.instance.Obtener();
			ControlladorDeFemalePiel.LoadMaterial(pubesInfo, bodyAnimator, this, ref m_pubesMaterial, out m_pubesRenderer);
			m_materialesDePubes = new List<Material> { m_pubesMaterial };
			m_fileds.Load(mapaDeMaterialFields.noLayered);
			LoadDefaults();
			ActualizarPubes();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_LoaderDiffuse.Dispose();
			m_LoaderNormal.Dispose();
			if (m_ControlladorDeFemalePiel != null)
			{
				m_ControlladorDeFemalePiel.colorDePielUpdated -= M_ControlladorDeFemalePiel_colorDePielUpdated;
			}
			m_currentConjunto = null;
		}

		private void LoadDefaults()
		{
			m_modificadorSegunValueDePiel_ValuePubes = colorDePubes.value.ObtenerModificadorNotNull(this);
			float promedioFloat = ValoresFlotantesMateriales.GetPromedioFloat(m_materialesDePubes, m_fileds.normalFuerza, this);
			normal.InitBase(promedioFloat);
			ValoresFlotantesMateriales.LoadDefaultColor(m_pubesMaterial, m_fileds.textureColor, colorDePubes, this);
			m_indexDeMainTexture = -1;
		}

		private void M_ControlladorDeFemalePiel_colorDePielUpdated()
		{
			ActualizarColorPubes();
		}

		public void ActualizarPubes()
		{
			ActualizarColorPubes();
			ActualizarNormal();
		}

		public void ActualizarColorPubes()
		{
			m_modificadorSegunValueDePiel_ValuePubes.valor.valor = Mathf.Lerp(0.33f, 1f, m_ControlladorDeFemalePiel.colorDePiel.value.@base);
			Color colorCalculado = colorDePubes.colorCalculado;
			ValoresFlotantesMateriales.Set(m_pubesMaterial, m_fileds.textureColor, colorCalculado, this);
		}

		public void ActualizarNormal()
		{
			float valorCalculado = normal.valorCalculado;
			ValoresFlotantesMateriales.Set(m_materialesDePubes, m_fileds.normalFuerza, valorCalculado, this);
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Actualizar"
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			ActualizarPubes();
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
			ChangeTo(cantidadDeTexturas.NextIndexSafe(m_indexDeMainTexture));
		}
	}
}
