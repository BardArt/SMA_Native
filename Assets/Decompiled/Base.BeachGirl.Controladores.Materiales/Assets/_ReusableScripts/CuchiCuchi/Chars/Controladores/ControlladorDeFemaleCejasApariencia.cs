using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Adresables.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Controladores
{
	public sealed class ControlladorDeFemaleCejasApariencia : AplicableBehaviour
	{
		[Serializable]
		public class Escala
		{
			[Range(-1f, 1f)]
			public float x;

			[Range(-1f, 1f)]
			public float y;
		}

		public const int defaultTextureIndex = 0;

		[Header("Indices")]
		[SerializeField]
		private int m_indexDeMainTextureL = -1;

		private LoadAssetAsyncQueueByIndexSimple<Texture> m_LoaderDiffuseL;

		private LoadAssetAsyncQueueByIndexSimple<Texture> m_LoaderNormalL;

		private LoadAssetAsyncQueueByIndexSimple<Texture> m_LoaderMaskMapL;

		[SerializeField]
		private int m_indexDeMainTextureR = -1;

		private LoadAssetAsyncQueueByIndexSimple<Texture> m_LoaderDiffuseR;

		private LoadAssetAsyncQueueByIndexSimple<Texture> m_LoaderNormalR;

		private LoadAssetAsyncQueueByIndexSimple<Texture> m_LoaderMaskMapR;

		public ControlladorDeFemalePiel.ParParInfo cejasInfo = new ControlladorDeFemalePiel.ParParInfo();

		public Escala lEscala = new Escala();

		public Escala lOffset = new Escala();

		public Escala rEscala = new Escala();

		public Escala rOffset = new Escala();

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_fileds = new MaterialFieldsDeLayerIDs();

		[ReadOnlyUI]
		[SerializeField]
		private Material m_cejaLMaterial;

		[ReadOnlyUI]
		[SerializeField]
		private Material m_cejaRMaterial;

		private List<Material> m_materialesDeCejas;

		private ICharacter m_character;

		[Header("Valores")]
		public ControlladorDeFemalePiel.ValorFlotante normal = new ControlladorDeFemalePiel.ValorFlotante();

		public ControlladorDeFemalePiel.ValorDeColorHSV colorDeCejas = new ControlladorDeFemalePiel.ValorDeColorHSV();

		[NonSerialized]
		[Obsolete("", true)]
		public ControlladorDeFemalePiel.WeightFlotanteBaseLibre oclusion = new ControlladorDeFemalePiel.WeightFlotanteBaseLibre();

		private ModificadorDeFloat m_modificadorSegunValueDePiel_ValueCejas;

		private ControlladorDeFemalePiel m_ControlladorDeFemalePiel;

		private const float xMaxOffset = 0.04f;

		private const float xMinOffset = -0.04f;

		private const float yMaxOffset = 0.03f;

		private const float yMinOffset = -0.04f;

		public int cantidadDeTexturas => MapaSingleton<MapaSingletonDeFemaleCejasTextures>.instance.Count;

		public int indexDeMainTextureL => m_indexDeMainTextureL;

		public int indexDeMainTextureR => m_indexDeMainTextureR;

		public Color colorDeCejasSinModificaciones
		{
			get
			{
				m_modificadorSegunValueDePiel_ValueCejas.TryRemoverDeOwner(limpiarOwner: false);
				try
				{
					return colorDeCejas.colorCalculadoAlphaNormalizado;
				}
				finally
				{
					m_modificadorSegunValueDePiel_ValueCejas.TryLoadToOwner();
				}
			}
		}

		public void ChangeLTo(int index)
		{
			m_LoaderDiffuseL.ChangeTo(index);
			m_LoaderNormalL.ChangeTo(index);
			m_LoaderMaskMapL.ChangeTo(index);
		}

		public void ChangeRTo(int index)
		{
			m_LoaderDiffuseR.ChangeTo(index);
			m_LoaderNormalR.ChangeTo(index);
			m_LoaderMaskMapR.ChangeTo(index);
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_indexDeMainTextureL = 0;
			m_indexDeMainTextureR = 0;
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
			m_LoaderDiffuseL = new LoadAssetAsyncQueueByIndexSimple<Texture>();
			m_LoaderNormalL = new LoadAssetAsyncQueueByIndexSimple<Texture>();
			m_LoaderMaskMapL = new LoadAssetAsyncQueueByIndexSimple<Texture>();
			m_LoaderDiffuseR = new LoadAssetAsyncQueueByIndexSimple<Texture>();
			m_LoaderNormalR = new LoadAssetAsyncQueueByIndexSimple<Texture>();
			m_LoaderMaskMapR = new LoadAssetAsyncQueueByIndexSimple<Texture>();
			m_LoaderDiffuseL.Init(MapaSingleton<MapaSingletonDeFemaleCejasTextures>.instance.diffuses, delegate(Texture tex, int i)
			{
				m_indexDeMainTextureL = i;
				MapaSingletonDeFemaleCejasTextures.LoadL(m_character.bodyAnimator, tex, m_fileds.texture);
			});
			m_LoaderNormalL.Init(MapaSingleton<MapaSingletonDeFemaleCejasTextures>.instance.normales, delegate(Texture tex, int i)
			{
				m_indexDeMainTextureL = i;
				MapaSingletonDeFemaleCejasTextures.LoadL(m_character.bodyAnimator, tex, m_fileds.normalTexture);
			});
			m_LoaderMaskMapL.Init(MapaSingleton<MapaSingletonDeFemaleCejasTextures>.instance.oclusiones, delegate(Texture tex, int i)
			{
				m_indexDeMainTextureL = i;
				MapaSingletonDeFemaleCejasTextures.LoadL(m_character.bodyAnimator, tex, m_fileds.maskMapTexture);
			});
			m_LoaderDiffuseR.Init(MapaSingleton<MapaSingletonDeFemaleCejasTextures>.instance.diffuses, delegate(Texture tex, int i)
			{
				m_indexDeMainTextureR = i;
				MapaSingletonDeFemaleCejasTextures.LoadR(m_character.bodyAnimator, tex, m_fileds.texture);
			});
			m_LoaderNormalR.Init(MapaSingleton<MapaSingletonDeFemaleCejasTextures>.instance.normales, delegate(Texture tex, int i)
			{
				m_indexDeMainTextureR = i;
				MapaSingletonDeFemaleCejasTextures.LoadR(m_character.bodyAnimator, tex, m_fileds.normalTexture);
			});
			m_LoaderMaskMapR.Init(MapaSingleton<MapaSingletonDeFemaleCejasTextures>.instance.oclusiones, delegate(Texture tex, int i)
			{
				m_indexDeMainTextureR = i;
				MapaSingletonDeFemaleCejasTextures.LoadR(m_character.bodyAnimator, tex, m_fileds.maskMapTexture);
			});
			Animator bodyAnimator = m_character.bodyAnimator;
			MapaDeMaterialFields mapaDeMaterialFields = Singleton<MaterialesFieldsNombres>.instance.Obtener();
			ControlladorDeFemalePiel.LoadMaterial(cejasInfo.a, bodyAnimator, this, ref m_cejaLMaterial);
			ControlladorDeFemalePiel.LoadMaterial(cejasInfo.b, bodyAnimator, this, ref m_cejaRMaterial);
			m_materialesDeCejas = new List<Material> { m_cejaLMaterial, m_cejaRMaterial };
			m_fileds.Load(mapaDeMaterialFields.noLayered);
			LoadDefaults();
			ActualizarCejas();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_LoaderDiffuseL.Dispose();
			m_LoaderNormalL.Dispose();
			m_LoaderMaskMapL.Dispose();
			m_LoaderDiffuseR.Dispose();
			m_LoaderNormalR.Dispose();
			m_LoaderMaskMapR.Dispose();
			if (m_ControlladorDeFemalePiel != null)
			{
				m_ControlladorDeFemalePiel.colorDePielUpdated -= M_ControlladorDeFemalePiel_colorDePielUpdated;
			}
		}

		private void LoadDefaults()
		{
			m_modificadorSegunValueDePiel_ValueCejas = colorDeCejas.value.ObtenerModificadorNotNull(this);
			float promedioFloat = ValoresFlotantesMateriales.GetPromedioFloat(m_materialesDeCejas, m_fileds.normalFuerza, this);
			normal.InitBase(promedioFloat);
			ValoresFlotantesMateriales.LoadDefaultColor(m_cejaLMaterial, m_fileds.textureColor, colorDeCejas, this);
			m_indexDeMainTextureL = 0;
			m_indexDeMainTextureR = 0;
		}

		private void M_ControlladorDeFemalePiel_colorDePielUpdated()
		{
			ActualizarColorCejas();
		}

		public void ActualizarCejas()
		{
			ActualizarColorCejas();
			ActualizarEscalaL();
			ActualizarEscalaR();
			ActualizarNormal();
		}

		public void ActualizarColorCejas()
		{
			m_modificadorSegunValueDePiel_ValueCejas.valor.valor = Mathf.Lerp(0.33f, 1f, m_ControlladorDeFemalePiel.colorDePiel.value.@base);
			Color colorCalculado = colorDeCejas.colorCalculado;
			ValoresFlotantesMateriales.Set(m_cejaRMaterial, m_fileds.textureColor, colorCalculado, this);
			ValoresFlotantesMateriales.Set(m_cejaLMaterial, m_fileds.textureColor, colorCalculado, this);
		}

		public void ActualizarNormal()
		{
			float valorCalculado = normal.valorCalculado;
			ValoresFlotantesMateriales.Set(m_materialesDeCejas, m_fileds.normalFuerza, valorCalculado, this);
		}

		[Obsolete("", true)]
		public void ActualizarOclusion()
		{
		}

		public void ActualizarEscalaL()
		{
			ActualizarEscalaL(m_cejaLMaterial, m_fileds.texture, lEscala.x, lEscala.y, lOffset.x, lOffset.y);
		}

		public void ActualizarEscalaR()
		{
			ActualizarEscalaR(m_cejaRMaterial, m_fileds.texture, rEscala.x, rEscala.y, rOffset.x, rOffset.y);
		}

		private static void ActualizarEscalaL(Material mat, int field, float xUserOffsetEscala, float yUserOffsetEscala, float xUserOffset, float yUserOffset)
		{
			xUserOffset *= -1f;
			float y;
			float num;
			if (yUserOffsetEscala > 0f)
			{
				float t = Mathf.Abs(yUserOffsetEscala);
				y = Mathf.Lerp(1f, 0.8f, t);
				num = Mathf.Lerp(0f, 0.14652f, t);
			}
			else if (yUserOffsetEscala < 0f)
			{
				float t2 = Mathf.Abs(yUserOffsetEscala);
				y = Mathf.Lerp(1f, 1.1999999f, t2);
				num = Mathf.Lerp(0f, -0.14652f, t2);
			}
			else
			{
				y = 1f;
				num = 0f;
			}
			float x;
			float num2;
			if (xUserOffsetEscala > 0f)
			{
				float t3 = Mathf.Abs(xUserOffsetEscala);
				x = Mathf.Lerp(1f, 0.90000004f, t3);
				num2 = Mathf.Lerp(0f, 0.0225f, t3);
			}
			else if (xUserOffsetEscala < 0f)
			{
				float t4 = Mathf.Abs(xUserOffsetEscala);
				x = Mathf.Lerp(1f, 1.1f, t4);
				num2 = Mathf.Lerp(0f, -0.0225f, t4);
			}
			else
			{
				x = 1f;
				num2 = 0f;
			}
			if (xUserOffset > 0f)
			{
				float t5 = Mathf.Abs(xUserOffset);
				num2 += Mathf.Lerp(0f, 0.04f, t5);
			}
			else if (xUserOffset < 0f)
			{
				float t6 = Mathf.Abs(xUserOffset);
				num2 += Mathf.Lerp(0f, -0.04f, t6);
			}
			if (yUserOffset > 0f)
			{
				float t7 = Mathf.Abs(yUserOffset);
				num += Mathf.Lerp(0f, -0.04f, t7);
			}
			else if (yUserOffset < 0f)
			{
				float t8 = Mathf.Abs(yUserOffset);
				num += Mathf.Lerp(0f, 0.03f, t8);
			}
			mat.SetTextureOffset(field, new Vector2(num2, num));
			mat.SetTextureScale(field, new Vector2(x, y));
		}

		private static void ActualizarEscalaR(Material mat, int field, float xUserOffsetEscala, float yUserOffsetEscala, float xUserOffset, float yUserOffset)
		{
			float y;
			float num;
			if (yUserOffsetEscala > 0f)
			{
				float t = Mathf.Abs(yUserOffsetEscala);
				y = Mathf.Lerp(1f, 0.8f, t);
				num = Mathf.Lerp(0f, 0.043956f, t);
			}
			else if (yUserOffsetEscala < 0f)
			{
				float t2 = Mathf.Abs(yUserOffsetEscala);
				y = Mathf.Lerp(1f, 1.1999999f, t2);
				num = Mathf.Lerp(0f, -0.043956f, t2);
			}
			else
			{
				y = 1f;
				num = 0f;
			}
			float x;
			float num2;
			if (xUserOffsetEscala > 0f)
			{
				float t3 = Mathf.Abs(xUserOffsetEscala);
				x = Mathf.Lerp(1f, 0.90000004f, t3);
				num2 = Mathf.Lerp(0f, 0.0775f, t3);
			}
			else if (xUserOffsetEscala < 0f)
			{
				float t4 = Mathf.Abs(xUserOffsetEscala);
				x = Mathf.Lerp(1f, 1.1f, t4);
				num2 = Mathf.Lerp(0f, -0.0775f, t4);
			}
			else
			{
				x = 1f;
				num2 = 0f;
			}
			if (xUserOffset > 0f)
			{
				float t5 = Mathf.Abs(xUserOffset);
				num2 += Mathf.Lerp(0f, 0.04f, t5);
			}
			else if (xUserOffset < 0f)
			{
				float t6 = Mathf.Abs(xUserOffset);
				num2 += Mathf.Lerp(0f, -0.04f, t6);
			}
			if (yUserOffset > 0f)
			{
				float t7 = Mathf.Abs(yUserOffset);
				num += Mathf.Lerp(0f, -0.04f, t7);
			}
			else if (yUserOffset < 0f)
			{
				float t8 = Mathf.Abs(yUserOffset);
				num += Mathf.Lerp(0f, 0.03f, t8);
			}
			mat.SetTextureOffset(field, new Vector2(num2, num));
			mat.SetTextureScale(field, new Vector2(x, y));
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
			ActualizarCejas();
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Change Textura L Next"
			};
		}

		protected sealed override void OnAplicar3()
		{
			base.OnAplicar3();
			ChangeLTo(cantidadDeTexturas.NextIndexSafe(m_indexDeMainTextureL));
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Change Textura R Next"
			};
		}

		protected sealed override void OnAplicar4()
		{
			base.OnAplicar4();
			ChangeRTo(cantidadDeTexturas.NextIndexSafe(m_indexDeMainTextureR));
		}
	}
}
