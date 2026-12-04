using System;
using UnityEngine;

namespace Assets.Base.BeachGirl.Mapas.Materiales.Runtime
{
	[Serializable]
	[Obsolete("Usar MaterialFieldsDeLayer")]
	public class MaterialFieldsIDs : MaterialFields<int>
	{
		public void Load(MaterialFields<string> names)
		{
			mainTexture = Shader.PropertyToID(names.mainTexture);
			mainTextureColor = Shader.PropertyToID(names.mainTextureColor);
			mainNormalTexture = Shader.PropertyToID(names.mainNormalTexture);
			mainNormalFuerza = Shader.PropertyToID(names.mainNormalFuerza);
			mainOclusionTexture = Shader.PropertyToID(names.mainOclusionTexture);
			mainOclusionFuerza = Shader.PropertyToID(names.mainOclusionFuerza);
			secondTexture = Shader.PropertyToID(names.secondTexture);
			secondTextureColor = Shader.PropertyToID(names.secondTextureColor);
			smoothMax = Shader.PropertyToID(names.smoothMax);
			secondaryNormalFuerza = Shader.PropertyToID(names.secondaryNormalFuerza);
			smoothParticleSize = Shader.PropertyToID(names.smoothParticleSize);
			smoothParticleColor = Shader.PropertyToID(names.smoothParticleColor);
			smoothParticleDensity = Shader.PropertyToID(names.smoothParticleDensity);
			secondaryBrilloLerp = Shader.PropertyToID(names.secondaryBrilloLerp);
		}
	}
}
