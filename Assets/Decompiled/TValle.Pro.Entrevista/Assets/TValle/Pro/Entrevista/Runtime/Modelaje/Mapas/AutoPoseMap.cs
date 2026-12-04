using System.Collections.Generic;
using Assets.CustomPoses;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets.TValle.Pro.Entrevista.Runtime.Modelaje.Mapas
{
	public class AutoPoseMap : ScriptableObject, CustomPoseTransformData.ISignaturedPoseHolder
	{
		public AssetReference portrait;

		public List<ParteDelCuerpoHumano> expone = new List<ParteDelCuerpoHumano>();

		public CustomPoseTransformData.PoseSignature signature;

		[HideInInspector]
		public string data;

		CustomPoseTransformData.PoseSignature CustomPoseTransformData.ISignaturedPoseHolder.signature => signature;
	}
}
