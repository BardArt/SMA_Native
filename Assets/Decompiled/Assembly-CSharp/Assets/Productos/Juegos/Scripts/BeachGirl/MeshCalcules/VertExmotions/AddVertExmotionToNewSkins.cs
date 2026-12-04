using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Skins;
using Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts;
using Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts.Updaters;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Kalagaan;
using UnityEngine;

namespace Assets.Productos.Juegos.Scripts.BeachGirl.MeshCalcules.VertExmotions
{
	public class AddVertExmotionToNewSkins : CustomMonobehaviour
	{
		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Singleton<ConfiguradorDeSkins>.instance.adding += Instance_adding;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<ConfiguradorDeSkins>.IsInScene)
			{
				Singleton<ConfiguradorDeSkins>.instance.adding -= Instance_adding;
			}
		}

		private void Instance_adding(SkinnedMeshRenderer renderer, Animator source, SkinConfig config, ICharacterSkinMeshConfig charConfig = null, object extraData = null, Transform ownArmature = null)
		{
			if (config.usarVertExmotion)
			{
				VertExmotion.SetSensorsCount();
				VertExmotion componentNotNull = renderer.GetComponentNotNull<VertExmotion>();
				componentNotNull.m_params.usePaintDataFromMeshColors = true;
				componentNotNull.m_normalCorrection = 1f;
				componentNotNull.m_normalSmooth = 0.05f;
				componentNotNull.m_useVertexBufferMode = config.usarVertExmotionVB;
				renderer.GetComponentNotNull<VertExmotionUpdater>();
				LoadSensoresDeMainCharacter componentNotNull2 = renderer.GetComponentNotNull<LoadSensoresDeMainCharacter>();
				componentNotNull2.layer = GetLayerFromExtraData(extraData);
				componentNotNull2.loadFromMainCharacter = (componentNotNull2.loadFromSelfCharacter = true);
			}
		}

		private SensorConLayers.Layer GetLayerFromExtraData(object extraData)
		{
			if (!(extraData is MapaDeRopa.RopaData ropaData))
			{
				return SensorConLayers.Layer.skin;
			}
			switch (ropaData.layer)
			{
			case RopaLayer.debajoDeRopaInterior:
			case RopaLayer.ropaInterior:
			case RopaLayer.debajoDeRopa:
				return SensorConLayers.Layer.ropaInterior;
			case RopaLayer.ropa:
			case RopaLayer.debajoDeAccesorios:
				return SensorConLayers.Layer.ropa;
			case RopaLayer.accesorios:
			case RopaLayer.debajoDeAbrigo:
			case RopaLayer.abrigo:
				return SensorConLayers.Layer.ropaExterior;
			default:
				throw new ArgumentOutOfRangeException(ropaData.layer.ToString());
			}
		}
	}
}
