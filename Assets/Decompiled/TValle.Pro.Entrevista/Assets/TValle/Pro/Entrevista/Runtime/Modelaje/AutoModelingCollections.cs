using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Assets.Base.Bones.Gizmos.BeachGirl.Runtime;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets.Base.RootMotion.BeachGirl.Interacciones;
using Assets.CustomPoses;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Modelaje.Mapas;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.Memorias.Archivos;
using RootMotion.Dynamics;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Assets.TValle.Pro.Entrevista.Runtime.Modelaje
{
	public class AutoModelingCollections : Singleton<AutoModelingCollections>
	{
		public enum TipoDePose
		{
			None,
			deRostro,
			dePechos,
			deTrasero,
			deEntrepierna
		}

		private static readonly string SourceDir = Path.Combine("Productos", "Juegos", "Reception", "AutoPoses");

		private static readonly string PortraitsSourceDir = Path.Combine("Assets", SourceDir);

		private static readonly string MapsSourceDir = Path.Combine("Assets", SourceDir, "Maps");

		[SerializeField]
		private List<AutoPoseMap> m_poses = new List<AutoPoseMap>();

		private Dictionary<TipoDePose, List<AutoPoseMap>> m_posesDeTipo = new Dictionary<TipoDePose, List<AutoPoseMap>>();

		private Dictionary<TipoDePose, Dictionary<AutoPoseMap, int>> m_indexDeMap = new Dictionary<TipoDePose, Dictionary<AutoPoseMap, int>>();

		private static HashSet<int> poseHistory_TEMP = new HashSet<int>();

		private Coroutine m_fillDataCoroutine;

		protected override void InitData(bool esEditorTime)
		{
			base.InitData(esEditorTime);
			if (!esEditorTime && (m_poses == null || m_poses.Count == 0))
			{
				StartCoroutine(LoadPosesRutine());
			}
		}

		private IEnumerator LoadPosesRutine()
		{
			AsyncOperationHandle<IList<AutoPoseMap>> loadedHandle = Addressables.LoadAssetsAsync<AutoPoseMap>("AutoPoseMaps", null);
			yield return loadedHandle;
			if (loadedHandle.Status != AsyncOperationStatus.Succeeded)
			{
				Debug.LogError("Couldn't load auto poses");
				yield break;
			}
			m_poses = new List<AutoPoseMap>(loadedHandle.Result);
			HashSet<AutoPoseMap> hashSet = new HashSet<AutoPoseMap>();
			HashSet<AutoPoseMap> hashSet2 = new HashSet<AutoPoseMap>();
			HashSet<AutoPoseMap> hashSet3 = new HashSet<AutoPoseMap>();
			HashSet<AutoPoseMap> hashSet4 = new HashSet<AutoPoseMap>();
			foreach (AutoPoseMap pose in m_poses)
			{
				bool flag = false;
				if (pose.expone.Count == 0)
				{
					hashSet.Add(pose);
					flag = true;
				}
				foreach (ParteDelCuerpoHumano item in pose.expone)
				{
					if (item.EsRostro())
					{
						hashSet.Add(pose);
						flag = true;
					}
					if (ParteDelCuerpoHumanoHelper.partesDeInteraccionSenosSet.Contains((int)item))
					{
						hashSet2.Add(pose);
						flag = true;
					}
					if (ParteDelCuerpoHumanoHelper.partesDeTraseroSet.Contains((int)item))
					{
						hashSet3.Add(pose);
						flag = true;
					}
					if (ParteDelCuerpoHumanoHelper.partesDeEntrepiernaSet.Contains((int)item))
					{
						hashSet4.Add(pose);
						flag = true;
					}
				}
				if (!flag)
				{
					hashSet.Add(pose);
				}
			}
			m_posesDeTipo.Clear();
			m_posesDeTipo.Add(TipoDePose.deRostro, new List<AutoPoseMap>(hashSet));
			m_posesDeTipo.Add(TipoDePose.dePechos, new List<AutoPoseMap>(hashSet2));
			m_posesDeTipo.Add(TipoDePose.deTrasero, new List<AutoPoseMap>(hashSet3));
			m_posesDeTipo.Add(TipoDePose.deEntrepierna, new List<AutoPoseMap>(hashSet4));
			m_indexDeMap.Clear();
			foreach (KeyValuePair<TipoDePose, List<AutoPoseMap>> item2 in m_posesDeTipo)
			{
				Dictionary<AutoPoseMap, int> dictionary = new Dictionary<AutoPoseMap, int>();
				m_indexDeMap.Add(item2.Key, dictionary);
				for (int i = 0; i < item2.Value.Count; i++)
				{
					AutoPoseMap key = item2.Value[i];
					dictionary.Add(key, i);
				}
			}
		}

		public AutoPoseMap Next(Character character, AutoPoseMap current, TipoDePose tipo, ICollection<AutoPoseMap> historial)
		{
			if (tipo == TipoDePose.None)
			{
				tipo = TipoDePose.deRostro;
				Debug.LogError("no se especifico tipo de pose, se eligira rostro");
			}
			try
			{
				foreach (AutoPoseMap item in historial)
				{
					Dictionary<AutoPoseMap, int> dictionary = m_indexDeMap[tipo];
					if (dictionary.ContainsKey(item))
					{
						poseHistory_TEMP.Add(dictionary[item]);
					}
				}
				List<AutoPoseMap> list = m_posesDeTipo[tipo];
				CustomPoseTransformData.PoseSignature target;
				float firstProbability;
				float probabilityIncrease;
				if (current == null)
				{
					target = CustomPoseTransformData.GenerarSignature(character);
					firstProbability = 0.15f;
					probabilityIncrease = 0.01f;
				}
				else
				{
					target = current.signature;
					firstProbability = 0.33f;
					probabilityIncrease = 0.33f;
				}
				return list[CustomPoseTransformData.PoseSignature.FindPoseWithProbability(target, list, poseHistory_TEMP, firstProbability, probabilityIncrease).index];
			}
			finally
			{
				poseHistory_TEMP.Clear();
			}
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
		}

		private IEnumerator FillDataFromDiskRutine()
		{
			List<string> moved;
			string[] array = ArchivosEnDisco.ExistentesLocalesPorFechaModificacion(".png", out moved, SourceDir);
			Character currentChar = TargetChar.instance?.character;
			InteraccionesBasicasDeFemale m_interacciones = currentChar.GetComponentEnRoot<InteraccionesBasicasDeFemale>();
			PuppetMaster puppetMaster = currentChar.GetComponentEnRoot<PuppetMaster>();
			CustomPosesDeFemaleCharacter customPosesDeFemaleCharacter = currentChar.GetComponentEnRoot<CustomPosesDeFemaleCharacter>();
			bool currentGoToIsTurnedAround;
			GoToScenaManager.GoTo currentGotoTarget = Singleton<GoToScenaManager>.instance.CurrentGoTo(currentChar.animatorRootMotionTransform, out currentGoToIsTurnedAround);
			InteraccionDeCharacterFemenino m_customInteraccionA = m_interacciones.Obtener(InteraccionPrimariaName.customA.GetInteractionID());
			InteraccionDeCharacterFemenino m_customInteraccionB = m_interacciones.Obtener(InteraccionPrimariaName.customB.GetInteractionID());
			string[] array2 = array;
			foreach (string portraitName in array2)
			{
				if (m_customInteraccionA.instancia.ejecutandose)
				{
					m_customInteraccionA.instancia.Detener();
					yield return new WaitForSeconds(2f);
				}
				if (m_customInteraccionB.instancia.ejecutandose)
				{
					m_customInteraccionB.instancia.Detener();
					yield return new WaitForSeconds(2f);
				}
				puppetMaster.mode = PuppetMaster.Mode.Kinematic;
				yield return new WaitForSeconds(1f);
				string data = null;
				SaveLoadPoses.CargarLocal(portraitName, out var imagen, ref data, SourceDir);
				m_interacciones.ObtenerNextCustom(out var nextCustom, out var puedeUsarseTransicion);
				CustomPoseTransformData customPoseTransformData = SaveLoadCustomPoses.LoadSavedData(currentChar, data, nextCustom.GetInteractionID(), null, null);
				InteraccionDeCharacterFemenino interUsarInstancia = GetInter(nextCustom);
				interUsarInstancia.instancia.ForzarEjecucion(-1f, 1f, 1f, 1f, terminarDeInmediatoEjecutandosen: true, puedeUsarseTransicion);
				yield return new WaitForSeconds(6f);
				puppetMaster.mode = PuppetMaster.Mode.Kinematic;
				yield return new WaitForSeconds(6f);
				yield return new WaitForEndOfFrame();
				GizmosDeSkeleton gizmosDeSkeleton = customPosesDeFemaleCharacter.ObtenerGizmosDeSkeleton(nextCustom.GetInteractionID());
				PrepararCustomPoseOnEditMode prepararCustomPoseOnEditMode = customPosesDeFemaleCharacter.ObtenerPrepararCustomPoseOnEditMode(nextCustom.GetInteractionID());
				GizmoDeBoneRMInfo[] componentsInChildren = gizmosDeSkeleton.GetComponentsInChildren<GizmoDeBoneRMInfo>();
				MemoriaJsonGenerica memoriaJsonGenerica = SaveLoadCustomPoses.GenerarSaveData(currentChar, gizmosDeSkeleton, prepararCustomPoseOnEditMode, currentGotoTarget, currentGoToIsTurnedAround, componentsInChildren, new Vector3(0f, 0.01f, 0f), overrrideMusclesToDefaults: true, overrrideEffectorsAlwaysSupport: true, overrrideEffectorsNeverReact: true);
				string dataCorregida = memoriaJsonGenerica.root.Save();
				PoseQueExponePartes exponePartes = interUsarInstancia.instancia.GetComponent<PoseQueExponePartes>();
				exponePartes.UpdateCurrentExposingPartes();
				yield return null;
				yield return new WaitForEndOfFrame();
				HashSet<ParteDelCuerpoHumano> hashSet = new HashSet<ParteDelCuerpoHumano>(exponePartes.exponiendoPartes);
				Debug.Log(string.Join(", ", hashSet));
				AutoPoseMap map = GetMap(portraitName);
				map.portrait = new AssetReference(GetPortraitID(portraitName));
				map.expone = new List<ParteDelCuerpoHumano>(hashSet);
				map.signature = customPoseTransformData.GenerarSignature();
				map.data = dataCorregida;
				if (string.IsNullOrWhiteSpace(map.data))
				{
					throw new InvalidOperationException();
				}
				ForceToSave(map);
				UnityEngine.Object.Destroy(imagen);
				customPoseTransformData.Dispose();
				imagen = null;
			}
			m_fillDataCoroutine = null;
			InteraccionDeCharacterFemenino GetInter(InteraccionPrimariaName interName)
			{
				return interName switch
				{
					InteraccionPrimariaName.customA => m_customInteraccionA, 
					InteraccionPrimariaName.customB => m_customInteraccionB, 
					_ => throw new ArgumentOutOfRangeException(interName.ToString()), 
				};
			}
		}

		private static string GetPortraitID(string archiveName)
		{
			return null;
		}

		private static AutoPoseMap GetMap(string archiveName)
		{
			return null;
		}

		private static void ForceToSaveAll()
		{
		}

		private static void ForceToSave(ScriptableObject map)
		{
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				activado = true,
				editorTimeVisible = false,
				confirmar = true,
				text = "LoadPosesFromDisk"
			};
		}
	}
}
