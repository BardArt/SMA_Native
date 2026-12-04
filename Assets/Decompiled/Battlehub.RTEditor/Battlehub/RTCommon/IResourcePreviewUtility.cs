using System;
using UnityEngine;

namespace Battlehub.RTCommon
{
	public interface IResourcePreviewUtility
	{
		Camera Camera { get; }

		bool CanCreatePreview(UnityEngine.Object obj);

		byte[] CreatePreviewData(UnityEngine.Object obj);

		Texture2D CreatePreview(UnityEngine.Object obj);

		Texture2D CreatePreview(GameObject obj);

		[Obsolete("Use CreatePreivew(GameObject) instead")]
		Texture2D TakeSnapshot(GameObject go);
	}
}
