using System;
using System.Collections.Generic;
using UnityEngine;
using com.ootii.Geometry;

namespace com.ootii.Actors.LifeCores
{
	public class ParticleCore : MonoBehaviour, ILifeCore
	{
		public const float EPSILON = 0.001f;

		private static string[] MATERIAL_COLORS = new string[8] { "_Color", "_MainColor", "_TintColor", "_EmissionColor", "_BorderColor", "_ReflectColor", "_RimColor", "_CoreColor" };

		protected GameObject mPrefab;

		[NonSerialized]
		public Transform _Transform;

		public float _MaxAge = 1f;

		protected float mAge;

		public GameObject _LifeRoot;

		public bool _SkimSurface;

		public float _SkimSurfaceDistance = 0.05f;

		public int _SkimSurfaceLayers = -1;

		public Transform _Attractor;

		public Vector3 _AttractorOffset = Vector3.zero;

		public float _AudioFadeInSpeed;

		public float _AudioFadeOutSpeed = 1f;

		public float _LightFadeInSpeed;

		public float _LightFadeOutSpeed = 1f;

		public float _ProjectorFadeInSpeed;

		public float _ProjectorFadeOutSpeed = 1f;

		[NonSerialized]
		public LifeCoreDelegate OnReleasedEvent;

		protected GameObject mLifeInstance;

		protected ParticleSystem[] mParticleSystems;

		protected List<ParticleSystem.Particle[]> mLifeParticlesArray;

		protected Projector[] mProjectors;

		protected Dictionary<Projector, float> mProjectorAlpha;

		protected bool mIsShuttingDown;

		public GameObject Prefab
		{
			get
			{
				return mPrefab;
			}
			set
			{
				mPrefab = value;
			}
		}

		public Transform Transform
		{
			get
			{
				return _Transform;
			}
			set
			{
				_Transform = value;
			}
		}

		public virtual float MaxAge
		{
			get
			{
				return _MaxAge;
			}
			set
			{
				_MaxAge = value;
			}
		}

		public virtual float Age
		{
			get
			{
				return mAge;
			}
			set
			{
				mAge = value;
			}
		}

		public GameObject LifeRoot
		{
			get
			{
				return _LifeRoot;
			}
			set
			{
				_LifeRoot = value;
			}
		}

		public bool SkimSurface
		{
			get
			{
				return _SkimSurface;
			}
			set
			{
				_SkimSurface = value;
				if (_SkimSurface && mParticleSystems != null && mParticleSystems.Length != 0 && mLifeParticlesArray == null)
				{
					mLifeParticlesArray = new List<ParticleSystem.Particle[]>();
					for (int i = 0; i < mParticleSystems.Length; i++)
					{
						mLifeParticlesArray.Add(new ParticleSystem.Particle[mParticleSystems[i].main.maxParticles]);
					}
				}
			}
		}

		public float SkimSurfaceDistance
		{
			get
			{
				return _SkimSurfaceDistance;
			}
			set
			{
				_SkimSurfaceDistance = value;
			}
		}

		public int SkimSurfaceLayers
		{
			get
			{
				return _SkimSurfaceLayers;
			}
			set
			{
				_SkimSurfaceLayers = value;
			}
		}

		public Transform Attractor
		{
			get
			{
				return _Attractor;
			}
			set
			{
				_Attractor = value;
				if (_Attractor != null && mParticleSystems != null && mParticleSystems.Length != 0 && mLifeParticlesArray == null)
				{
					mLifeParticlesArray = new List<ParticleSystem.Particle[]>();
					for (int i = 0; i < mParticleSystems.Length; i++)
					{
						mLifeParticlesArray.Add(new ParticleSystem.Particle[mParticleSystems[i].main.maxParticles]);
					}
				}
			}
		}

		public Vector3 AttractorOffset
		{
			get
			{
				return _AttractorOffset;
			}
			set
			{
				_AttractorOffset = value;
			}
		}

		public float AudioFadeInSpeed
		{
			get
			{
				return _AudioFadeInSpeed;
			}
			set
			{
				_AudioFadeInSpeed = value;
			}
		}

		public float AudioFadeOutSpeed
		{
			get
			{
				return _AudioFadeOutSpeed;
			}
			set
			{
				_AudioFadeOutSpeed = value;
			}
		}

