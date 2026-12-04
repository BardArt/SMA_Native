using System;
using System.Collections.Generic;
using Assets.Base.Behaviours.Runtime.Anims;
using Assets.Base.Controllers.Runtime;
using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.StandardizedPatient
{
	public class CamillaGineRecostable : SillaGenerica, IRecostableConFemaleAnimPose, IRecostable
	{
		[Header("Gine")]
		public float alturaOffset;

		public override bool usaDinamicOffset => true;

		public override Vector3 dinamicOffset => new Vector3(0f, alturaOffset, 0f);

		public event IRecostableConFemaleAnimPose.ValidadorHandler getNextPostValidator;

		public event IRecostableConFemaleAnimPose.ValidadorHandler getPreviusPostValidator;

		public void GetNext(FemaleAnimatedPoseIDs current, ref List<FemaleAnimatedRecostarseIDs> next)
		{
			try
			{
				if (!current.EsRecostadaGineAnim())
				{
					next.Add(FemaleAnimatedRecostarseIDs.sentarse);
					return;
				}
				switch (current)
				{
				case FemaleAnimatedPoseIDs.sentarse:
					next.Add(FemaleAnimatedRecostarseIDs.acostarseEnGine);
					break;
				case FemaleAnimatedPoseIDs.acostarseEnGine:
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
				if (current.EsRecostadaGineAnim())
				{
					if (current.EsRecostadaGineAnim())
					{
						previus.Add(FemaleAnimatedRecostarseIDs.None);
					}
					switch (current)
					{
					case FemaleAnimatedPoseIDs.sentarse:
						break;
					case FemaleAnimatedPoseIDs.acostarseEnGine:
						previus.Add(FemaleAnimatedRecostarseIDs.sentarse);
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
