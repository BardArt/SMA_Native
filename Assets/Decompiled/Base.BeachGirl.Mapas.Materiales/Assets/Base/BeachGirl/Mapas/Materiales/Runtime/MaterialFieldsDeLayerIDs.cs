using System;
using UnityEngine;

namespace Assets.Base.BeachGirl.Mapas.Materiales.Runtime
{
	[Serializable]
	public class MaterialFieldsDeLayerIDs : MaterialFieldsDeLayer<int>
	{
		public void Load(MaterialFieldsDeLayer<string> names)
		{
			texture = Shader.PropertyToID(names.texture);
			textureColor = Shader.PropertyToID(names.textureColor);
			textureColorUnlit = Shader.PropertyToID(names.textureColorUnlit);
			normalTexture = Shader.PropertyToID(names.normalTexture);
			normalFuerza = Shader.PropertyToID(names.normalFuerza);
			maskMapTexture = Shader.PropertyToID(names.maskMapTexture);
			speccTexture = Shader.PropertyToID(names.speccTexture);
			oclusionMin = Shader.PropertyToID(names.oclusionMin);
			oclusionMax = Shader.PropertyToID(names.oclusionMax);
			smooth = Shader.PropertyToID(names.smooth);
			smoothMin = Shader.PropertyToID(names.smoothMin);
			smoothMax = Shader.PropertyToID(names.smoothMax);
			secondaryNormalFuerza = Shader.PropertyToID(names.secondaryNormalFuerza);
			secondarySmoothFuerza = Shader.PropertyToID(names.secondarySmoothFuerza);
			detailTexture = Shader.PropertyToID(names.detailTexture);
			if (texture == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : texture -> " + names.texture);
			}
			if (textureColor == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : textureColor -> " + names.textureColor);
			}
			if (normalTexture == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : normalTexture -> " + names.normalTexture);
			}
			if (normalFuerza == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : normalFuerza -> " + names.normalFuerza);
			}
			if (maskMapTexture == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : maskMapTexture -> " + names.maskMapTexture);
			}
			if (speccTexture == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : speccTexture -> " + names.speccTexture);
			}
			if (oclusionMin == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : oclusionMin -> " + names.oclusionMin);
			}
			if (oclusionMax == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : oclusionMax -> " + names.oclusionMax);
			}
			if (smoothMin == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : smoothMin -> " + names.smoothMin);
			}
			if (smoothMax == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : smoothMax -> " + names.smoothMax);
			}
			if (secondaryNormalFuerza == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : secondaryNormalFuerza -> " + names.secondaryNormalFuerza);
			}
			if (secondarySmoothFuerza == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : secondarySmoothFuerza -> " + names.secondarySmoothFuerza);
			}
			if (detailTexture == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : detailTexture -> " + names.detailTexture);
			}
		}
	}
}
