using System;
using System.Collections.Generic;
using Assets.Base.Behaviours.Runtime.Anims;
using Assets.Base.Controllers.Runtime;
using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Controllers;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.StandardizedPatient
{
	public class CamillaRecostable : SillaGenerica, IRecostableConFemaleAnimPose, IRecostable
	{
		public event IRecostableConFemaleAnimPose.ValidadorHandler getNextPostValidator;

		public event IRecostableConFemaleAnimPose.ValidadorHandler getPreviusPostValidator;

		public void GetNext(FemaleAnimatedPoseIDs current, ref List<FemaleAnimatedRecostarseIDs> next)
		{
			try
			{
				if (!current.EsRecostadaAnim())
				{
					next.Add(FemaleAnimatedRecostarseIDs.sentarseEnCamilla);
					return;
				}
				switch (current)
				{
				case FemaleAnimatedPoseIDs.sentarse:
				case FemaleAnimatedPoseIDs.sentarseEnCamilla:
					next.Add(FemaleAnimatedRecostarseIDs.acostarseEnCamilla);
					break;
				case FemaleAnimatedPoseIDs.acostarseEnCamilla:
					next.Add(FemaleAnimatedRecostarseIDs.acostarseBocaAbajoEnCamilla);
					break;
				case FemaleAnimatedPoseIDs.acostarseBocaAbajoEnCamilla:
					next.Add(FemaleAnimatedRecostarseIDs.doggyEnCamilla);
					break;
				case FemaleAnimatedPoseIDs.doggyEnCamilla:
					break;
				default:
					throw new ArgumentOutOfRangeException(current.ToString());
				}
			}
			finally
			{
				this.getNextPostValidator?.Invoke(current, ref next);
			}
		}

		public void GetPrevius(FemaleAnimatedPoseIDs current, ref List<FemaleAnimatedRecostarseIDs> previus)
		{
			try
			{
				if (current.EsRecostadaAnim())
				{
					if (current.EsRecostadaAnim())
					{
						previus.Add(FemaleAnimatedRecostarseIDs.None);
					}
					switch (current)
					{
					case FemaleAnimatedPoseIDs.sentarse:
					case FemaleAnimatedPoseIDs.sentarseEnCamilla:
						break;
					case FemaleAnimatedPoseIDs.acostarseEnCamilla:
						previus.Add(FemaleAnimatedRecostarseIDs.sentarseEnCamilla);
						break;
					case FemaleAnimatedPoseIDs.acostarseBocaAbajoEnCamilla:
						previus.Add(FemaleAnimatedRecostarseIDs.acostarseEnCamilla);
						break;
					case FemaleAnimatedPoseIDs.doggyEnCamilla:
						previus.Add(FemaleAnimatedRecostarseIDs.acostarseBocaAbajoEnCamilla);
						break;
					default:
						throw new ArgumentOutOfRangeException(current.ToString());
					}
				}
			}
			finally
			{
				this.getPreviusPostValidator?.Invoke(current, ref previus);
			}
		}
	}
}
