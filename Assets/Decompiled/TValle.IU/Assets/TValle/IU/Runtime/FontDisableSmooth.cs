using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime
{
	[RequireComponent(typeof(Text))]
	public class FontDisableSmooth : MonoBehaviour
	{
		private Text m_test;

		private void Start()
		{
			GetComponent<Text>().font.material.mainTexture.filterMode = FilterMode.Point;
		}
	}
}
