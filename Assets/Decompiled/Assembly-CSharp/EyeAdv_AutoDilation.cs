using UnityEngine;

public class EyeAdv_AutoDilation : MonoBehaviour
{
	public bool enableAutoDilation = true;

	public Transform sceneLightObject;

	public float lightSensitivity = 1f;

	public float dilationSpeed = 0.1f;

	public float maxDilation = 1f;

	private Light sceneLight;

	private float lightIntensity;

	private float lightAngle;

	private float dilateTime;

	private float pupilDilation = 0.5f;

	private float currTargetDilation = -1f;

	private float targetDilation;

	private float currLightSensitivity = -1f;

	private Renderer eyeRenderer;

	private void Start()
	{
		eyeRenderer = base.gameObject.GetComponent<Renderer>();
		if (sceneLightObject != null)
		{
			sceneLight = sceneLightObject.GetComponent<Light>();
		}
	}

	private void LateUpdate()
	{
		if (!(sceneLight != null))
		{
			return;
		}
		lightIntensity = sceneLight.intensity;
		if (enableAutoDilation)
		{
			if (currTargetDilation != targetDilation || currLightSensitivity != lightSensitivity)
			{
				dilateTime = 0f;
				currTargetDilation = targetDilation;
				currLightSensitivity = lightSensitivity;
			}
			lightAngle = Vector3.Angle(sceneLightObject.transform.forward, base.transform.forward) / 180f;
			targetDilation = Mathf.Lerp(1f, 0f, lightAngle * lightIntensity * lightSensitivity);
			dilateTime += Time.deltaTime * dilationSpeed;
			pupilDilation = Mathf.Clamp(pupilDilation, 0f, maxDilation);
			pupilDilation = Mathf.Lerp(pupilDilation, targetDilation, dilateTime);
			eyeRenderer.sharedMaterial.SetFloat("_pupilSize", pupilDilation);
		}
	}
}