		public float LightFadeInSpeed
		{
			get
			{
				return _LightFadeInSpeed;
			}
			set
			{
				_LightFadeInSpeed = value;
			}
		}

		public float LightFadeOutSpeed
		{
			get
			{
				return _LightFadeOutSpeed;
			}
			set
			{
				_LightFadeOutSpeed = value;
			}
		}

		public float ProjectorFadeInSpeed
		{
			get
			{
				return _ProjectorFadeInSpeed;
			}
			set
			{
				_ProjectorFadeInSpeed = value;
			}
		}

		public float ProjectorFadeOutSpeed
		{
			get
			{
				return _ProjectorFadeOutSpeed;
			}
			set
			{
				_ProjectorFadeOutSpeed = value;
			}
		}

		public GameObject LifeInstance => mLifeInstance;

		public virtual void Awake()
		{
			_Transform = base.gameObject.transform;
		}

		public virtual void Play()
		{
			mAge = 0f;
			mIsShuttingDown = false;
			if (_LifeRoot != null)
			{
				Vector3 localScale = _LifeRoot.transform.localScale;
				Quaternion rotation = _LifeRoot.transform.rotation;
				Vector3 position = _LifeRoot.transform.position;
				mLifeInstance = UnityEngine.Object.Instantiate(_LifeRoot);
				mLifeInstance.transform.parent = _Transform;
				mLifeInstance.transform.localScale = localScale;
				mLifeInstance.transform.localRotation = rotation;
				mLifeInstance.transform.localPosition = position;
				if (mLifeInstance != null)
				{
					mParticleSystems = mLifeInstance.GetComponentsInChildren<ParticleSystem>();
					mProjectors = mLifeInstance.GetComponentsInChildren<Projector>();
					if (mProjectors != null && _ProjectorFadeInSpeed > 0f)
					{
						if (mProjectorAlpha == null)
						{
							mProjectorAlpha = new Dictionary<Projector, float>();
						}
						mProjectorAlpha.Clear();
						for (int i = 0; i < mProjectors.Length; i++)
						{
							Material material = mProjectors[i].material;
							if (!material.name.EndsWith("(Clone)"))
							{
								material = new Material(material)
								{
									name = material.name + " (Clone)"
								};
								mProjectors[i].material = material;
							}
							for (int j = 0; j < MATERIAL_COLORS.Length; j++)
							{
								if (material.HasProperty(MATERIAL_COLORS[j]))
								{
									Color color = material.GetColor(MATERIAL_COLORS[j]);
									mProjectorAlpha.Add(mProjectors[i], color.a);
									color.a = 0f;
									material.SetColor(MATERIAL_COLORS[j], color);
									break;
								}
							}
						}
					}
				}
				if ((_Attractor != null || _SkimSurface) && mParticleSystems != null && mParticleSystems.Length != 0)
				{
					mLifeParticlesArray = new List<ParticleSystem.Particle[]>();
					for (int k = 0; k < mParticleSystems.Length; k++)
					{
						mLifeParticlesArray.Add(new ParticleSystem.Particle[mParticleSystems[k].main.maxParticles]);
					}
				}
				StartEffects(mLifeInstance);
			}
			if (_Attractor != null)
			{
				Vector3 position2 = _Transform.position;
				Vector3 normalized = (_Attractor.position + _Attractor.rotation * _AttractorOffset - position2).normalized;
				_Transform.rotation = Quaternion.LookRotation(normalized, Vector3.up);
			}
			if (mParticleSystems == null)
			{
				return;
			}
			for (int l = 0; l < mParticleSystems.Length; l++)
			{
				if (_Attractor != null && mLifeParticlesArray != null)
				{
					int particles = mParticleSystems[l].GetParticles(mLifeParticlesArray[l]);
					if (particles > 0 && mLifeParticlesArray != null)
					{
						for (int m = 0; m < particles; m++)
						{
							mLifeParticlesArray[l][m].position = Vector3.zero;
							mLifeParticlesArray[l][m].velocity = Vector3.zero;
						}
						mParticleSystems[l].SetParticles(mLifeParticlesArray[l], particles);
					}
				}
				mParticleSystems[l].Play(withChildren: true);
			}
		}

