using UnityEngine;

namespace Assets.NewFeatures.StaticMorphBake
{
	public sealed class StaticMorphBakeOwner : MonoBehaviour
	{
		public SkinnedMeshRenderer rendererRef;

		public Mesh sourceMesh;

		public Mesh bakedClone;

		public StaticMorphMeshRole role;

		public int[] bakedIndices;

		public float[] bakedWeights;

		public int foldedActiveCount;

		public int totalStaticSlots;

		public long clonedBytes;

		public bool active;

		public void Restore(bool destroyClone = true)
		{
			if (bakedClone != null)
			{
				StaticMorphBaker.UnregisterClone(bakedClone);
			}
			if (active && rendererRef != null && sourceMesh != null && rendererRef.sharedMesh == bakedClone)
			{
				int count = sourceMesh.blendShapeCount;
				float[] weights = new float[count];
				for (int i = 0; i < count; i++)
				{
					weights[i] = rendererRef.GetBlendShapeWeight(i);
				}
				Bounds savedBounds = rendererRef.localBounds;
				rendererRef.sharedMesh = sourceMesh;
				for (int i = 0; i < count; i++)
				{
					rendererRef.SetBlendShapeWeight(i, weights[i]);
				}
				rendererRef.localBounds = savedBounds;
			}
			active = false;
			if (destroyClone && bakedClone != null)
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(bakedClone);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(bakedClone);
				}
			}
			bakedClone = null;
			foldedActiveCount = 0;
			clonedBytes = 0L;
		}

		private void OnDestroy()
		{
			if (bakedClone != null)
			{
				StaticMorphBaker.UnregisterClone(bakedClone);
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(bakedClone);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(bakedClone);
				}
				bakedClone = null;
			}
			active = false;
		}
	}
}
