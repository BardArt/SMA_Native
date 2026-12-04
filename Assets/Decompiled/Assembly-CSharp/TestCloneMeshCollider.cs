using System.Diagnostics;
using UnityEngine;

public class TestCloneMeshCollider : MonoBehaviour
{
	public MeshCollider source;

	public MeshCollider target;

	public double duration;

	private Stopwatch stopwatch = new Stopwatch();

	private void Start()
	{
	}

	private void Update()
	{
		if (!(source == null) && !(target == null))
		{
			stopwatch.Start();
			target.sharedMesh = source.sharedMesh;
			stopwatch.Stop();
			duration = stopwatch.Elapsed.TotalMilliseconds;
			stopwatch.Reset();
		}
	}
}
