using System.Collections.Generic;
using Assets.Base.Behaviours.Runtime.Anims;
using Assets.Base.Controllers.Runtime;
using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Controllers;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones
{
	public class SillaRecostable : SillaGenerica, IRecostableConFemaleAnimPose, IRecostable
	{
		public event IRecostableConFemaleAnimPose.ValidadorHandler getNextPostValidator;

		public event IRecostableConFemaleAnimPose.ValidadorHandler getPreviusPostValidator;

		public void GetNext(FemaleAnimatedPoseIDs current, ref List<FemaleAnimatedRecostarseIDs> next)
		{
			if (current != FemaleAnimatedPoseIDs.sentarse)
			{
				next.Add(FemaleAnimatedRecostarseIDs.sentarse);
			}
			this.getNextPostValidator?.Invoke(current, ref next);
		}

		public void GetPrevius(FemaleAnimatedPoseIDs current, ref List<FemaleAnimatedRecostarseIDs> previus)
		{
			if (current.EsRecostadaAnim())
			{
				previus.Add(FemaleAnimatedRecostarseIDs.None);
			}
			this.getPreviusPostValidator?.Invoke(current, ref previus);
		}
	}
}
