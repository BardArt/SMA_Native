using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	public class EmisionIntensidadModificable : CustomMonobehaviour
	{
		[Serializable]
		public class Data
		{
			public Material material;

			public float defaultEmision;
		}

		public float modificador = 1f;

		[SerializeField]
		private ModificableDeFloat m_modificable = new ModificableDeFloat(1f);

		private CoroutineCapsule m_corutine;

		[SerializeField]
		private List<Data> m_targets = new List<Data>();

		private int m_emosionKey;

		public ModificableDeFloat modificable => m_modificable;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_corutine = new CoroutineCapsule(LuzIntensidadRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
			m_emosionKey = Shader.PropertyToID("_EmissiveIntensity");
		}

		public void AddTarget(Renderer renderer, int index)
		{
			Data data = new Data();
			Material[] sharedMaterials = renderer.sharedMaterials;
			data.material = UnityEngine.Object.Instantiate(sharedMaterials[index]);
			sharedMaterials[index] = data.material;
			renderer.sharedMaterials = sharedMaterials;
			data.defaultEmision = data.material.GetFloat(m_emosionKey);
			m_targets.Add(data);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			foreach (Data target in m_targets)
			{
				UnityEngine.Object.Destroy(target.material);
			}
		}

		private IEnumerator LuzIntensidadRutine()
		{
			WaitForSeconds w = new WaitForSeconds(1f.Random(0.1f));
			while (true)
			{
				float num = m_modificable.ModificarValor(modificador);
				for (int i = 0; i < m_targets.Count; i++)
				{
					Data data = m_targets[i];
					data.material.SetFloat(m_emosionKey, data.defaultEmision * num);
					UpdateEmissiveColorFromIntensityAndEmissiveColorLDR(data.material);
				}
				yield return w;
			}
		}

		public static void UpdateEmissiveColorFromIntensityAndEmissiveColorLDR(Material material)
		{
			if (material.HasProperty("_EmissiveColorLDR") && material.HasProperty("_EmissiveIntensity") && material.HasProperty("_EmissiveColor"))
			{
				Color color = material.GetColor("_EmissiveColorLDR");
				Color color2 = new Color(Mathf.GammaToLinearSpace(color.r), Mathf.GammaToLinearSpace(color.g), Mathf.GammaToLinearSpace(color.b));
				material.SetColor("_EmissiveColor", color2 * material.GetFloat("_EmissiveIntensity"));
			}
		}
	}
}
