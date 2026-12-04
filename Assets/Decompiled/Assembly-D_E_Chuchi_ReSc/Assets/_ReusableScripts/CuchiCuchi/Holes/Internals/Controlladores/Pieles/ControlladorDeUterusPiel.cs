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
	public class ControlladorDeUterusPiel : CustomMonobehaviour
	{
		public MapaDeMaterialesDeFemaleQueSonPiel.Par vagInternalsInfo = new MapaDeMaterialesDeFemaleQueSonPiel.Par();

		[ReadOnlyUI]
		[SerializeField]
		private Material m_vagInternalsMaterial;

		private ControlladorDeShapeDeVagInternals m_controller;

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_fileds2 = new MaterialFieldsDeLayerIDs();

		[ReadOnlyUI]
		[SerializeField]
		private MaterialFieldsDeLayerIDs m_fileds3 = new MaterialFieldsDeLayerIDs();

		private CoolDown m_updateCoolDown = new CoolDown();

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			MapaDeMaterialFields mapaDeMaterialFields = Singleton<MaterialesFieldsNombres>.instance.Obtener();
			m_fileds2.Load(mapaDeMaterialFields.layer2);
			m_fileds3.Load(mapaDeMaterialFields.layer3);
			m_controller = this.GetComponentEnRoot<ControlladorDeShapeDeVagInternals>();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			Skin vagSkin;
			do
			{
				vagSkin = m_controller.internalsRenderer.GetComponent<Skin>();
				if (vagSkin == null)
				{
					yield return null;
				}
			}
			while (vagSkin == null);
			ICharacter componentEnRoot = this.GetComponentEnRoot<ICharacter>();
			ControlladorDeFemalePiel.LoadMaterial(vagInternalsInfo, componentEnRoot.bodyAnimator, this, ref m_vagInternalsMaterial);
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
				float num = m_controller.GetValorActual("PlieguesVerticales1") / 100f;
				float num2 = m_controller.GetValorActual("PlieguesVerticales2") / 100f;
				float num3 = m_controller.GetValorActual("PlieguesHorizontales1") / 100f;
				float num4 = m_controller.GetValorActual("PlieguesHorizontales2") / 100f;
				ValoresFlotantesMateriales.Set(m_vagInternalsMaterial, m_fileds2.normalFuerza, num * 1.5f, this);
				ValoresFlotantesMateriales.Set(m_vagInternalsMaterial, m_fileds2.secondaryNormalFuerza, num3 * 1.5f, this);
				ValoresFlotantesMateriales.Set(m_vagInternalsMaterial, m_fileds3.normalFuerza, num4 * 1.5f, this);
				ValoresFlotantesMateriales.Set(m_vagInternalsMaterial, m_fileds3.secondaryNormalFuerza, num2 * 1.5f, this);
			}
		}
	}
}