		public virtual void Stop(bool rHardStop = false)
		{
			if (!mIsShuttingDown)
			{
				mIsShuttingDown = true;
				StopEffects(mLifeInstance);
			}
		}

		public virtual void Update()
		{
			mAge += Time.deltaTime;
			if (!mIsShuttingDown && _MaxAge > 0f && mAge >= _MaxAge)
			{
				Stop();
			}
			bool flag = UpdateEffects(mLifeInstance, mIsShuttingDown);
			if (mIsShuttingDown && !flag)
			{
				flag = UpdateEffects(mLifeInstance, mIsShuttingDown);
				Release();
			}
		}

		public virtual void LateUpdate()
		{
			UpdateLifeParticles();
		}

		protected void StartEffects(GameObject rInstance)
		{
			if (rInstance == null)
			{
				return;
			}
			if (mParticleSystems != null)
			{
				for (int i = 0; i < mParticleSystems.Length; i++)
				{
					if (!mParticleSystems[i].IsAlive(withChildren: true))
					{
						mParticleSystems[i].Play(withChildren: true);
					}
				}
			}
			AudioSource[] componentsInChildren = rInstance.GetComponentsInChildren<AudioSource>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				if (!componentsInChildren[j].isPlaying && AudioFadeInSpeed <= 0f)
				{
					componentsInChildren[j].Play();
				}
			}
			Light[] componentsInChildren2 = rInstance.GetComponentsInChildren<Light>();
			for (int k = 0; k < componentsInChildren2.Length; k++)
			{
				if (componentsInChildren2[k].intensity == 0f && LightFadeInSpeed <= 0f)
				{
					componentsInChildren2[k].intensity = 1f;
				}
			}
			if (mProjectors == null)
			{
				return;
			}
			for (int l = 0; l < mProjectors.Length; l++)
			{
				Material material = mProjectors[l].material;
				for (int m = 0; m < MATERIAL_COLORS.Length; m++)
				{
					if (material.HasProperty(MATERIAL_COLORS[m]))
					{
						Color color = material.GetColor(MATERIAL_COLORS[m]);
						if (color.a == 0f && ProjectorFadeInSpeed <= 0f)
						{
							color.a = 1f;
							mProjectors[l].material.SetColor(MATERIAL_COLORS[m], color);
						}
					}
				}
			}
		}

