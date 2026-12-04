using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.UI.Runtime.Modelos.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	public class InputsModel : ConfiguracionDeUsuarioModelo, IModeloBindableOnUIPanel, IConfigModel
	{
		[Toggle]
		[Label("Use Legacy Hand Rotation", "US")]
		[Descripcion("Switches between the old and new hand rotation systems. Inputs stay the same; only how the hand aligns and rotates is affected.", "US", fontSize = 11)]
		public bool useLegacyHandRotation;

		[Label("View Sensitivity", "US")]
		[Range(1f, 99f)]
		[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
		public float viewSensibility;

		[Label("View Horizontal Sensitivity", "US", fontSizeMod = 0.9f)]
		[Range(0.01f, 0.99f)]
		[Deslizable(decimalesDibujar = 2)]
		public float viewHorizontalSensibility;

		[Label("View Vertical Sensitivity", "US", fontSizeMod = 0.9f)]
		[Range(0.01f, 0.99f)]
		[Deslizable(decimalesDibujar = 2)]
		public float viewVerticalSensibility;

		[Label("Hand Sensitivity", "US")]
		[Range(1f, 99f)]
		[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
		public float viewPortSensibility;

		[Label("Hand Horizontal Sensitivity", "US", fontSizeMod = 0.9f)]
		[Range(0.01f, 0.99f)]
		[Deslizable(decimalesDibujar = 2)]
		public float viewPortHorizontalSensibility;

		[Label("Hand Vertical Sensitivity", "US", fontSizeMod = 0.9f)]
		[Range(0.01f, 0.99f)]
		[Deslizable(decimalesDibujar = 2)]
		public float viewPortVerticalSensibility;

		[Label("Hand Reverse Rotation", "US", fontSizeMod = 0.9f)]
		[Range(0.01f, 0.99f)]
		[Toggle]
		public bool toolInvertRotation;

		[Label("Depth Sensitivity", "US")]
		[Descripcion("Fowrward/Backwards movement of Hips, Hand, Tools", "US", fontSize = 12)]
		[Range(1f, 99f)]
		[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
		public float hipsSensibility;

		[Label("Depth Positive Sensitivity", "US", fontSizeMod = 0.9f)]
		[Label("Depth Negative Sensitivity", "US", fontSizeMod = 0.9f)]
		[Range(0.01f, 0.99f)]
		[AnalogeCalibrator(decimalesDibujar = 2)]
		public Vector2 hipsModsSensibility;

		[Modelo]
		public PoseEditingMode poseEditingMode = new PoseEditingMode();

		public override SeccionesDeConfiguracion.Sections tipo => SeccionesDeConfiguracion.Sections.inputs;

		public static void SendToConfig(InputsModel configModel)
		{
			ConfiguracionGeneralDeInputs instance = Singleton<ConfiguracionGeneralDeInputs>.instance;
			instance.useLegacyHandRotationMode = configModel.useLegacyHandRotation;
			instance.viewMovement.sensivilidadGeneral = MathfExtension.LerpConMedio(0.2f, 1f, 5f, Mathf.InverseLerp(1f, 99f, configModel.viewSensibility));
			instance.viewMovement.sensivilidadX = MathfExtension.LerpConMedio(2f / 3f, 1f, 1.5f, Mathf.InverseLerp(0.01f, 0.99f, configModel.viewHorizontalSensibility));
			instance.viewMovement.sensivilidadY = MathfExtension.LerpConMedio(2f / 3f, 1f, 1.5f, Mathf.InverseLerp(0.01f, 0.99f, configModel.viewVerticalSensibility));
			ConfiguracionGeneralDeInputs.Axis2D viewportRotation = instance.viewportRotation;
			float sensivilidadGeneral = (instance.viewportMovement.sensivilidadGeneral = MathfExtension.LerpConMedio(0.2f, 1f, 5f, Mathf.InverseLerp(1f, 99f, configModel.viewPortSensibility)));
			viewportRotation.sensivilidadGeneral = sensivilidadGeneral;
			ConfiguracionGeneralDeInputs.Axis2D viewportRotation2 = instance.viewportRotation;
			sensivilidadGeneral = (instance.viewportMovement.sensivilidadX = MathfExtension.LerpConMedio(2f / 3f, 1f, 1.5f, Mathf.InverseLerp(0.01f, 0.99f, configModel.viewPortHorizontalSensibility)));
			viewportRotation2.sensivilidadX = sensivilidadGeneral;
			ConfiguracionGeneralDeInputs.Axis2D viewportRotation3 = instance.viewportRotation;
			sensivilidadGeneral = (instance.viewportMovement.sensivilidadY = MathfExtension.LerpConMedio(2f / 3f, 1f, 1.5f, Mathf.InverseLerp(0.01f, 0.99f, configModel.viewPortVerticalSensibility)));
			viewportRotation3.sensivilidadY = sensivilidadGeneral;
			instance.viewportRotation.inverted = configModel.toolInvertRotation;
			instance.deepMovement.sensivilidadGeneral = MathfExtension.LerpConMedio(0.2f, 1f, 5f, Mathf.InverseLerp(1f, 99f, configModel.hipsSensibility));
			instance.deepMovement.sensivilidadPostiva = MathfExtension.LerpConMedio(2f / 3f, 1f, 1.5f, Mathf.InverseLerp(0.01f, 0.99f, configModel.hipsModsSensibility.x));
			instance.deepMovement.sensivilidadNegativa = MathfExtension.LerpConMedio(2f / 3f, 1f, 1.5f, Mathf.InverseLerp(0.01f, 0.99f, configModel.hipsModsSensibility.y));
			instance.poseEditingMovement.sensivilidadGeneral = MathfExtension.LerpConMedio(0.2f, 1f, 5f, Mathf.InverseLerp(1f, 99f, configModel.poseEditingMode.viewMoveSensibility));
			instance.poseEditingRotation.sensivilidadGeneral = MathfExtension.LerpConMedio(0.2f, 1f, 5f, Mathf.InverseLerp(1f, 99f, configModel.poseEditingMode.viewRotSensibility));
		}

		public static InputsModel FromConfig(ConfiguracionGeneralDeInputs.User_Data data)
		{
			return new InputsModel
			{
				useLegacyHandRotation = data.useLegacyHandRotation,
				viewSensibility = Mathf.Lerp(1f, 99f, MathfExtension.InverseLerpConMedio(0.2f, 1f, 5f, data.viewMovement.general)),
				viewHorizontalSensibility = Mathf.Lerp(0.01f, 0.99f, MathfExtension.InverseLerpConMedio(2f / 3f, 1f, 1.5f, data.viewMovement.x)),
				viewVerticalSensibility = Mathf.Lerp(0.01f, 0.99f, MathfExtension.InverseLerpConMedio(2f / 3f, 1f, 1.5f, data.viewMovement.y)),
				viewPortSensibility = Mathf.Lerp(1f, 99f, MathfExtension.InverseLerpConMedio(0.2f, 1f, 5f, data.viewportMovement.general)),
				viewPortHorizontalSensibility = Mathf.Lerp(0.01f, 0.99f, MathfExtension.InverseLerpConMedio(2f / 3f, 1f, 1.5f, data.viewportMovement.x)),
				viewPortVerticalSensibility = Mathf.Lerp(0.01f, 0.99f, MathfExtension.InverseLerpConMedio(2f / 3f, 1f, 1.5f, data.viewportMovement.y)),
				toolInvertRotation = data.viewportRotation.inverted,
				hipsSensibility = Mathf.Lerp(1f, 99f, MathfExtension.InverseLerpConMedio(0.2f, 1f, 5f, data.deepMovement.general)),
				hipsModsSensibility = 
				{
					x = Mathf.Lerp(0.01f, 0.99f, MathfExtension.InverseLerpConMedio(2f / 3f, 1f, 1.5f, data.deepMovement.postiva)),
					y = Mathf.Lerp(0.01f, 0.99f, MathfExtension.InverseLerpConMedio(2f / 3f, 1f, 1.5f, data.deepMovement.negativa))
				},
				poseEditingMode = 
				{
					viewMoveSensibility = Mathf.Lerp(1f, 99f, MathfExtension.InverseLerpConMedio(0.2f, 1f, 5f, data.poseEditingMovement.general)),
					viewRotSensibility = Mathf.Lerp(1f, 99f, MathfExtension.InverseLerpConMedio(0.2f, 1f, 5f, data.poseEditingRotation.general))
				}
			};
		}

		public static InputsModel FromDiskConfig()
		{
			return FromConfig(Singleton<ConfiguracionGeneralDeInputs>.instance.fromDisk);
		}

		public static InputsModel FromCurrentConfig()
		{
			return FromConfig(Singleton<ConfiguracionGeneralDeInputs>.instance.current);
		}

		public static InputsModel FromDefaultConfig()
		{
			return FromConfig(ConfiguracionGeneralDeInputs.User_Data.@default);
		}
	}
}
