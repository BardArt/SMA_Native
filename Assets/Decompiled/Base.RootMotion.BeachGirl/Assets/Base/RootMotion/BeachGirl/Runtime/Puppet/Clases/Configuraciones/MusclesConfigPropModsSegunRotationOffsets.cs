using System;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Puppet.Clases.Configuraciones
{
	[Serializable]
	public class MusclesConfigPropModsSegunRotationOffsets : ConfiguracionParaTarget<MusclesConfigPropModsSegunRotationOffsets>
	{
		[Header("Spine")]
		public MusclePropModsSegunRotationOffsets hips = MusclePropModsSegunRotationOffsets.defaultActivado;

		public MusclePropModsSegunRotationOffsets spine1 = MusclePropModsSegunRotationOffsets.defaultActivado;

		public MusclePropModsSegunRotationOffsets spine2 = MusclePropModsSegunRotationOffsets.defaultActivado;

		public MusclePropModsSegunRotationOffsets neck = MusclePropModsSegunRotationOffsets.softActivado;

		public MusclePropModsSegunRotationOffsets head = MusclePropModsSegunRotationOffsets.softActivado;

		[Header("Legs")]
		public MusclePropModsSegunRotationOffsets thighs = MusclePropModsSegunRotationOffsets.defaultActivado;

		public MusclePropModsSegunRotationOffsets calfs = MusclePropModsSegunRotationOffsets.defaultActivado;

		public MusclePropModsSegunRotationOffsets feets = MusclePropModsSegunRotationOffsets.defaultActivado;

		[Header("Arms")]
		public MusclePropModsSegunRotationOffsets shoulders = MusclePropModsSegunRotationOffsets.defaultActivado;

		public MusclePropModsSegunRotationOffsets upperarms = MusclePropModsSegunRotationOffsets.defaultActivado;

		public MusclePropModsSegunRotationOffsets forearms = MusclePropModsSegunRotationOffsets.defaultActivado;

		public MusclePropModsSegunRotationOffsets hands = MusclePropModsSegunRotationOffsets.defaultActivado;

		public static MusclesConfigPropModsSegunRotationOffsets defaultDesactivado => new MusclesConfigPropModsSegunRotationOffsets
		{
			hips = MusclePropModsSegunRotationOffsets.defaultDesactivado,
			spine1 = MusclePropModsSegunRotationOffsets.defaultDesactivado,
			spine2 = MusclePropModsSegunRotationOffsets.defaultDesactivado,
			neck = MusclePropModsSegunRotationOffsets.softDesactivado,
			head = MusclePropModsSegunRotationOffsets.softDesactivado,
			thighs = MusclePropModsSegunRotationOffsets.defaultDesactivado,
			calfs = MusclePropModsSegunRotationOffsets.defaultDesactivado,
			feets = MusclePropModsSegunRotationOffsets.defaultDesactivado,
			shoulders = MusclePropModsSegunRotationOffsets.defaultDesactivado,
			upperarms = MusclePropModsSegunRotationOffsets.defaultDesactivado,
			forearms = MusclePropModsSegunRotationOffsets.defaultDesactivado,
			hands = MusclePropModsSegunRotationOffsets.defaultDesactivado
		};

		protected override void OnAplicarOnFemale(MusclesConfigPropModsSegunRotationOffsets target, FemaleAnimController controller)
		{
			target.hips = hips;
			target.spine1 = spine1;
			target.spine2 = spine2;
			target.neck = neck;
			target.head = head;
			target.thighs = thighs;
			target.calfs = calfs;
			target.feets = feets;
			target.shoulders = shoulders;
			target.upperarms = upperarms;
			target.forearms = forearms;
			target.hands = hands;
		}
	}
}
