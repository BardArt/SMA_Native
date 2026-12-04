using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.Base.BeachGirl.Controladores.Materiales.Runtime
{
	public class ControlladorDeFemalePielBrillo : AplicableBehaviour
	{
		[Serializable]
		public struct Weights : IFemalePiel<float>
		{
			public float body;

			public float head;

			public float labios;

			public float pezones;

			public float vag;

			public float anus;

			float IFemalePiel<float>.head
			{
				get
				{
					return head;
				}
				set
				{
					head = value;
				}
			}

			float IFemalePiel<float>.labios
			{
				get
				{
					return labios;
				}
				set
				{
					labios = value;
				}
			}

			float IFemalePiel<float>.body
			{
				get
				{
					return body;
				}
				set
				{
					body = value;
				}
			}

			float IFemalePiel<float>.pezones
			{
				get
				{
					return pezones;
				}
				set
				{
					pezones = value;
				}
			}

			float IFemalePiel<float>.vag
			{
				get
				{
					return vag;
				}
				set
				{
					vag = value;
				}
			}

			float IFemalePiel<float>.anus
			{
				get
				{
					return anus;
				}
				set
				{
					anus = value;
				}
			}
		}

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

		private ICharacter m_character;

		[Range(0f, 1f)]
		public float mainInfluenceToWeights = 0.75f;

		[Range(0f, 1f)]
		public float detailInfluenceToWeights = 0.25f;

		public ValorFlotante main = new ValorFlotante
		{
			range = new ClampRange
			{
				minValue = -6f,
				maxValue = 6f
			}
		};

		public ValorFlotante labios = new ValorFlotante
		{
			range = new ClampRange
			{
				minValue = -6f,
				maxValue = 6f
			}
		};

		public ValorFlotante pezones = new ValorFlotante
		{
			range = new ClampRange
			{
				minValue = -6f,
				maxValue = 6f
			}
		};

		public ValorFlotante vag = new ValorFlotante
		{
			range = new ClampRange
			{
				minValue = -6f,
				maxValue = 6f
			}
		};

		public ValorFlotante anus = new ValorFlotante
		{
			range = new ClampRange
			{
				minValue = -6f,
				maxValue = 6f
			}
		};

		public ValorFlotanteDoble headDetail = new ValorFlotanteDoble
		{
			range = new ClampRange
			{
				minValue = -6f,
				maxValue = 6f
			}
		};

		public ValorFlotanteDoble labiosDetail = new ValorFlotanteDoble
		{
			range = new ClampRange
			{
				minValue = -6f,
				maxValue = 6f
			}
		};

		public ValorFlotanteDoble bodyDetail = new ValorFlotanteDoble
		{
			range = new ClampRange
			{
				minValue = -6f,
				maxValue = 6f
			}
		};

		public ValorFlotanteDoble pezonesDetail = new ValorFlotanteDoble
		{
			range = new ClampRange
			{
				minValue = -6f,
				maxValue = 6f
			}
		};

		public ValorFlotanteDoble vagDetail = new ValorFlotanteDoble
		{
			range = new ClampRange
			{
				minValue = -6f,
				maxValue = 6f
			}
		};

		public ValorFlotanteDoble anusDetail = new ValorFlotanteDoble
		{
			range = new ClampRange
			{
				minValue = -6f,
				maxValue = 6f
			}
		};

		public ValorFlotante vagInternal = new ValorFlotante
		{
			range = new ClampRange
			{
				minValue = -6f,
				maxValue = 6f
			}
		};

		public ValorFlotante anusInternal = new ValorFlotante
		{
			range = new ClampRange
			{
				minValue = -6f,
				maxValue = 6f
			}
		};

		[Header("Materiales")]
		[ReadOnlyUI]
		[SerializeField]
		private List<Material> m_materialesPielLista = new List<Material>();

		[ReadOnlyUI]
		[SerializeField]
		private ControlladorDeFemalePiel.MaterialesDePiel m_MaterialesDePiel = new ControlladorDeFemalePiel.MaterialesDePiel();

		public MapaDeMaterialesDeFemaleQueSonPiel.Par anusInternalsInfo = new MapaDeMaterialesDeFemaleQueSonPiel.Par();

		public MapaDeMaterialesDeFemaleQueSonPiel.Par vagInternalsInfo = new MapaDeMaterialesDeFemaleQueSonPiel.Par();

		[ReadOnlyUI]
		[SerializeField]
		private Material m_vagInternalsMaterial;

		[ReadOnlyUI]
		[SerializeField]
		private Material m_anusInternalsMaterial;

		[ReadOnlyUI]
		[SerializeField]
		private Weights m_lastWeights;

		private ForcedUpdateId m_lastUpdateID;

		public ValorFlotante head
		{
			get
			{
				throw new NotImplementedException("reservado para el segundo layer de cabeza (maquillaje)");
			}
		}

		public ValorFlotante body
		{
			get
			{
				throw new NotImplementedException("reservado para el segundo layer de body (pecas o manchas)");
			}
		}

		public Weights weights
		{
			get
			{
				if (!m_lastUpdateID.IsCurrent())
				{
					m_lastUpdateID = ForcedUpdateId.current;
					ActualizarWeights();
				}
				return m_lastWeights;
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
			m_character.loadingApareienciaFisica += M_character_loadingApareienciaFisica;
		}

		private void M_character_loadingApareienciaFisica(ICharacter obj)
		{
			Animator bodyAnimator = m_character.bodyAnimator;
			MapaDeMaterialFields mapaDeMaterialFields = Singleton<MaterialesFieldsNombres>.instance.Obtener();
			MapaDeMaterialesDeFemaleQueSonPiel instance = MapaSingleton<MapaDeMaterialesDeFemaleQueSonPiel>.instance;
			foreach (MapaDeMaterialesDeFemaleQueSonPiel.Par materialesDeSkin in instance.materialesDeSkins)
			{
				Material material = null;
				ControlladorDeFemalePiel.LoadMaterial(materialesDeSkin, bodyAnimator, this, ref material);
				if ((bool)material)
				{
					m_materialesPielLista.Add(material);
				}
			}
			ControlladorDeFemalePiel.LoadMaterial(instance.head, bodyAnimator, this, ref m_MaterialesDePiel.head);
			ControlladorDeFemalePiel.LoadMaterial(instance.labios, bodyAnimator, this, ref m_MaterialesDePiel.labios);
			ControlladorDeFemalePiel.LoadMaterial(instance.body, bodyAnimator, this, ref m_MaterialesDePiel.body);
			ControlladorDeFemalePiel.LoadMaterial(instance.pezones, bodyAnimator, this, ref m_MaterialesDePiel.pezones);
			ControlladorDeFemalePiel.LoadMaterial(instance.vag, bodyAnimator, this, ref m_MaterialesDePiel.vag);
			ControlladorDeFemalePiel.LoadMaterial(instance.anus, bodyAnimator, this, ref m_MaterialesDePiel.anus);
			ControlladorDeFemalePiel.LoadMaterial(anusInternalsInfo, bodyAnimator, this, ref m_vagInternalsMaterial);
			ControlladorDeFemalePiel.LoadMaterial(vagInternalsInfo, bodyAnimator, this, ref m_anusInternalsMaterial);
			m_fileds1.Load(mapaDeMaterialFields.layer1);
			m_fileds2.Load(mapaDeMaterialFields.layer2);
			m_fileds3.Load(mapaDeMaterialFields.layer3);
			m_fileds4.Load(mapaDeMaterialFields.layer4);
			LoadDefaults();
			ActualizarPiel();
		}

		private void LoadDefaults()
		{
			float promedioFloat = ValoresFlotantesMateriales.GetPromedioFloat(m_materialesPielLista, m_fileds1.smoothMax, this);
			main.InitBase(promedioFloat);
			if (Singleton<MaterialesFieldsNombres>.instance.tipo == MaterialesFieldsNombres.Tipo.hdrp)
			{
				labios.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.labios, m_fileds2.smoothMax, this));
				pezones.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.pezones, m_fileds2.smoothMax, this));
				vag.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.vag, m_fileds2.smoothMax, this));
				anus.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.anus, m_fileds2.smoothMax, this));
				vagInternal.InitBase(ValoresFlotantesMateriales.GetFloat(m_vagInternalsMaterial, m_fileds2.smooth, this));
				anusInternal.InitBase(ValoresFlotantesMateriales.GetFloat(m_anusInternalsMaterial, m_fileds2.smoothMax, this));
			}
			headDetail.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.head, m_fileds1.secondarySmoothFuerza, this));
			labiosDetail.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.labios, m_fileds1.secondarySmoothFuerza, this));
			bodyDetail.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.body, m_fileds1.secondarySmoothFuerza, this));
			pezonesDetail.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.pezones, m_fileds1.secondarySmoothFuerza, this));
			vagDetail.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.vag, m_fileds1.secondarySmoothFuerza, this));
			anusDetail.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.anus, m_fileds1.secondarySmoothFuerza, this));
			if (Singleton<MaterialesFieldsNombres>.instance.tipo == MaterialesFieldsNombres.Tipo.hdrp)
			{
				headDetail.InitBase2(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.head, m_fileds2.secondarySmoothFuerza, this));
				labiosDetail.InitBase2(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.labios, m_fileds2.secondarySmoothFuerza, this));
				bodyDetail.InitBase2(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.body, m_fileds2.secondarySmoothFuerza, this));
				pezonesDetail.InitBase2(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.pezones, m_fileds2.secondarySmoothFuerza, this));
				vagDetail.InitBase2(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.vag, m_fileds2.secondarySmoothFuerza, this));
				anusDetail.InitBase2(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.anus, m_fileds2.secondarySmoothFuerza, this));
			}
		}

		public void ActualizarPiel()
		{
			ActualizarMainBrillo();
			ActualizarLabios();
			ActualizarPezones();
			ActualizarVag();
			ActualizarAnus();
			ActualizarHeadDetail();
			ActualizarLabiosDetail();
			ActualizarBodyDetail();
			ActualizarPezonesDetail();
			ActualizarVagDetail();
			ActualizarAnusDetail();
			ActualizarWeights();
		}

		public void ActualizarMainBrillo()
		{
			float valorCalculado = main.valorCalculado;
			ValoresFlotantesMateriales.Set(m_materialesPielLista, m_fileds1.smoothMax, valorCalculado, this);
		}

		public void ActualizarLabios()
		{
			if (Singleton<MaterialesFieldsNombres>.instance.tipo == MaterialesFieldsNombres.Tipo.hdrp)
			{
				float valorCalculado = labios.valorCalculado;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.labios, m_fileds2.smoothMax, valorCalculado, this);
			}
		}

		public void ActualizarPezones()
		{
			if (Singleton<MaterialesFieldsNombres>.instance.tipo == MaterialesFieldsNombres.Tipo.hdrp)
			{
				float valorCalculado = pezones.valorCalculado;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.pezones, m_fileds2.smoothMax, valorCalculado, this);
			}
		}

		public void ActualizarVag()
		{
			if (Singleton<MaterialesFieldsNombres>.instance.tipo == MaterialesFieldsNombres.Tipo.hdrp)
			{
				float valorCalculado = vag.valorCalculado;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.vag, m_fileds2.smoothMax, valorCalculado, this);
				float num = valorCalculado / vag.initial;
				float valor = Mathf.Clamp(vagInternal.initial * num, 0f, 1.666666f);
				ValoresFlotantesMateriales.Set(m_vagInternalsMaterial, m_fileds2.smoothMax, valor, this);
				ValoresFlotantesMateriales.Set(m_vagInternalsMaterial, m_fileds3.smoothMax, valor, this);
				ValoresFlotantesMateriales.Set(m_vagInternalsMaterial, m_fileds4.smoothMax, valor, this);
			}
		}

		public void ActualizarAnus()
		{
			if (Singleton<MaterialesFieldsNombres>.instance.tipo == MaterialesFieldsNombres.Tipo.hdrp)
			{
				float valorCalculado = anus.valorCalculado;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.anus, m_fileds2.smoothMax, valorCalculado, this);
				float num = valorCalculado / anus.initial;
				float valor = Mathf.Clamp(anusInternal.initial * num, 0f, 1.666666f);
				ValoresFlotantesMateriales.Set(m_anusInternalsMaterial, m_fileds2.smoothMax, valor, this);
				ValoresFlotantesMateriales.Set(m_anusInternalsMaterial, m_fileds3.smoothMax, valor, this);
				ValoresFlotantesMateriales.Set(m_anusInternalsMaterial, m_fileds4.smoothMax, valor, this);
			}
		}

		public void ActualizarHeadDetail()
		{
			switch (Singleton<MaterialesFieldsNombres>.instance.tipo)
			{
			case MaterialesFieldsNombres.Tipo.uber:
			{
				float valorCalculado3 = headDetail.valorCalculado;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.head, m_fileds1.secondarySmoothFuerza, valorCalculado3, this);
				break;
			}
			case MaterialesFieldsNombres.Tipo.hdrp:
			{
				float valorCalculado = headDetail.valorCalculado;
				float valorCalculado2 = headDetail.valorCalculado2;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.head, m_fileds1.secondarySmoothFuerza, valorCalculado, this);
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.head, m_fileds2.secondarySmoothFuerza, valorCalculado2, this);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString());
			}
		}

		public void ActualizarLabiosDetail()
		{
			switch (Singleton<MaterialesFieldsNombres>.instance.tipo)
			{
			case MaterialesFieldsNombres.Tipo.uber:
			{
				float valorCalculado3 = labiosDetail.valorCalculado;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.labios, m_fileds1.secondarySmoothFuerza, valorCalculado3, this);
				break;
			}
			case MaterialesFieldsNombres.Tipo.hdrp:
			{
				float valorCalculado = labiosDetail.valorCalculado;
				float valorCalculado2 = labiosDetail.valorCalculado2;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.labios, m_fileds1.secondarySmoothFuerza, valorCalculado, this);
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.labios, m_fileds2.secondarySmoothFuerza, valorCalculado2, this);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString());
			}
		}

		public void ActualizarBodyDetail()
		{
			switch (Singleton<MaterialesFieldsNombres>.instance.tipo)
			{
			case MaterialesFieldsNombres.Tipo.uber:
			{
				float valorCalculado3 = bodyDetail.valorCalculado;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.body, m_fileds1.secondarySmoothFuerza, valorCalculado3, this);
				break;
			}
			case MaterialesFieldsNombres.Tipo.hdrp:
			{
				float valorCalculado = bodyDetail.valorCalculado;
				float valorCalculado2 = bodyDetail.valorCalculado2;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.body, m_fileds1.secondarySmoothFuerza, valorCalculado, this);
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.body, m_fileds2.secondarySmoothFuerza, valorCalculado2, this);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString());
			}
		}

		public void ActualizarPezonesDetail()
		{
			switch (Singleton<MaterialesFieldsNombres>.instance.tipo)
			{
			case MaterialesFieldsNombres.Tipo.uber:
			{
				float valorCalculado3 = pezonesDetail.valorCalculado;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.pezones, m_fileds1.secondarySmoothFuerza, valorCalculado3, this);
				break;
			}
			case MaterialesFieldsNombres.Tipo.hdrp:
			{
				float valorCalculado = pezonesDetail.valorCalculado;
				float valorCalculado2 = pezonesDetail.valorCalculado2;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.pezones, m_fileds1.secondarySmoothFuerza, valorCalculado, this);
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.pezones, m_fileds2.secondarySmoothFuerza, valorCalculado2, this);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString());
			}
		}

		public void ActualizarVagDetail()
		{
			switch (Singleton<MaterialesFieldsNombres>.instance.tipo)
			{
			case MaterialesFieldsNombres.Tipo.uber:
			{
				float valorCalculado3 = vagDetail.valorCalculado;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.vag, m_fileds1.secondarySmoothFuerza, valorCalculado3, this);
				break;
			}
			case MaterialesFieldsNombres.Tipo.hdrp:
			{
				float valorCalculado = vagDetail.valorCalculado;
				float valorCalculado2 = vagDetail.valorCalculado2;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.vag, m_fileds1.secondarySmoothFuerza, valorCalculado, this);
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.vag, m_fileds2.secondarySmoothFuerza, valorCalculado2, this);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString());
			}
		}

		public void ActualizarAnusDetail()
		{
			switch (Singleton<MaterialesFieldsNombres>.instance.tipo)
			{
			case MaterialesFieldsNombres.Tipo.uber:
			{
				float valorCalculado3 = anusDetail.valorCalculado;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.anus, m_fileds1.secondarySmoothFuerza, valorCalculado3, this);
				break;
			}
			case MaterialesFieldsNombres.Tipo.hdrp:
			{
				float valorCalculado = anusDetail.valorCalculado;
				float valorCalculado2 = anusDetail.valorCalculado2;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.anus, m_fileds1.secondarySmoothFuerza, valorCalculado, this);
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.anus, m_fileds2.secondarySmoothFuerza, valorCalculado2, this);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString());
			}
		}

		public void ActualizarWeights()
		{
			float weight = main.weight;
			float num = weight;
			float num2 = weight;
			float num3 = weight;
			float num4 = weight;
			float num5 = bodyDetail.weight;
			float num6 = headDetail.weight;
			float num7 = labiosDetail.weight;
			float num8 = pezonesDetail.weight;
			float num9 = vagDetail.weight;
			float num10 = anusDetail.weight;
			if (Singleton<MaterialesFieldsNombres>.instance.tipo == MaterialesFieldsNombres.Tipo.hdrp)
			{
				num = labios.weight;
				num2 = pezones.weight;
				num3 = vag.weight;
				num4 = anus.weight;
				num5 = Mathf.Max(num5, bodyDetail.weight2);
				num6 = Mathf.Max(num6, headDetail.weight2);
				num7 = Mathf.Max(num7, labiosDetail.weight2);
				num8 = Mathf.Max(num8, pezonesDetail.weight2);
				num9 = Mathf.Max(num9, vagDetail.weight2);
				num10 = Mathf.Max(num10, anusDetail.weight2);
			}
			m_lastWeights.body = weight * mainInfluenceToWeights + num5 * detailInfluenceToWeights;
			m_lastWeights.head = weight * mainInfluenceToWeights + num6 * detailInfluenceToWeights;
			m_lastWeights.labios = num * mainInfluenceToWeights + num7 * detailInfluenceToWeights;
			m_lastWeights.pezones = num2 * mainInfluenceToWeights + num8 * detailInfluenceToWeights;
			m_lastWeights.vag = num3 * mainInfluenceToWeights + num9 * detailInfluenceToWeights;
			m_lastWeights.anus = num4 * mainInfluenceToWeights + num10 * detailInfluenceToWeights;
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
	}
}
