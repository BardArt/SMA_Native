using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.UI.Runtime.Modelos.Abstracts;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets.TValle.Inputs.Runtime.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using InputIcons;
using TMPro;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	public class KeyBindsModel : ConfiguracionDeUsuarioModelo, IModeloBindableOnUIPanel, IConfigModel
	{
		[Serializable]
		[Modelo]
		[Label("Player Controls", alignment = TextAlignmentOptions.Midline, fontStyle = FontStyles.Bold)]
		[Panel(tipo = TipoDePanel.scrollableFlotante, height = 1185)]
		public class PlayerControls
		{
			[InIcMulti]
			[Label("Walk", "US")]
			public MiltiKeyBindData Walk = new MiltiKeyBindData(SMAInputSytem.Inputs.Walk, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.Composite,
				bindingType = InputIconsUtility.BindingType.Up
			}, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.Composite,
				bindingType = InputIconsUtility.BindingType.Down
			}, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.Composite,
				bindingType = InputIconsUtility.BindingType.Left
			}, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.Composite,
				bindingType = InputIconsUtility.BindingType.Right
			});

			[InIcMulti]
			[Label("Depth & Height Adjustment", "US")]
			[DescripcionLocalizado("Adjust crouch height, device reach, and other context-sensitive controls.", "US")]
			public MiltiKeyBindData AnalogueSlider = new MiltiKeyBindData(SMAInputSytem.Inputs.AnalogueSlider, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.Composite,
				bindingType = InputIconsUtility.BindingType.Positive
			}, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.Composite,
				bindingType = InputIconsUtility.BindingType.Negative
			});

			[InIcSingle]
			[Label("Open Operations Hub", "US")]
			public SingleKeyBindData TabMenu = new SingleKeyBindData(SMAInputSytem.Inputs.TabMenu, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Interact", "US")]
			public SingleKeyBindData Interact = new SingleKeyBindData(SMAInputSytem.Inputs.Interact, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Hold to Grab / Use", "US")]
			[DescripcionLocalizado("Hold to gradually close your hand and maintain your grip or to Use current Device", "US")]
			public SingleKeyBindData HoldToGrab = new SingleKeyBindData(SMAInputSytem.Inputs.HoldToGrab, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Hold to Look Around", "US")]
			[DescripcionLocalizado("Hold to freely look around without changing your body's direction.", "US")]
			public SingleKeyBindData HoldToLook = new SingleKeyBindData(SMAInputSytem.Inputs.HoldToLook, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Hold for Fine Adjustment", "US")]
			[DescripcionLocalizado("Hold to enable precise adjustments. Use Depth and Height Adjustment to control your crouch level, or move the mouse to rotate the active device when one is in use.", "US")]
			public SingleKeyBindData HoldToCrouch = new SingleKeyBindData(SMAInputSytem.Inputs.HoldToCrouch, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Hold for Faster Actions", "US")]
			[DescripcionLocalizado("Increase the speed of adjustable actions and movements.", "US")]
			public SingleKeyBindData HoldToFast = new SingleKeyBindData(SMAInputSytem.Inputs.HoldToFast, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Hold for Slower Actions", "US")]
			[DescripcionLocalizado("Reduce the speed of adjustable actions for greater precision.", "US")]
			public SingleKeyBindData HoldToSlow = new SingleKeyBindData(SMAInputSytem.Inputs.HoldToSlow, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Hold to Align Body with View", "US")]
			[DescripcionLocalizado("Hold while looking around to precisely align your body with your view direction.", "US")]
			public SingleKeyBindData HoldToSyncBodyAndHead = new SingleKeyBindData(SMAInputSytem.Inputs.HoldToSyncBodyAndHead, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Toggle Clothing", "US")]
			public SingleKeyBindData ToggleClothing = new SingleKeyBindData(SMAInputSytem.Inputs.ToggleClothing, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Toggle Objectives", "US")]
			public SingleKeyBindData ToggleObjectives = new SingleKeyBindData(SMAInputSytem.Inputs.ToggleObjectives, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Toggle Hand", "US")]
			public SingleKeyBindData Tool1 = new SingleKeyBindData(SMAInputSytem.Inputs.Tool1, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Toggle Finger", "US")]
			public SingleKeyBindData Tool2 = new SingleKeyBindData(SMAInputSytem.Inputs.Tool2, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Toggle Phone", "US")]
			public SingleKeyBindData Tool3 = new SingleKeyBindData(SMAInputSytem.Inputs.Tool3, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Toggle Studio Camera", "US")]
			public SingleKeyBindData Tool4 = new SingleKeyBindData(SMAInputSytem.Inputs.Tool4, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Toggle Oral X-Ray View", "US")]
			public SingleKeyBindData Tool9 = new SingleKeyBindData(SMAInputSytem.Inputs.Tool9, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Toggle Pelvic X-Ray View", "US")]
			public SingleKeyBindData Tool10 = new SingleKeyBindData(SMAInputSytem.Inputs.Tool10, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Switch In-Use Device Function", "US")]
			[DescripcionLocalizado("Switch between the available functions of the current device. For example, the phone can save characters, poses, outfits, or makeup presets.", "US")]
			public SingleKeyBindData ToolModeChange = new SingleKeyBindData(SMAInputSytem.Inputs.ToolModeChange, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Lower Crouch", "US")]
			public SingleKeyBindData LowerCrouch = new SingleKeyBindData(SMAInputSytem.Inputs.LowerCrouch, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Raise Crouch", "US")]
			public SingleKeyBindData RaiseCrouch = new SingleKeyBindData(SMAInputSytem.Inputs.RaiseCrouch, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Toggle Transparency", "US")]
			public SingleKeyBindData ToggleTransparent = new SingleKeyBindData(SMAInputSytem.Inputs.ToggleTransparent, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});
		}

		[Serializable]
		[Modelo]
		[Label("Pose Editing / Free Cam Controls", alignment = TextAlignmentOptions.Midline, fontStyle = FontStyles.Bold)]
		[Panel(tipo = TipoDePanel.scrollableFlotante, height = 535)]
		public class FreeCam
		{
			[InIcSingle]
			[Label("Look Around / Free Fly", "US")]
			public SingleKeyBindData LookAround = new SingleKeyBindData(SMAInputSytem.Inputs.LookAround, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcMulti]
			[Label("Fly", "US")]
			public MiltiKeyBindData Fly = new MiltiKeyBindData(SMAInputSytem.Inputs.Fly, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.Composite,
				bindingType = InputIconsUtility.BindingType.Up
			}, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.Composite,
				bindingType = InputIconsUtility.BindingType.Down
			}, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.Composite,
				bindingType = InputIconsUtility.BindingType.Left
			}, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.Composite,
				bindingType = InputIconsUtility.BindingType.Right
			});

			[InIcSingle]
			[Label("Fly Up", "US")]
			public SingleKeyBindData FlyUp = new SingleKeyBindData(SMAInputSytem.Inputs.FlyUp, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Fly Down", "US")]
			public SingleKeyBindData FlyDown = new SingleKeyBindData(SMAInputSytem.Inputs.FlyDown, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Fly Faster", "US")]
			public SingleKeyBindData FlyFaster = new SingleKeyBindData(SMAInputSytem.Inputs.FlyFaster, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Fly Slower", "US")]
			public SingleKeyBindData FlySlower = new SingleKeyBindData(SMAInputSytem.Inputs.FlySlower, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Pan", "US")]
			public SingleKeyBindData Pan = new SingleKeyBindData(SMAInputSytem.Inputs.Pan, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Focus Selection", "US")]
			public SingleKeyBindData FocusCamera = new SingleKeyBindData(SMAInputSytem.Inputs.FocusCamera, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcCombo1]
			[Label("Orbit", "US")]
			public Combo1KeyBindData Orbit = new Combo1KeyBindData(SMAInputSytem.Inputs.Orbit, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.Composite,
				bindingType = InputIconsUtility.BindingType.Modifier
			}, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.Composite,
				bindingType = InputIconsUtility.BindingType.Binding
			});
		}

		[Serializable]
		[Modelo]
		[Label("Pose Editing Controls", alignment = TextAlignmentOptions.Midline, fontStyle = FontStyles.Bold)]
		[Panel(tipo = TipoDePanel.scrollableFlotante, height = 385)]
		public class PoseEditingControls
		{
			[InIcSingle]
			[Label("Select Bone", "US")]
			public SingleKeyBindData SelectBone = new SingleKeyBindData(SMAInputSytem.Inputs.SelectBone, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Hold to Ignore IK", "US")]
			public SingleKeyBindData HoldToDisableIKs = new SingleKeyBindData(SMAInputSytem.Inputs.HoldToDisableIKs, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Rotate Gizmo", "US")]
			public SingleKeyBindData SwitchToRotate = new SingleKeyBindData(SMAInputSytem.Inputs.SwitchToRotate, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Move Gizmo", "US")]
			public SingleKeyBindData SwitchToMove = new SingleKeyBindData(SMAInputSytem.Inputs.SwitchToMove, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Undo", "US")]
			public SingleKeyBindData Undo = new SingleKeyBindData(SMAInputSytem.Inputs.Undo, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});

			[InIcSingle]
			[Label("Redo", "US")]
			public SingleKeyBindData Redo = new SingleKeyBindData(SMAInputSytem.Inputs.Redo, new II_BindingToRebind
			{
				compositeType = InputIconsUtility.CompositeType.NonComposite,
				bindingType = InputIconsUtility.BindingType.Up
			});
		}

		[Modelo]
		public PlayerControls playerControls = new PlayerControls();

		[Modelo]
		public FreeCam freeCam = new FreeCam();

		[Modelo]
		public PoseEditingControls poseEditingControls = new PoseEditingControls();

		public override SeccionesDeConfiguracion.Sections tipo => SeccionesDeConfiguracion.Sections.keyboardMouse;

		protected override void Binded(IUIPanel to)
		{
			base.Binded(to);
			IUIElemento iUIElemento = to?.elementoPorModelo["Apply"];
			IUIElemento iUIElemento2 = to?.elementoPorModelo["Cancel"];
			IUIElemento obj = to?.elementoPorModelo["Reset"];
			iUIElemento.transform.gameObject.SetActive(value: false);
			iUIElemento2.transform.gameObject.SetActive(value: false);
			obj.transform.gameObject.SetActive(value: false);
		}

		public static void SendToConfig(KeyBindsModel configModel)
		{
			_ = Singleton<ConfiguracionGeneralDeInputs>.instance;
		}

		public static KeyBindsModel FromConfig(ConfiguracionGeneralDeInputs.User_Data data)
		{
			return new KeyBindsModel();
		}

		public static KeyBindsModel FromDiskConfig()
		{
			return FromConfig(Singleton<ConfiguracionGeneralDeInputs>.instance.fromDisk);
		}

		public static KeyBindsModel FromCurrentConfig()
		{
			return FromConfig(Singleton<ConfiguracionGeneralDeInputs>.instance.current);
		}

		public static KeyBindsModel FromDefaultConfig()
		{
			return FromConfig(ConfiguracionGeneralDeInputs.User_Data.@default);
		}
	}
}
