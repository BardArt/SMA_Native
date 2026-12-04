using System.Collections.Generic;
using UnityEngine;

namespace com.ootii.Graphics.UI
{
	public interface IReticle
	{
		bool IsVisible { get; set; }

		Vector2 Size { get; set; }

		float FillPercent { get; set; }

		Texture2D BGTexture { get; set; }

		Texture2D FillTexture { get; set; }

		Transform RaycastRoot { get; set; }

		int RaycastAll(out RaycastHit[] rHitInfos, float rMinDistance, float rMaxDistance, float rRadius, int rLayerMask = -1, Transform rIgnore = null, List<Transform> rIgnoreList = null);
	}
}
