using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Interactables
{
	public class RecorridoDeMassgeOnMaleBody : CustomMonobehaviour
	{
		public enum Recorrido
		{
			None,
			Chest,
			Nipple,
			Shoulder,
			Abdomen,
			Groin,
			Leg,
			Calf
		}

		[SerializeField]
		private InteraccionRootRecorridoCircular m_Chest_R;

		[SerializeField]
		private InteraccionRootRecorridoCircular m_Chest_L;

		[SerializeField]
		private InteraccionRootRecorridoCircular m_Nipple_R;

		[SerializeField]
		private InteraccionRootRecorridoCircular m_Nipple_L;

		[SerializeField]
		private InteraccionRootRecorridoCircular m_Shoulder_R;

		[SerializeField]
		private InteraccionRootRecorridoCircular m_Shoulder_L;

		[SerializeField]
		private InteraccionRootRecorridoCircular m_Abdomen_R;

		[SerializeField]
		private InteraccionRootRecorridoCircular m_Abdomen_L;

		[SerializeField]
		private InteraccionRootRecorridoCircular m_Groin_R;

		[SerializeField]
		private InteraccionRootRecorridoCircular m_Groin_L;

		[SerializeField]
		private InteraccionRootRecorridoCircular m_Leg_R;

		[SerializeField]
		private InteraccionRootRecorridoCircular m_Leg_L;

		[SerializeField]
		private InteraccionRootRecorridoCircular m_Calf_R;

		[SerializeField]
		private InteraccionRootRecorridoCircular m_Calf_L;

		[SerializeField]
		private Transform m_KneeApoyo_R;

		[SerializeField]
		private Transform m_KneeApoyo_L;

		[SerializeField]
		private Transform m_LegApoyo_R;

		[SerializeField]
		private Transform m_LegApoyo_L;

		[SerializeField]
		private Transform m_ChestApoyo_R;

		[SerializeField]
		private Transform m_ChestApoyo_L;

		[SerializeField]
		private Transform m_AbdomenApoyo_R;

		[SerializeField]
		private Transform m_AbdomenApoyo_L;

		[SerializeField]
		private Transform m_ShoulderApoyo_R;

		[SerializeField]
		private Transform m_ShoulderApoyo_L;

		[SerializeField]
		private Transform m_GroinApoyo_R;

		[SerializeField]
		private Transform m_GroinApoyo_L;

		public InteraccionRootRecorridoCircular Chest_R => m_Chest_R;

		public InteraccionRootRecorridoCircular Chest_L => m_Chest_L;

		public InteraccionRootRecorridoCircular Nipple_R => m_Nipple_R;

		public InteraccionRootRecorridoCircular Nipple_L => m_Nipple_L;

		public InteraccionRootRecorridoCircular Shoulder_R => m_Shoulder_R;

		public InteraccionRootRecorridoCircular Shoulder_L => m_Shoulder_L;

		public InteraccionRootRecorridoCircular Abdomen_R => m_Abdomen_R;

		public InteraccionRootRecorridoCircular Abdomen_L => m_Abdomen_L;

		public InteraccionRootRecorridoCircular Groin_R => m_Groin_R;

		public InteraccionRootRecorridoCircular Groin_L => m_Groin_L;

		public InteraccionRootRecorridoCircular Leg_R => m_Leg_R;

		public InteraccionRootRecorridoCircular Leg_L => m_Leg_L;

		public InteraccionRootRecorridoCircular Calf_R => m_Calf_R;

		public InteraccionRootRecorridoCircular Calf_L => m_Calf_L;

		public Transform KneeApoyo_R => m_KneeApoyo_R;

		public Transform KneeApoyo_L => m_KneeApoyo_L;

		public Transform LegApoyo_R => m_LegApoyo_R;

		public Transform LegApoyo_L => m_LegApoyo_L;

		public Transform ChestApoyo_R => m_ChestApoyo_R;

		public Transform ChestApoyo_L => m_ChestApoyo_L;

		public Transform AbdomenApoyo_R => m_AbdomenApoyo_R;

		public Transform AbdomenApoyo_L => m_AbdomenApoyo_L;

		public InteraccionRootRecorridoCircular GetRecorrido(Recorrido recorrido, Side side)
		{
			return recorrido switch
			{
				Recorrido.Chest => GetRecorrido((r: m_Chest_R, l: m_Chest_L), side), 
				Recorrido.Nipple => GetRecorrido((r: m_Nipple_R, l: m_Nipple_L), side), 
				Recorrido.Shoulder => GetRecorrido((r: m_Shoulder_R, l: m_Shoulder_L), side), 
				Recorrido.Abdomen => GetRecorrido((r: m_Abdomen_R, l: m_Abdomen_L), side), 
				Recorrido.Groin => GetRecorrido((r: m_Groin_R, l: m_Groin_L), side), 
				Recorrido.Leg => GetRecorrido((r: m_Leg_R, l: m_Leg_L), side), 
				Recorrido.Calf => GetRecorrido((r: m_Calf_R, l: m_Calf_L), side), 
				_ => throw new ArgumentOutOfRangeException(recorrido.ToString()), 
			};
		}

		private InteraccionRootRecorridoCircular GetRecorrido((InteraccionRootRecorridoCircular r, InteraccionRootRecorridoCircular l) par, Side side)
		{
			return side switch
			{
				Side.L => par.l, 
				Side.R => par.r, 
				_ => throw new ArgumentOutOfRangeException(side.ToString()), 
			};
		}

		public Transform GetApoyo(PuntoDeApoyoSobreMaleBody apoyo, Side side)
		{
			return apoyo switch
			{
				PuntoDeApoyoSobreMaleBody.Knee => GetApoyo((r: m_KneeApoyo_R, l: m_KneeApoyo_L), side), 
				PuntoDeApoyoSobreMaleBody.Leg => GetApoyo((r: m_LegApoyo_R, l: m_LegApoyo_L), side), 
				PuntoDeApoyoSobreMaleBody.Chest => GetApoyo((r: m_ChestApoyo_R, l: m_ChestApoyo_L), side), 
				PuntoDeApoyoSobreMaleBody.Abdomen => GetApoyo((r: m_AbdomenApoyo_R, l: m_AbdomenApoyo_L), side), 
				PuntoDeApoyoSobreMaleBody.Sholder => GetApoyo((r: m_ShoulderApoyo_R, l: m_ShoulderApoyo_L), side), 
				PuntoDeApoyoSobreMaleBody.Groin => GetApoyo((r: m_GroinApoyo_R, l: m_GroinApoyo_L), side), 
				_ => throw new ArgumentOutOfRangeException(apoyo.ToString()), 
			};
		}

		private Transform GetApoyo((Transform r, Transform l) par, Side side)
		{
			return side switch
			{
				Side.L => par.l, 
				Side.R => par.r, 
				_ => throw new ArgumentOutOfRangeException(side.ToString()), 
			};
		}
	}
}
