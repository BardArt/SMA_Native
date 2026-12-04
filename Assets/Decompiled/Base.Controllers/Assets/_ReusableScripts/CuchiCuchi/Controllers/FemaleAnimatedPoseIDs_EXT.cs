using System;
using System.Linq;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers
{
	public static class FemaleAnimatedPoseIDs_EXT
	{
		public static bool EsRecostadaAnim(this FemaleAnimatedPoseIDs id)
		{
			if (id == FemaleAnimatedPoseIDs.None)
			{
				return false;
			}
			return typeof(FemaleAnimatedRecostarseIDs).GetEnumValoresIntSet().Contains((int)id);
		}

		public static bool EsRecostadaGineAnim(this FemaleAnimatedPoseIDs id)
		{
			switch (id)
			{
			case FemaleAnimatedPoseIDs.None:
				return false;
			case FemaleAnimatedPoseIDs.sentarse:
			case FemaleAnimatedPoseIDs.acostarseEnGine:
				return true;
			default:
				return false;
			}
		}

		public static TipoDePose GetTipoDePoseDeAnimPose(this FemaleAnimatedPoseIDs id)
		{
			return id switch
			{
				FemaleAnimatedPoseIDs.None => TipoDePose.dePieRigida, 
				FemaleAnimatedPoseIDs.camillaOralSmall => TipoDePose.doggy_ApoyoManosRodillas, 
				FemaleAnimatedPoseIDs.camillaOralBig => TipoDePose.doggy_ApoyoManosRodillas, 
				FemaleAnimatedPoseIDs.camillaCow => TipoDePose.dePieWallFrontPiernasAbiertas_ApoyoManosPies, 
				FemaleAnimatedPoseIDs.camillaCowInv => TipoDePose.dePieWallBackDoblada_ApoyoManosPies, 
				FemaleAnimatedPoseIDs.sentarse => TipoDePose.Anim_Sentada_ApoyoPelvis, 
				FemaleAnimatedPoseIDs.sentarseEnCamilla => TipoDePose.Anim_Sentada_ApoyoPelvisManos, 
				FemaleAnimatedPoseIDs.acostarseEnCamilla => TipoDePose.Anim_Acostada_ApoyoPelvisHombros, 
				FemaleAnimatedPoseIDs.acostarseBocaAbajoEnCamilla => TipoDePose.Anim_AcostadaBocaAbajo_ApoyoPelvisCodosManos, 
				FemaleAnimatedPoseIDs.doggyEnCamilla => TipoDePose.Anim_Doggy_ApoyoRodillasCodos, 
				FemaleAnimatedPoseIDs.acostarseEnGine => TipoDePose.Anim_Gine, 
				_ => throw new ArgumentOutOfRangeException(id.ToString()), 
			};
		}

		public static bool PuedeEjecutarseGOTO(this FemaleAnimController controller)
		{
			FemaleAnimatedPoseIDs animatedPoseID = controller.animatedPoseID;
			if (animatedPoseID == FemaleAnimatedPoseIDs.None || animatedPoseID == FemaleAnimatedPoseIDs.sentarse)
			{
				return true;
			}
			return false;
		}
	}
}
