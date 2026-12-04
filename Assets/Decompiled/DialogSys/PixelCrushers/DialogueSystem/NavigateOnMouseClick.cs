using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/navigate_on_mouse_click.html")]
	[AddComponentMenu("Dialogue System/Actor/Player/Navigate On Mouse Click")]
	[RequireComponent(typeof(NavMeshAgent))]
	public class NavigateOnMouseClick : MonoBehaviour
	{
		public enum MouseButtonType
		{
			Left,
			Right,
			Middle
		}

		public AnimationClip idle;

		public AnimationClip run;

		public float stoppingDistance = 0.5f;

		public MouseButtonType mouseButton;

		public bool ignoreClicksOnUI = true;

		private Transform myTransform;

		private NavMeshAgent navMeshAgent;

		private Animation anim;

		private void Awake()
		{
			myTransform = base.transform;
			anim = GetComponent<Animation>();
			navMeshAgent = GetComponent<NavMeshAgent>();
			if (navMeshAgent == null)
			{
				Debug.LogWarning(string.Format("{0}: No NavMeshAgent found on {1}. Disabling {2}.", "Dialogue System", base.name, GetType().Name));
				base.enabled = false;
			}
		}

		private void Update()
		{
			if (navMeshAgent.remainingDistance < stoppingDistance)
			{
				if (idle != null && anim != null)
				{
					anim.CrossFade(idle.name);
				}
			}
			else if (run != null && anim != null)
			{
				anim.CrossFade(run.name);
			}
			if (ignoreClicksOnUI && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
			{
				return;
			}
			if (Input.GetMouseButtonDown((int)mouseButton) && GUIUtility.hotControl == 0)
			{
				Plane plane = new Plane(Vector3.up, myTransform.position);
				Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
				float enter = 0f;
				if (plane.Raycast(ray, out enter))
				{
					navMeshAgent.SetDestination(ray.GetPoint(enter));
				}
			}
			else if (Input.GetMouseButton((int)mouseButton) && GUIUtility.hotControl == 0)
			{
				Plane plane2 = new Plane(Vector3.up, myTransform.position);
				Ray ray2 = Camera.main.ScreenPointToRay(Input.mousePosition);
				float enter2 = 0f;
				if (plane2.Raycast(ray2, out enter2))
				{
					navMeshAgent.SetDestination(ray2.GetPoint(enter2));
				}
			}
		}
	}
}
