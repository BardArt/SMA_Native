using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/die_on_take_damage.html")]
	[AddComponentMenu("Dialogue System/Actor/Die On TakeDamage")]
	public class DieOnTakeDamage : MonoBehaviour
	{
		public GameObject deadPrefab;

		private void TakeDamage(float damage)
		{
			if (deadPrefab != null)
			{
				GameObject gameObject = Object.Instantiate(deadPrefab, base.transform.position, base.transform.rotation);
				if (gameObject != null)
				{
					gameObject.transform.parent = base.transform.parent;
				}
			}
			Object.Destroy(base.gameObject);
		}

		private void Damage(float damage)
		{
			TakeDamage(damage);
		}
	}
}
