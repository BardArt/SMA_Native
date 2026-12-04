using System.Collections.Generic;
using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Controllers;

namespace Assets.Base.Controllers.Runtime
{
	public interface IRecostableConFemaleAnimPose : IRecostable
	{
		public delegate void ValidadorHandler(FemaleAnimatedPoseIDs current, ref List<FemaleAnimatedRecostarseIDs> result);

		event ValidadorHandler getNextPostValidator;

		event ValidadorHandler getPreviusPostValidator;

		void GetNext(FemaleAnimatedPoseIDs current, ref List<FemaleAnimatedRecostarseIDs> next);

		void GetPrevius(FemaleAnimatedPoseIDs current, ref List<FemaleAnimatedRecostarseIDs> previus);
	}
}
