using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Updater;
using TValleCustomClases;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets._ReusableScripts.Globales
{
	public sealed class LucesEnEscena : Singleton<LucesEnEscena>
	{
		public bool debugDrawCast;

		public bool debugPrintHits;

		public float coolDownTime = 10f;

		[Header("No deshabilitar el gameobject de la luz, simple mente desactivar el componente Light, asi este singleton la puede encontrar")]
		[Tooltip("No deshabilitar el gameobject de la luz, simple mente desactivar el componente Light, asi este singleton la puede encontrar")]
		[SerializeField]
		[ReadOnlyUI]
		private LuzEnEscena[] m_luces;

		private CoolDown m_coolDown = new CoolDown();

		private static RaycastHit[] m_RaycastHitResultTemp = new RaycastHit[100];

		private static Collider[] m_overlapTemp = new Collider[100];

		private static HashSet<Collider> m_validOverlapSelfTemp = new HashSet<Collider>();

		private static readonly ConditionalWeakTable<Dictionary<LuzEnEscena, bool>, Dictionary<Light, bool>> m_untrackedDirectionalsStates = new ConditionalWeakTable<Dictionary<LuzEnEscena, bool>, Dictionary<Light, bool>>();

		public ModificableDeFloat modificableDeEmisionDeCamaraScreens => Singleton<Luces>.instance.modificableDeEmisionDeCamaraScreens;

		protected override void InitData(bool esEditorTime)
		{
			UpdateLuces();
		}

		protected override void DoAwake()
		{
			base.DoAwake();
			GlobalUpdater.instancia.beforeUpdate += Instancia_beforeUpdate;
			SceneManager.sceneLoaded += SceneManager_sceneLoaded;
			SceneManager.sceneUnloaded += SceneManager_sceneUnloaded;
			SceneManager.activeSceneChanged += SceneManager_activeSceneChanged;
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			if (GlobalUpdater.IsInScene)
			{
				GlobalUpdater.instancia.beforeUpdate -= Instancia_beforeUpdate;
			}
			SceneManager.sceneLoaded -= SceneManager_sceneLoaded;
			SceneManager.sceneUnloaded -= SceneManager_sceneUnloaded;
			SceneManager.activeSceneChanged -= SceneManager_activeSceneChanged;
		}

		private void SceneManager_activeSceneChanged(Scene arg0, Scene arg1)
		{
			if (initiated)
			{
				UpdateLuces();
			}
		}

		private void SceneManager_sceneUnloaded(Scene arg0)
		{
			if (initiated)
			{
				UpdateLuces();
			}
		}

		private void SceneManager_sceneLoaded(Scene arg0, LoadSceneMode arg1)
		{
			if (initiated)
			{
				UpdateLuces();
			}
		}

		private void Instancia_beforeUpdate()
		{
			if (!m_coolDown.isOn && initiated)
			{
				m_coolDown.ApplyNextRandomMod(coolDownTime, 0.25f);
				UpdateLuces();
			}
		}

		public Dictionary<LuzEnEscena, bool> GetCurrentState()
		{
			Dictionary<LuzEnEscena, bool> state = m_luces.ToDictionary((LuzEnEscena l) => l, (LuzEnEscena l) => l.light.enabled);
			Dictionary<Light, bool> untrackedDirectionals = new Dictionary<Light, bool>();
			Light[] allLights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			for (int i = 0; i < allLights.Length; i++)
			{
				Light light = allLights[i];
				if (light != null && light.type == LightType.Directional && light.GetComponent<LuzEnEscena>() == null)
				{
					untrackedDirectionals[light] = light.enabled;
				}
			}
			if (untrackedDirectionals.Count > 0)
			{
				m_untrackedDirectionalsStates.Add(state, untrackedDirectionals);
			}
			return state;
		}

		public void SetState(Dictionary<LuzEnEscena, bool> state)
		{
			for (int i = 0; i < m_luces.Length; i++)
			{
				if (state.TryGetValue(m_luces[i], out var value))
				{
					m_luces[i].light.enabled = value;
				}
			}
			if (state != null && m_untrackedDirectionalsStates.TryGetValue(state, out var untrackedDirectionals))
			{
				foreach (KeyValuePair<Light, bool> item in untrackedDirectionals)
				{
					if (item.Key != null)
					{
						item.Key.enabled = item.Value;
					}
				}
				m_untrackedDirectionalsStates.Remove(state);
			}
		}

		public void SetDirectionalsState(bool enabled)
		{
			for (int i = 0; i < m_luces.Length; i++)
			{
				LuzEnEscena luzEnEscena = m_luces[i];
				if (luzEnEscena.light.type == LightType.Directional)
				{
					luzEnEscena.light.enabled = enabled;
				}
			}
			Light[] allLights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			for (int j = 0; j < allLights.Length; j++)
			{
				Light light = allLights[j];
				if (light != null && light.type == LightType.Directional && light.GetComponent<LuzEnEscena>() == null)
				{
					light.enabled = enabled;
				}
			}
		}

		public void UpdateLuces()
		{
			m_luces = UnityEngine.Object.FindObjectsByType<LuzEnEscena>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
		}

		public bool ObjetoEsIluminado(Transform root, Renderer renderer, float objectRadius, Vector3 forward, List<LuzEnEscena> lucesIluminando, List<float> intensidadesMods, Func<Collider, bool> colliderEsObjeto = null, IList<Light> ignorar = null, Vector3? rendererPunto = null)
		{
			if (lucesIluminando.Count > 0 || intensidadesMods.Count > 0)
			{
				lucesIluminando.Clear();
				intensidadesMods.Clear();
			}
			if (renderer == null || !renderer.enabled)
			{
				return false;
			}
			Vector3 punto = ((!rendererPunto.HasValue) ? renderer.bounds.center : rendererPunto.Value);
			for (int i = 0; i < m_luces.Length; i++)
			{
				LuzEnEscena luzEnEscena = m_luces[i];
				if (!(luzEnEscena.influenciaMod <= 0f) && luzEnEscena.enabled && luzEnEscena.light.isActiveAndEnabled && (ignorar == null || !ignorar.Contains(luzEnEscena.light)) && LuzIlluminaObjeto(root, luzEnEscena, objectRadius, renderer.transform, punto, forward, out var intensidadMod, colliderEsObjeto))
				{
					lucesIluminando.Add(luzEnEscena);
					intensidadesMods.Add(intensidadMod);
				}
			}
			if (lucesIluminando.Count > 0)
			{
				return true;
			}
			return false;
		}

		private bool LuzIlluminaObjeto(Transform root, LuzEnEscena luz, float objectRadius, Transform objeto, Vector3 punto, Vector3 forward, out float intensidadMod, Func<Collider, bool> colliderEsObjeto)
		{
			intensidadMod = 0f;
			return luz.light.type switch
			{
				LightType.Spot or LightType.Pyramid or LightType.Box => SpotIluminaPunto(root, luz, objectRadius, objeto, punto, forward, out intensidadMod, luz.light.range + luz.light.range * luz.light.bounceIntensity * 0.05f, colliderEsObjeto),
				LightType.Directional => DirectionalIluminaPunto(root, luz, objeto, objectRadius, punto, forward, out intensidadMod, colliderEsObjeto), 
				LightType.Point => PointIluminaPunto(root, luz, objeto, objectRadius, punto, forward, -1f, out intensidadMod, luz.light.range + luz.light.range * luz.light.bounceIntensity * 0.15f, colliderEsObjeto), 
				LightType.Rectangle or LightType.Disc or LightType.Tube => AreaIluminaPunto(root, luz, objectRadius, objeto, punto, forward, out intensidadMod, luz.light.range + luz.light.range * luz.light.bounceIntensity * 0.05f, colliderEsObjeto),
				_ => false,
			};
		}

		private bool SpotIluminaPunto(Transform root, LuzEnEscena luz, float objectRadius, Transform objeto, Vector3 punto, Vector3 forward, out float intensidadMod, float maxRange, Func<Collider, bool> colliderEsObjeto)
		{
			return PointIluminaPunto(root, luz, objeto, objectRadius, punto, forward, luz.light.spotAngle * 0.5f, out intensidadMod, maxRange, colliderEsObjeto);
		}

		private bool AreaIluminaPunto(Transform root, LuzEnEscena luz, float objectRadius, Transform objeto, Vector3 punto, Vector3 forward, out float intensidadMod, float maxRange, Func<Collider, bool> colliderEsObjeto)
		{
			float maxAngle = luz.light.type == LightType.Tube ? -1f : 90f;
			return PointIluminaPunto(root, luz, objeto, objectRadius, punto, forward, maxAngle, out intensidadMod, maxRange, colliderEsObjeto);
		}

		private bool DirectionalIluminaPunto(Transform root, LuzEnEscena luz, Transform objeto, float objectRadius, Vector3 punto, Vector3 forward, out float intensidadMod, Func<Collider, bool> colliderEsObjeto)
		{
			Vector3 start = Math3d.ProjectPointOnPlane(luz.transform.forward, luz.transform.position, punto);
			intensidadMod = 1f;
			if (Cast(root, objeto, start, punto, 999f, colliderEsObjeto, 0.1f * luz.light.bounceIntensity, objectRadius))
			{
				intensidadMod = 0f;
				return false;
			}
			return true;
		}

		private bool PointIluminaPunto(Transform root, LuzEnEscena luz, Transform objeto, float objectRadius, Vector3 punto, Vector3 forward, float maxAngle, out float intensidadMod, float maxRange, Func<Collider, bool> colliderEsObjeto = null)
		{
			Vector3 position = luz.transform.position;
			Vector3 forward2 = luz.transform.forward;
			float num = IntensidadSegunAngulo(position, forward2, punto, forward, maxAngle);
			if (num <= 0f)
			{
				intensidadMod = 0f;
				return false;
			}
			float num2 = IntensadadSegunDistancia(position, punto, maxRange);
			if (num2 <= 0f)
			{
				intensidadMod = 0f;
				return false;
			}
			intensidadMod = num * num2;
			if (Cast(root, objeto, position, punto, maxRange, colliderEsObjeto, Mathf.Min(0.1f, luz.light.range * 0.3333f * luz.light.bounceIntensity), objectRadius))
			{
				intensidadMod = 0f;
				return false;
			}
			return true;
		}

		private float IntensidadSegunAngulo(Vector3 luzPunto, Vector3 luzForward, Vector3 punto, Vector3 ojoForward, float maxAngle)
		{
			Vector3 normalized = (luzPunto - punto).normalized;
			float num = Vector3.Dot(ojoForward, normalized);
			if (num <= 0f)
			{
				return 0f;
			}
			if (maxAngle < 0f)
			{
				return num;
			}
			Vector3 normalized2 = (punto - luzPunto).normalized;
			if (Vector3.Dot(luzForward, normalized2) <= 0f)
			{
				return 0f;
			}
			float num2 = Vector3.Angle(luzForward, normalized2);
			if (num2 >= maxAngle)
			{
				return 0f;
			}
			return Mathf.InverseLerp(maxAngle, 0f, num2) * num;
		}

		private float IntensadadSegunDistancia(Vector3 luzpunto, Vector3 punto, float range)
		{
			float value = Vector3.Distance(luzpunto, punto);
			return Mathf.InverseLerp(range, 0f, value);
		}

		private bool Cast(Transform root, Transform objeto, Vector3 start, Vector3 end, float maxDistance, Func<Collider, bool> colliderEsObjeto, float distanciaDeTolerancia, float objectRadius)
		{
			bool queriesHitBackfaces = Physics.queriesHitBackfaces;
			Physics.queriesHitBackfaces = true;
			int num = Physics.OverlapSphereNonAlloc(end, objectRadius, m_overlapTemp, Singleton<ConfiguracionGeneral>.instance.layers.layerMaskSombra, QueryTriggerInteraction.Ignore);
			for (int i = 0; i < num; i++)
			{
				Collider collider = m_overlapTemp[i];
				if (collider.transform.IsChildOf(root))
				{
					m_validOverlapSelfTemp.Add(collider);
				}
			}
			Vector3 direction = end - start;
			int num2 = Physics.RaycastNonAlloc(start, direction, m_RaycastHitResultTemp, Mathf.Min(direction.magnitude, maxDistance), Singleton<ConfiguracionGeneral>.instance.layers.layerMaskSombra, QueryTriggerInteraction.Ignore);
			try
			{
				int num3 = num2;
				RaycastHit raycastHit = default(RaycastHit);
				for (int j = 0; j < num2; j++)
				{
					raycastHit = m_RaycastHitResultTemp[j];
					ITransparentPhyscisObject component;
					ITransparentPhyscisObject component2;
					if (m_validOverlapSelfTemp.Contains(raycastHit.collider))
					{
						num3--;
					}
					else if (raycastHit.rigidbody?.TryGetComponent<ITransparentPhyscisObject>(out component) == true || raycastHit.collider?.TryGetComponent<ITransparentPhyscisObject>(out component2) == true)
					{
						num3--;
					}
				}
				bool flag = num3 > 0;
				if (debugPrintHits && flag)
				{
					Debug.Log("Objeto Q Produce Sombra, Impactado: " + raycastHit.collider.name);
				}
				if (debugDrawCast)
				{
				}
				if (flag)
				{
					if (raycastHit.collider.transform.IsChildOf(objeto) || (colliderEsObjeto != null && colliderEsObjeto(raycastHit.collider)))
					{
						flag = false;
					}
					if (flag && Vector3.Distance(raycastHit.point, end) <= distanciaDeTolerancia)
					{
						flag = false;
					}
				}
				if (Physics.queriesHitBackfaces != queriesHitBackfaces)
				{
					Physics.queriesHitBackfaces = queriesHitBackfaces;
				}
				return flag;
			}
			finally
			{
				m_validOverlapSelfTemp.Clear();
				Array.Clear(m_overlapTemp, 0, num);
				Array.Clear(m_RaycastHitResultTemp, 0, num2);
			}
		}

		[Obsolete("", true)]
		private bool Cast(Transform objeto, Vector3 start, Vector3 end, Func<Collider, bool> colliderEsObjeto, float distanciaDeTolerancia)
		{
			bool queriesHitBackfaces = Physics.queriesHitBackfaces;
			Physics.queriesHitBackfaces = true;
			RaycastHit hitInfo;
			bool flag = Physics.Linecast(start, end, out hitInfo, Singleton<ConfiguracionGeneral>.instance.layers.layerMaskSombra, QueryTriggerInteraction.Ignore);
			if (debugPrintHits && flag)
			{
				Debug.Log("Objeto Q Produce Sombra, Impactado: " + hitInfo.collider.name);
			}
			if (debugDrawCast)
			{
			}
			if (flag)
			{
				if (hitInfo.collider.transform.IsChildOf(objeto) || (colliderEsObjeto != null && colliderEsObjeto(hitInfo.collider)))
				{
					flag = false;
				}
				if (flag && Vector3.Distance(hitInfo.point, end) <= distanciaDeTolerancia)
				{
					flag = false;
				}
			}
			if (Physics.queriesHitBackfaces != queriesHitBackfaces)
			{
				Physics.queriesHitBackfaces = queriesHitBackfaces;
			}
			return flag;
		}
	}
}
