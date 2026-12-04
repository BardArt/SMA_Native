using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[AddComponentMenu("Dialogue System/Save System/Persistent Active Data")]
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/persistent_active_data.html")]
	public class PersistentActiveData : MonoBehaviour
	{
		[Tooltip("The GameObject to set active or inactive based on the Condition below.")]
		public GameObject target;

		[Tooltip("If true, Target is activated; otherwise deactivated.")]
		public Condition condition;

		[Tooltip("When script starts, check condition & set target GameObject active/inactive.")]
		public bool checkOnStart;

		protected virtual void Start()
		{
			if (checkOnStart)
			{
				Check();
			}
		}

		protected virtual void OnEnable()
		{
			PersistentDataManager.RegisterPersistentData(base.gameObject);
		}

		protected virtual void OnDisable()
		{
			PersistentDataManager.UnregisterPersistentData(base.gameObject);
		}

		public void OnApplyPersistentData()
		{
			Check();
		}

		public virtual void Check()
		{
			if (base.enabled)
			{
				target.SetActive(condition.IsTrue(null));
			}
		}
	}
}
