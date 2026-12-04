using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/simple_controller.html")]
	[AddComponentMenu("Dialogue System/Actor/Player/Simple Controller")]
	[RequireComponent(typeof(CharacterController))]
	public class SimpleController : MonoBehaviour
	{
		public AnimationClip idle;

		public AnimationClip runForward;

		public AnimationClip runBack;

		public AnimationClip aim;

		public AnimationClip fire;

		public Transform upperBodyMixingTransform;

		public float runSpeed = 5f;

		public float mouseSensitivityX = 15f;

		public float mouseSensitivityY = 10f;

		public float mouseMinimumY = -60f;

		public float mouseMaximumY = 60f;

		public LayerMask fireLayerMask = 1;

		public AudioClip fireSound;

		public float weaponDamage = 100f;

		private CharacterController controller;

		private SmoothCameraWithBumper smoothCamera;

		private AudioSource audioSource;

		private Animation anim;

		private float centralSpeed;

		private float centralVelocity;

		private float lateralSpeed;

		private float lateralVelocity;

		private float cameraRotationY;

		private Quaternion originalCameraRotation;

		private bool firing;

		private bool fired;

		private float endFiringTime;

		private void Awake()
		{
			controller = GetComponent<CharacterController>();
			smoothCamera = GetComponentInChildren<SmoothCameraWithBumper>();
			audioSource = GetComponentInChildren<AudioSource>();
			anim = GetComponent<Animation>();
		}

		private void Start()
		{
			originalCameraRotation = Camera.main.transform.localRotation;
			anim.AddClip((aim != null) ? aim : idle, "aim");
			anim["aim"].layer = 1;
			anim["aim"].AddMixingTransform(upperBodyMixingTransform);
			anim[fire.name].layer = 1;
			anim[fire.name].AddMixingTransform(upperBodyMixingTransform);
		}

		private void Update()
		{
			if (Time.timeScale <= 0f)
			{
				return;
			}
			base.transform.Rotate(0f, Input.GetAxis("Mouse X") * mouseSensitivityX, 0f);
			cameraRotationY += Input.GetAxis("Mouse Y") * mouseSensitivityY;
			cameraRotationY = ClampAngle(cameraRotationY, mouseMinimumY, mouseMaximumY);
			Quaternion quaternion = Quaternion.AngleAxis(cameraRotationY, -Vector3.right);
			if (smoothCamera != null)
			{
				smoothCamera.adjustQuaternion = quaternion;
			}
			else
			{
				Camera.main.transform.localRotation = originalCameraRotation * quaternion;
			}
			if (fire != null && Input.GetButtonDown("Fire1") && !firing)
			{
				anim.CrossFade(fire.name);
				firing = true;
				fired = false;
				endFiringTime = Time.time + fire.length - 0.3f;
			}
			if (firing && Time.time > endFiringTime)
			{
				anim.CrossFade("aim");
				firing = false;
				if (!fired)
				{
					OnFired();
				}
			}
			float axis = Input.GetAxis("Vertical");
			float axis2 = Input.GetAxis("Horizontal");
			centralSpeed = Mathf.SmoothDamp(centralSpeed, axis, ref centralVelocity, 0.3f);
			lateralSpeed = Mathf.SmoothDamp(lateralSpeed, axis2, ref lateralVelocity, 0.3f);
			if (Mathf.Abs(axis) > 0.1f || Mathf.Abs(axis2) > 0.1f)
			{
				if (axis >= 0f)
				{
					anim[runForward.name].speed = 1f;
					anim.CrossFade(runForward.name);
				}
				else if (axis < -0.1f)
				{
					if (runBack != null)
					{
						anim.CrossFade(runBack.name);
					}
					else
					{
						anim[runForward.name].speed = -1f;
						anim.CrossFade(runForward.name);
					}
				}
			}
			else
			{
				anim.CrossFade(idle.name);
			}
			controller.Move(base.transform.rotation * (Vector3.forward * centralSpeed * runSpeed * Time.deltaTime + Vector3.right * lateralSpeed * runSpeed * Time.deltaTime) + Vector3.down * 20f * Time.deltaTime);
		}

		private void OnConversationStart()
		{
			anim.CrossFade(idle.name);
			centralSpeed = 0f;
			centralVelocity = 0f;
			lateralSpeed = 0f;
			lateralVelocity = 0f;
			firing = false;
		}

		private void OnFired()
		{
			fired = true;
			if (fireSound != null && audioSource != null)
			{
				audioSource.PlayOneShot(fireSound);
			}
			if (Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2)), out var hitInfo, float.PositiveInfinity, fireLayerMask))
			{
				hitInfo.collider.gameObject.BroadcastMessage("TakeDamage", weaponDamage, SendMessageOptions.DontRequireReceiver);
			}
		}

		public static float ClampAngle(float angle, float min, float max)
		{
			if (angle < -360f)
			{
				angle += 360f;
			}
			if (angle > 360f)
			{
				angle -= 360f;
			}
			return Mathf.Clamp(angle, min, max);
		}
	}
}
