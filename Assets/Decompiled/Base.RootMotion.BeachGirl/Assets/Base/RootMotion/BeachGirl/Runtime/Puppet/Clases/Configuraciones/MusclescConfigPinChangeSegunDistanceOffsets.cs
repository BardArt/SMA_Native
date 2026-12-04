using System;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Puppet.Clases.Configuraciones
{
	[Serializable]
	public class MusclescConfigPinChangeSegunDistanceOffsets : ConfiguracionParaTarget<MusclescConfigPinChangeSegunDistanceOffsets>
	{
		[Header("Spine")]
		public MusclePinChangeSegunDistanceOffsets hips = MusclePinChangeSegunDistanceOffsets.defaultActivado;

		public MusclePinChangeSegunDistanceOffsets spine1 = MusclePinChangeSegunDistanceOffsets.defaultActivado;

		public MusclePinChangeSegunDistanceOffsets spine2 = MusclePinChangeSegunDistanceOffsets.defaultActivado;

		public MusclePinChangeSegunDistanceOffsets neck = MusclePinChangeSegunDistanceOffsets.softActivado;

		public MusclePinChangeSegunDistanceOffsets head = MusclePinChangeSegunDistanceOffsets.softActivado;

		[Header("Legs")]
		public MusclePinChangeSegunDistanceOffsets thighs = MusclePinChangeSegunDistanceOffsets.defaultActivado;

		public MusclePinChangeSegunDistanceOffsets calfs = MusclePinChangeSegunDistanceOffsets.defaultActivado;

		public MusclePinChangeSegunDistanceOffsets feets = MusclePinChangeSegunDistanceOffsets.defaultActivado;

		[Header("Arms")]
		public MusclePinChangeSegunDistanceOffsets shoulders = MusclePinChangeSegunDistanceOffsets.defaultActivado;

		public MusclePinChangeSegunDistanceOffsets upperarms = MusclePinChangeSegunDistanceOffsets.defaultActivado;

		public MusclePinChangeSegunDistanceOffsets forearms = MusclePinChangeSegunDistanceOffsets.defaultActivado;

		public MusclePinChangeSegunDistanceOffsets hands = MusclePinChangeSegunDistanceOffsets.defaultActivado;

		public static MusclescConfigPinChangeSegunDistanceOffsets defaultDesactivado => new MusclescConfigPinChangeSegunDistanceOffsets
		{
			hips = MusclePinChangeSegunDistanceOffsets.defaultDesactivado,
			spine1 = MusclePinChangeSegunDistanceOffsets.defaultDesactivado,
			spine2 = MusclePinChangeSegunDistanceOffsets.defaultDesactivado,
			neck = MusclePinChangeSegunDistanceOffsets.softDesactivado,
			head = MusclePinChangeSegunDistanceOffsets.softDesactivado,
			thighs = MusclePinChangeSegunDistanceOffsets.defaultDesactivado,
			calfs = MusclePinChangeSegunDistanceOffsets.defaultDesactivado,
			feets = MusclePinChangeSegunDistanceOffsets.defaultDesactivado,
			shoulders = MusclePinChangeSegunDistanceOffsets.defaultDesactivado,
			upperarms = MusclePinChangeSegunDistanceOffsets.defaultDesactivado,
			forearms = MusclePinChangeSegunDistanceOffsets.defaultDesactivado,
			hands = MusclePinChangeSegunDistanceOffsets.defaultDesactivado
		};

		protected override void OnAplicarOnFemale(MusclescConfigPinChangeSegunDistanceOffsets target, FemaleAnimController controller)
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
