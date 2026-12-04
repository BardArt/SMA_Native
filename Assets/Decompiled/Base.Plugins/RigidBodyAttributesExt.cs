using TValleCustomClases;
using UnityEngine;

public static class RigidBodyAttributesExt
{
	public static float GetDensity(this Rigidbody rb, RigidbodyMaterial madeOf)
	{
		return (float)madeOf / 1000f;
	}

	public static float GetVolumen(this Bounds bounds)
	{
		Vector3 size = bounds.size;
		return size.x * size.y * size.z * 1000000f;
	}

	public static void UpdateMass(this Rigidbody rb, Bounds LocalBounds, RigidbodyMaterial madeOf)
	{
		float volumen = LocalBounds.GetVolumen();
		float mass = rb.GetDensity(madeOf) * volumen / 1000f;
		rb.mass = mass;
	}

	public static void SetMediumSleepThreshold(this Rigidbody rb)
	{
		rb.sleepThreshold = 0.01f;
	}

	public static void SetFastSleepThreshold(this Rigidbody rb)
	{
		rb.sleepThreshold = 0.3333f;
	}

	public static void SetVeryFastSleepThreshold(this Rigidbody rb)
	{
		rb.sleepThreshold = 1f;
	}

	public static void ResetSleepThreshold(this Rigidbody rb)
	{
		rb.sleepThreshold = Physics.sleepThreshold;
	}
}