		protected void StopEffects(GameObject rInstance)
		{
			if (rInstance == null)
			{
				return;
			}
			if (mParticleSystems != null)
			{
				for (int i = 0; i < mParticleSystems.Length; i++)
				{
					if (mParticleSystems[i].IsAlive(withChildren: true))
					{
						mParticleSystems[i].Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
					}
				}
			}
			AudioSource[] componentsInChildren = rInstance.GetComponentsInChildren<AudioSource>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				if (componentsInChildren[j].isPlaying && AudioFadeOutSpeed <= 0f)
				{
					componentsInChildren[j].Stop();
				}
			}
			Light[] componentsInChildren2 = rInstance.GetComponentsInChildren<Light>();
			for (int k = 0; k < componentsInChildren2.Length; k++)
			{
				if (componentsInChildren2[k].intensity > 0f && LightFadeOutSpeed <= 0f)
				{
					componentsInChildren2[k].intensity = 0f;
				}
			}
			if (mProjectors == null)
			{
				return;
			}
			for (int l = 0; l < mProjectors.Length; l++)
			{
				Material material = mProjectors[l].material;
				for (int m = 0; m < MATERIAL_COLORS.Length; m++)
				{
					if (material.HasProperty(MATERIAL_COLORS[m]))
					{
						Color color = material.GetColor(MATERIAL_COLORS[m]);
						if (color.a > 0f && ProjectorFadeOutSpeed <= 0f)
						{
							color.a = 0f;
							mProjectors[l].material.SetColor(MATERIAL_COLORS[m], color);
						}
					}
				}
			}
		}

		protected bool UpdateEffects(GameObject rInstance, bool rShutDown)
		{
			if (rInstance == null)
			{
				return false;
			}
			bool result = false;
			if (!rShutDown)
			{
				if (mParticleSystems != null)
				{
					for (int i = 0; i < mParticleSystems.Length; i++)
					{
						if (mParticleSystems[i].IsAlive(withChildren: true))
						{
							result = true;
						}
					}
				}
				if (AudioFadeInSpeed > 0f)
				{
					AudioSource[] componentsInChildren = rInstance.GetComponentsInChildren<AudioSource>();
					for (int j = 0; j < componentsInChildren.Length; j++)
					{
						if (componentsInChildren[j].isPlaying)
						{
							result = true;
							if (componentsInChildren[j].volume < 1f)
							{
								componentsInChildren[j].volume = Mathf.Clamp01(componentsInChildren[j].volume - AudioFadeInSpeed * Time.deltaTime);
							}
						}
					}
				}
				if (LightFadeInSpeed > 0f)
				{
					Light[] componentsInChildren2 = rInstance.GetComponentsInChildren<Light>();
					for (int k = 0; k < componentsInChildren2.Length; k++)
					{
						result = true;
						if (componentsInChildren2[k].intensity < 1f)
						{
							componentsInChildren2[k].intensity = Mathf.Clamp01(componentsInChildren2[k].intensity + LightFadeInSpeed * Time.deltaTime);
						}
					}
				}
				if (mProjectors != null && ProjectorFadeInSpeed > 0f)
				{
					for (int l = 0; l < mProjectors.Length; l++)
					{
						float num = 1f;
						if (mProjectorAlpha.ContainsKey(mProjectors[l]))
						{
							num = mProjectorAlpha[mProjectors[l]];
						}
						Material material = mProjectors[l].material;
						for (int m = 0; m < MATERIAL_COLORS.Length; m++)
						{
							if (material.HasProperty(MATERIAL_COLORS[m]))
							{
								result = true;
								Color color = material.GetColor(MATERIAL_COLORS[m]);
								if (color.a < num)
								{
									color.a = Mathf.Clamp(color.a + ProjectorFadeInSpeed * Time.deltaTime, 0f, num);
									mProjectors[l].material.SetColor(MATERIAL_COLORS[m], color);
								}
							}
						}
					}
				}
			}
			else
			{
				if (mParticleSystems != null)
				{
					for (int n = 0; n < mParticleSystems.Length; n++)
					{
						if (mParticleSystems[n].IsAlive(withChildren: true))
						{
							result = true;
						}
					}
				}
				AudioSource[] componentsInChildren3 = rInstance.GetComponentsInChildren<AudioSource>();
				for (int num2 = 0; num2 < componentsInChildren3.Length; num2++)
				{
					if (componentsInChildren3[num2].isPlaying && componentsInChildren3[num2].volume > 0f)
					{
						if (AudioFadeOutSpeed <= 0f)
						{
							componentsInChildren3[num2].volume = 0f;
						}
						else
						{
							componentsInChildren3[num2].volume = Mathf.Clamp01(componentsInChildren3[num2].volume - AudioFadeOutSpeed * Time.deltaTime);
						}
						if (componentsInChildren3[num2].volume > 0f)
						{
							result = true;
						}
					}
				}
				Light[] componentsInChildren4 = rInstance.GetComponentsInChildren<Light>();
				for (int num3 = 0; num3 < componentsInChildren4.Length; num3++)
				{
					if (componentsInChildren4[num3].intensity > 0f)
					{
						if (LightFadeOutSpeed <= 0f)
						{
							componentsInChildren4[num3].intensity = 0f;
						}
						else
						{
							componentsInChildren4[num3].intensity = Mathf.Clamp01(componentsInChildren4[num3].intensity - LightFadeOutSpeed * Time.deltaTime);
						}
						if (componentsInChildren4[num3].intensity > 0f)
						{
							result = true;
						}
					}
				}
				if (mProjectors != null)
				{
					for (int num4 = 0; num4 < mProjectors.Length; num4++)
					{
						Material material2 = mProjectors[num4].material;
						for (int num5 = 0; num5 < MATERIAL_COLORS.Length; num5++)
						{
							if (!material2.HasProperty(MATERIAL_COLORS[num5]))
							{
								continue;
							}
							Color color2 = material2.GetColor(MATERIAL_COLORS[num5]);
							if (color2.a > 0f)
							{
								if (ProjectorFadeOutSpeed <= 0f)
								{
									color2.a = 0f;
									mProjectors[num4].material.SetColor(MATERIAL_COLORS[num5], color2);
								}
								else
								{
									color2.a = Mathf.Clamp01(color2.a - ProjectorFadeOutSpeed * Time.deltaTime);
									mProjectors[num4].material.SetColor(MATERIAL_COLORS[num5], color2);
								}
								if (color2.a > 0f)
								{
									result = true;
								}
							}
						}
					}
				}
			}
			return result;
		}

		protected virtual void UpdateLifeParticles()
		{
			if (_Attractor != null)
			{
				Vector3 position = _Transform.position;
				Vector3 vector = _Attractor.position + _Attractor.rotation * _AttractorOffset;
				Vector3 normalized = (vector - position).normalized;
				_Transform.rotation = Quaternion.LookRotation(normalized, Vector3.up);
				vector = _Transform.InverseTransformPoint(vector);
				normalized = vector.normalized;
				if (mParticleSystems != null && mParticleSystems.Length != 0)
				{
					for (int i = 0; i < mParticleSystems.Length; i++)
					{
						if (!mParticleSystems[i].IsAlive(withChildren: true) || !(_Attractor != null))
						{
							continue;
						}
						int particles = mParticleSystems[i].GetParticles(mLifeParticlesArray[i]);
						if (particles > 0 && mLifeParticlesArray != null)
						{
							for (int j = 0; j < particles; j++)
							{
								float t = mLifeParticlesArray[i][j].remainingLifetime / mLifeParticlesArray[i][j].startLifetime;
								mLifeParticlesArray[i][j].position = Vector3.Lerp(vector, Vector3.zero, t);
							}
							mParticleSystems[i].SetParticles(mLifeParticlesArray[i], particles);
						}
					}
				}
			}
			if (!_SkimSurface)
			{
				return;
			}
			float maxDistance = 5f;
			Vector3 up = _Transform.up;
			Vector3 direction = -up;
			Vector3 vector2 = up * 1f;
			Vector3 vector3 = up * _SkimSurfaceDistance;
			if (mParticleSystems == null || mParticleSystems.Length == 0)
			{
				return;
			}
			for (int k = 0; k < mParticleSystems.Length; k++)
			{
				if (!mParticleSystems[k].IsAlive(withChildren: true))
				{
					continue;
				}
				bool flag = mParticleSystems[k].main.simulationSpace == ParticleSystemSimulationSpace.Local;
				int particles2 = mParticleSystems[k].GetParticles(mLifeParticlesArray[k]);
				if (particles2 <= 0 || mLifeParticlesArray == null)
				{
					continue;
				}
				for (int l = 0; l < particles2; l++)
				{
					Vector3 vector4 = mLifeParticlesArray[k][l].position;
					if (flag)
					{
						vector4 = _LifeRoot.transform.TransformPoint(vector4);
					}
					vector4 += vector2;
					if (UnityEngine.Physics.Raycast(vector4, direction, out var hitInfo, maxDistance, _SkimSurfaceLayers, QueryTriggerInteraction.Ignore))
					{
						Vector3 position2 = hitInfo.point + vector3;
						if (flag)
						{
							position2 = _LifeRoot.transform.InverseTransformPoint(position2);
						}
						mLifeParticlesArray[k][l].position = position2;
						Quaternion rThis = Quaternion.FromToRotation(hitInfo.normal, Vector3.forward) * _LifeRoot.transform.rotation;
						mLifeParticlesArray[k][l].axisOfRotation = rThis.Forward();
						mLifeParticlesArray[k][l].rotation3D = rThis.eulerAngles;
					}
				}
				mParticleSystems[k].SetParticles(mLifeParticlesArray[k], particles2);
			}
		}

		public virtual void Release()
		{
			if (OnReleasedEvent != null)
			{
				OnReleasedEvent(this);
			}
			if (mLifeInstance != null)
			{
				UnityEngine.Object.Destroy(mLifeInstance);
			}
			UnityEngine.Object.Destroy(base.gameObject);
			mAge = 0f;
			mIsShuttingDown = false;
			OnReleasedEvent = null;
		}

		GameObject ILifeCore.gameObject => base.gameObject;
	}
}
