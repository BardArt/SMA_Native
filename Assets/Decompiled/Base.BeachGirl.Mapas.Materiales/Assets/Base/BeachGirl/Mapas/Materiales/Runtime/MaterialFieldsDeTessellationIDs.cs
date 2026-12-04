using System;
using UnityEngine;

namespace Assets.Base.BeachGirl.Mapas.Materiales.Runtime
{
	[Serializable]
	public class MaterialFieldsDeTessellationIDs : MaterialFieldsDeTessellation<int>
	{
		public void Load(MaterialFieldsDeTessellation<string> names)
		{
			amount = Shader.PropertyToID(names.amount);
			smoothness = Shader.PropertyToID(names.smoothness);
			startFadeDistance = Shader.PropertyToID(names.startFadeDistance);
			endFadeDistance = Shader.PropertyToID(names.endFadeDistance);
			if (amount == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : amount -> " + names.amount);
			}
			if (smoothness == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : smoothness -> " + names.smoothness);
			}
			if (startFadeDistance == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : startFadeDistance -> " + names.startFadeDistance);
			}
			if (endFadeDistance == 0)
			{
				Debug.LogWarning("No se pudo convertir PropertyToID : endFadeDistance -> " + names.endFadeDistance);
			}
		}
	}
}
