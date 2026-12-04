using System.Collections;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Controlladores.Pieles
{
	public class ControlladorDeIntestinesPiel : CustomMonobehaviour
	{
		public MapaDeMaterialesDeFemaleQueSonPiel.Par anusInternalsInfo = new MapaDeMaterialesDeFemaleQueSonPiel.Par();

		[ReadOnlyUI]
		[SerializeField]
		private Material m_anusInternalsMaterial;

		private ControlladorDeShapeDeAnusInternals m_controller;

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_fileds2 = new MaterialFieldsDeLayerIDs();

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_fileds3 = new MaterialFieldsDeLayerIDs();

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_fileds4 = new MaterialFieldsDeLayerIDs();

		[SerializeField]
		private ValorFlotanteDoble m_veinsScale3 = new ValorFlotanteDoble();

		[SerializeField]
		private ValorFlotante m_veinsVisibility3 = new ValorFlotante();

		[SerializeField]
		private ValorFlotanteDoble m_veinsScale4 = new ValorFlotanteDoble();

		[SerializeField]
		private ValorFlotante m_veinsVisibility4 = new ValorFlotante();

		private CoolDown m_updateCoolDown = new CoolDown();

		public ValorFlotanteDoble veinsScale3 => m_veinsScale3;

		public ValorFlotante veinsVisibility3 => m_veinsVisibility3;

		public ValorFlotanteDoble veinsScale4 => m_veinsScale4;

		public ValorFlotante veinsVisibility4 => m_veinsVisibility4;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			MapaDeMaterialFields mapaDeMaterialFields = Singleton<MaterialesFieldsNombres>.instance.Obtener();
			m_fileds2.Load(mapaDeMaterialFields.layer2);
			m_fileds3.Load(mapaDeMaterialFields.layer3);
			m_fileds4.Load(mapaDeMaterialFields.layer4);
			m_controller = this.GetComponentEnRoot<ControlladorDeShapeDeAnusInternals>();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			Skin anusSkin;
			do
			{
				anusSkin = m_controller.internalsRenderer.GetComponent<Skin>();
				if (anusSkin == null)
				{
					yield return null;
				}
			}
			while (anusSkin == null);
			ICharacter componentEnRoot = this.GetComponentEnRoot<ICharacter>();
			ControlladorDeFemalePiel.LoadMaterial(anusInternalsInfo, componentEnRoot.bodyAnimator, this, ref m_anusInternalsMaterial);
			ValoresFlotantesMateriales.LoadDefaultFloat(m_anusInternalsMaterial, m_fileds3.secondaryNormalFuerza, m_veinsVisibility3, this);
			ValoresFlotantesMateriales.LoadDefaultFloat(m_anusInternalsMaterial, m_fileds4.secondaryNormalFuerza, m_veinsVisibility4, this);
			ValoresFlotantesMateriales.LoadDefaultTexxScale(m_anusInternalsMaterial, m_fileds3.detailTexture, m_veinsScale3, this);
			ValoresFlotantesMateriales.LoadDefaultTexxScale(m_anusInternalsMaterial, m_fileds4.detailTexture, m_veinsScale4, this);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_controller.updated += M_controller_updated;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_controller != null)
			{
				m_controller.updated -= M_controller_updated;
			}
		}

		private void M_controller_updated()
		{
			if (!m_updateCoolDown.isOn)
			{
				m_updateCoolDown.ApplyNext(1f.Random(0.1f));
				float valor = m_controller.GetValorActual("AnusInternal.Shape1.In") / 100f;
				float valor2 = m_controller.GetValorActual("AnusInternal.Shape2.In") / 100f;
				float valor3 = m_controller.GetValorActual("AnusInternal.Shape3.In") / 100f;
				ValoresFlotantesMateriales.Set(m_anusInternalsMaterial, m_fileds2.normalFuerza, valor, this);
				ValoresFlotantesMateriales.Set(m_anusInternalsMaterial, m_fileds3.normalFuerza, valor2, this);
				ValoresFlotantesMateriales.Set(m_anusInternalsMaterial, m_fileds4.normalFuerza, valor3, this);
				ValoresFlotantesMateriales.Set(m_anusInternalsMaterial, m_fileds3.secondaryNormalFuerza, m_veinsVisibility3.valorCalculado, this);
				ValoresFlotantesMateriales.Set(m_anusInternalsMaterial, m_fileds4.secondaryNormalFuerza, m_veinsVisibility4.valorCalculado, this);
				ValoresFlotantesMateriales.SetTexxScale(m_anusInternalsMaterial, m_fileds3.detailTexture, new Vector2(m_veinsScale3.valorCalculado, m_veinsScale3.valorCalculado2), this);
				ValoresFlotantesMateriales.SetTexxScale(m_anusInternalsMaterial, m_fileds4.detailTexture, new Vector2(m_veinsScale4.valorCalculado, m_veinsScale4.valorCalculado2), this);
			}
		}
	}
}
