using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Adresables.Runtime;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.Base.BeachGirl.Controladores.Materiales.Runtime
{
	public class ControlladorDeFemalePielNormal : AplicableBehaviour
	{
		public const int deafultLabiosNormalIndex = 0;

		[Header("Indices")]
		[SerializeField]
		private int m_indexDeLabiosNormalTexture = -1;

		private LoadAssetAsyncQueueByIndexSimple<Texture> m_labiosNormalLoader;

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_fileds1 = new MaterialFieldsDeLayerIDs();

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_fileds2 = new MaterialFieldsDeLayerIDs();

		private ICharacter m_character;

		public ValorFlotanteDoble main = new ValorFlotanteDoble();

		public ValorFlotanteDoble labios = new ValorFlotanteDoble();

		public ValorFlotanteDoble pezones = new ValorFlotanteDoble();

		public ValorFlotanteDoble headDetail = new ValorFlotanteDoble();

		public ValorFlotanteDoble labiosDetail = new ValorFlotanteDoble();

		public ValorFlotanteDoble bodyDetail = new ValorFlotanteDoble();

		public ValorFlotanteDoble pezonesDetail = new ValorFlotanteDoble();

		public ValorFlotanteDoble vagDetail = new ValorFlotanteDoble();

		public ValorFlotanteDoble anusDetail = new ValorFlotanteDoble();

		[Header("Materiales")]
		[ReadOnlyUI]
		[SerializeField]
		private List<Material> m_materialesPielLista = new List<Material>();

		[ReadOnlyUI]
		[SerializeField]
		private ControlladorDeFemalePiel.MaterialesDePiel m_MaterialesDePiel = new ControlladorDeFemalePiel.MaterialesDePiel();

		public int indexDeLabiosNormalTexture => m_indexDeLabiosNormalTexture;

		public int cantidadDeLabiosTexture => Singleton<ConjuntosDeTexturasParaLabios>.instance.Count;

		public void ChangeLabiosNormalTo(int index)
		{
			m_labiosNormalLoader.ChangeTo(index);
		}

		protected sealed override void AwakeUnityEvent()
		{
			m_indexDeLabiosNormalTexture = 0;
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<ICharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_character.loadingApareienciaFisica += M_character_loadingApareienciaFisica;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_labiosNormalLoader.Dispose();
		}

		private void M_character_loadingApareienciaFisica(ICharacter obj)
		{
			m_labiosNormalLoader = new LoadAssetAsyncQueueByIndexSimple<Texture>();
			m_labiosNormalLoader.Init(Singleton<ConjuntosDeTexturasParaLabios>.instance, delegate(Texture tex, int i)
			{
				m_indexDeLabiosNormalTexture = i;
				List<int> fields = Singleton<MaterialesFieldsNombres>.instance.tipo switch
				{
					MaterialesFieldsNombres.Tipo.uber => new List<int> { m_fileds1.normalTexture }, 
					MaterialesFieldsNombres.Tipo.hdrp => new List<int> { m_fileds1.normalTexture, m_fileds2.normalTexture }, 
					_ => throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString()), 
				};
				Singleton<ConjuntosDeTexturasParaLabios>.instance.Load(i, m_character.bodyAnimator, tex, fields);
			});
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
			m_fileds1.Load(mapaDeMaterialFields.layer1);
			m_fileds2.Load(mapaDeMaterialFields.layer2);
			LoadDefaults();
			ActualizarPiel();
		}

		private void LoadDefaults()
		{
			HashSet<Material> ignorar = new HashSet<Material> { m_MaterialesDePiel.labios };
			float promedioFloat = ValoresFlotantesMateriales.GetPromedioFloat(m_materialesPielLista, m_fileds1.normalFuerza, this, ignorar);
			main.InitBase(promedioFloat);
			if (Singleton<MaterialesFieldsNombres>.instance.tipo == MaterialesFieldsNombres.Tipo.hdrp)
			{
				float promedioFloat2 = ValoresFlotantesMateriales.GetPromedioFloat(m_materialesPielLista, m_fileds2.normalFuerza, this, ignorar);
				main.InitBase2(promedioFloat2);
			}
			labios.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.labios, m_fileds1.normalFuerza, this));
			if (Singleton<MaterialesFieldsNombres>.instance.tipo == MaterialesFieldsNombres.Tipo.hdrp)
			{
				labios.InitBase2(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.labios, m_fileds2.normalFuerza, this));
			}
			pezones.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.pezones, m_fileds1.normalFuerza, this));
			if (Singleton<MaterialesFieldsNombres>.instance.tipo == MaterialesFieldsNombres.Tipo.hdrp)
			{
				pezones.InitBase2(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.pezones, m_fileds2.normalFuerza, this));
			}
			headDetail.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.head, m_fileds1.secondaryNormalFuerza, this));
			labiosDetail.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.labios, m_fileds1.secondaryNormalFuerza, this));
			bodyDetail.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.body, m_fileds1.secondaryNormalFuerza, this));
			pezonesDetail.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.pezones, m_fileds1.secondaryNormalFuerza, this));
			vagDetail.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.vag, m_fileds1.secondaryNormalFuerza, this));
			anusDetail.InitBase(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.anus, m_fileds1.secondaryNormalFuerza, this));
			if (Singleton<MaterialesFieldsNombres>.instance.tipo == MaterialesFieldsNombres.Tipo.hdrp)
			{
				headDetail.InitBase2(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.head, m_fileds2.secondaryNormalFuerza, this));
				labiosDetail.InitBase2(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.labios, m_fileds2.secondaryNormalFuerza, this));
				bodyDetail.InitBase2(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.body, m_fileds2.secondaryNormalFuerza, this));
				pezonesDetail.InitBase2(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.pezones, m_fileds2.secondaryNormalFuerza, this));
				vagDetail.InitBase2(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.vag, m_fileds2.secondaryNormalFuerza, this));
				anusDetail.InitBase2(ValoresFlotantesMateriales.GetFloat(m_MaterialesDePiel.anus, m_fileds2.secondaryNormalFuerza, this));
			}
			if (m_indexDeLabiosNormalTexture < 0)
			{
				Debug.LogError("mapa de  texturas de Labios no contiene la textura actual, se reiniciara", this);
				m_indexDeLabiosNormalTexture = 0;
			}
		}

		public void ActualizarPiel()
		{
			ActualizarMain();
			ActualizarLabios();
			ActualizarPezones();
			ActualizarHeadDetail();
			ActualizarLabiosDetail();
			ActualizarBodyDetail();
			ActualizarPezonesDetail();
			ActualizarVagDetail();
			ActualizarAnusDetail();
		}

		public void ActualizarMain()
		{
			switch (Singleton<MaterialesFieldsNombres>.instance.tipo)
			{
			case MaterialesFieldsNombres.Tipo.uber:
			{
				float valorCalculado2 = main.valorCalculado;
				ValoresFlotantesMateriales.Set(m_materialesPielLista, m_fileds1.normalFuerza, valorCalculado2, this);
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.head, m_fileds1.normalFuerza, valorCalculado2 * 2f, this);
				break;
			}
			case MaterialesFieldsNombres.Tipo.hdrp:
			{
				float valorCalculado = main.valorCalculado;
				ValoresFlotantesMateriales.Set(m_materialesPielLista, m_fileds1.normalFuerza, valorCalculado, this);
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.head, m_fileds1.normalFuerza, valorCalculado * 2f, this);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString());
			}
		}

		public void ActualizarLabios()
		{
			switch (Singleton<MaterialesFieldsNombres>.instance.tipo)
			{
			case MaterialesFieldsNombres.Tipo.uber:
			{
				float valorCalculado2 = labios.valorCalculado;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.labios, m_fileds1.normalFuerza, valorCalculado2, this);
				break;
			}
			case MaterialesFieldsNombres.Tipo.hdrp:
			{
				float valorCalculado = labios.valorCalculado2;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.labios, m_fileds2.normalFuerza, valorCalculado, this);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString());
			}
		}

		public void ActualizarPezones()
		{
			switch (Singleton<MaterialesFieldsNombres>.instance.tipo)
			{
			case MaterialesFieldsNombres.Tipo.uber:
			{
				float valorCalculado2 = pezones.valorCalculado;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.pezones, m_fileds1.normalFuerza, valorCalculado2, this);
				break;
			}
			case MaterialesFieldsNombres.Tipo.hdrp:
			{
				float valorCalculado = pezones.valorCalculado2;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.pezones, m_fileds2.normalFuerza, valorCalculado, this);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(Singleton<MaterialesFieldsNombres>.instance.tipo.ToString());
			}
		}

		public void ActualizarHeadDetail()
		{
			switch (Singleton<MaterialesFieldsNombres>.instance.tipo)
			{
			case MaterialesFieldsNombres.Tipo.uber:
			{
				float valorCalculado3 = headDetail.valorCalculado;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.head, m_fileds1.secondaryNormalFuerza, valorCalculado3, this);
				break;
			}
			case MaterialesFieldsNombres.Tipo.hdrp:
			{
				float valorCalculado = headDetail.valorCalculado;
				float valorCalculado2 = headDetail.valorCalculado2;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.head, m_fileds1.secondaryNormalFuerza, valorCalculado, this);
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.head, m_fileds2.secondaryNormalFuerza, valorCalculado2, this);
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
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.labios, m_fileds1.secondaryNormalFuerza, valorCalculado3, this);
				break;
			}
			case MaterialesFieldsNombres.Tipo.hdrp:
			{
				float valorCalculado = labiosDetail.valorCalculado;
				float valorCalculado2 = labiosDetail.valorCalculado2;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.labios, m_fileds1.secondaryNormalFuerza, valorCalculado, this);
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.labios, m_fileds2.secondaryNormalFuerza, valorCalculado2, this);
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
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.body, m_fileds1.secondaryNormalFuerza, valorCalculado3, this);
				break;
			}
			case MaterialesFieldsNombres.Tipo.hdrp:
			{
				float valorCalculado = bodyDetail.valorCalculado;
				float valorCalculado2 = bodyDetail.valorCalculado2;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.body, m_fileds1.secondaryNormalFuerza, valorCalculado, this);
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.body, m_fileds2.secondaryNormalFuerza, valorCalculado2, this);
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
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.pezones, m_fileds1.secondaryNormalFuerza, valorCalculado3, this);
				break;
			}
			case MaterialesFieldsNombres.Tipo.hdrp:
			{
				float valorCalculado = pezonesDetail.valorCalculado;
				float valorCalculado2 = pezonesDetail.valorCalculado2;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.pezones, m_fileds1.secondaryNormalFuerza, valorCalculado, this);
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.pezones, m_fileds2.secondaryNormalFuerza, valorCalculado2, this);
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
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.vag, m_fileds1.secondaryNormalFuerza, valorCalculado3, this);
				break;
			}
			case MaterialesFieldsNombres.Tipo.hdrp:
			{
				float valorCalculado = vagDetail.valorCalculado;
				float valorCalculado2 = vagDetail.valorCalculado2;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.vag, m_fileds1.secondaryNormalFuerza, valorCalculado, this);
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.vag, m_fileds2.secondaryNormalFuerza, valorCalculado2, this);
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
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.anus, m_fileds1.secondaryNormalFuerza, valorCalculado3, this);
				break;
			}
			case MaterialesFieldsNombres.Tipo.hdrp:
			{
				float valorCalculado = anusDetail.valorCalculado;
				float valorCalculado2 = anusDetail.valorCalculado2;
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.anus, m_fileds1.secondaryNormalFuerza, valorCalculado, this);
				ValoresFlotantesMateriales.Set(m_MaterialesDePiel.anus, m_fileds2.secondaryNormalFuerza, valorCalculado2, this);
				break;
			}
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
				text = "Change Labios Normal Next"
			};
		}

		protected sealed override void OnAplicar3()
		{
			base.OnAplicar3();
			ChangeLabiosNormalTo(cantidadDeLabiosTexture.NextIndexSafe(m_indexDeLabiosNormalTexture));
		}
	}
}
