using System;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Adresables.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Controladores
{
	public sealed class ControlladorDeFemaleEyeLashesApariencia : AplicableBehaviour
	{
		public const int defaultTextureIndex = 0;

		[Header("Indices")]
		[SerializeField]
		private int m_indexDeMainTexture = -1;

		private LoadAssetAsyncQueueByIndexSimple<Texture> m_LoaderDiffuse;

		private LoadAssetAsyncQueueByIndexSimple<Texture> m_LoaderNormal;

		private LoadAssetAsyncQueueByIndexSimple<Texture> m_LoaderSpecc;

		[SerializeField]
		private MapaDeMaterialesDeFemaleQueSonPiel.Par info = new MapaDeMaterialesDeFemaleQueSonPiel.Par();

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_fileds = new MaterialFieldsDeLayerIDs();

		[ReadOnlyUI]
		[SerializeField]
		private Material m_Material;

		private ICharacter m_character;

		[Header("Valores")]
		public ControlladorDeFemalePiel.ValorDeColorHSV color = new ControlladorDeFemalePiel.ValorDeColorHSV();

		public int cantidadDeTexturas => Singleton<ConjuntosDeTexturasParaEyeLashes>.instance.Count;

		public static int cantidadDeTexturasStatic => Singleton<ConjuntosDeTexturasParaEyeLashes>.instance.Count;

		public int indexDeMainTexture => m_indexDeMainTexture;

		public void ChangeTo(int index)
		{
			m_LoaderDiffuse.ChangeTo(index);
			m_LoaderNormal.ChangeTo(index);
			m_LoaderSpecc.ChangeTo(index);
		}

		protected sealed override void AwakeUnityEvent()
		{
			m_indexDeMainTexture = 0;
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
			m_LoaderDiffuse = new LoadAssetAsyncQueueByIndexSimple<Texture>();
			m_LoaderDiffuse.Init(Singleton<ConjuntosDeTexturasParaEyeLashes>.instance.diffuses, delegate(Texture tex, int i)
			{
				m_indexDeMainTexture = i;
				ConjuntosDeTexturasParaEyeLashes.Load(m_character.bodyAnimator, tex, m_fileds.texture);
			});
			m_LoaderNormal = new LoadAssetAsyncQueueByIndexSimple<Texture>();
			m_LoaderNormal.Init(Singleton<ConjuntosDeTexturasParaEyeLashes>.instance.normales, delegate(Texture tex, int i)
			{
				m_indexDeMainTexture = i;
				ConjuntosDeTexturasParaEyeLashes.Load(m_character.bodyAnimator, tex, m_fileds.normalTexture);
			});
			m_LoaderSpecc = new LoadAssetAsyncQueueByIndexSimple<Texture>();
			m_LoaderSpecc.Init(Singleton<ConjuntosDeTexturasParaEyeLashes>.instance.specc, delegate(Texture tex, int i)
			{
				m_indexDeMainTexture = i;
				ConjuntosDeTexturasParaEyeLashes.Load(m_character.bodyAnimator, tex, m_fileds.speccTexture);
			});
			Animator bodyAnimator = m_character.bodyAnimator;
			MapaDeMaterialFields mapaDeMaterialFields = Singleton<MaterialesFieldsNombres>.instance.Obtener();
			ControlladorDeFemalePiel.LoadMaterial(info, bodyAnimator, this, ref m_Material);
			m_fileds.Load(mapaDeMaterialFields.noLayered);
			LoadDefaults();
			ActualizarMateriales();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_LoaderDiffuse.Dispose();
			m_LoaderNormal.Dispose();
			m_LoaderSpecc.Dispose();
		}

		private void LoadDefaults()
		{
			ValoresFlotantesMateriales.LoadDefaultColor(m_Material, m_fileds.textureColor, color, this);
			if (m_indexDeMainTexture < 0)
			{
				Debug.LogError("la textura  no esta en el mapa, se reiniciara a zero", this);
				m_indexDeMainTexture = 0;
			}
		}

		public void ActualizarMateriales()
		{
			ActualizarColor();
		}

		[Obsolete("", true)]
		public void ActualizarTextura()
		{
			throw new NotSupportedException();
		}

		public void ActualizarColor()
		{
			Color colorCalculado = color.colorCalculado;
			ValoresFlotantesMateriales.Set(m_Material, m_fileds.textureColor, colorCalculado, this);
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
			ChangeTo(cantidadDeTexturas.NextIndexSafe(m_indexDeMainTexture));
		}
	}
}
