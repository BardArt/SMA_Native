using System;
using System.Linq;
using System.Reflection;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Navigation;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.GoTo.UI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using PixelCrushers.DialogueSystem;
using UnityEngine;
using UnityEngine.AI;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.GoTo.Funciones
{
	public class RegistroDeFuncionesDeGoTo : CustomUpdatedMonobehaviourBase
	{
		private NavMeshPath path;

		static RegistroDeFuncionesDeGoTo()
		{
			LuaAutoRegisterAttribute.Load(MethodBase.GetCurrentMethod().DeclaringType);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			LuaAutoRegisterAttribute.Register(this);
			Lua.RegisterFunction("GoToEsTurnAround", this, GetType().GetMethod("GoToEsTurnAround"));
			Lua.RegisterFunction("GotoArticulo", this, GetType().GetMethod("GotoArticulo"));
			Lua.RegisterFunction("GotoNombre", this, GetType().GetMethod("GotoNombre"));
			Lua.RegisterFunction("GotoEsTurnedAroundToApply", this, GetType().GetMethod("GotoEsTurnedAroundToApply"));
			Lua.RegisterFunction("GotoKeyToApply", this, GetType().GetMethod("GotoKeyToApply"));
			Lua.RegisterFunction("PuedeNavegarAGoTo", this, GetType().GetMethod("PuedeNavegarAGoTo"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			LuaAutoRegisterAttribute.Unregister(this);
			Lua.UnregisterFunction("GoToEsTurnAround");
			Lua.UnregisterFunction("GotoArticulo");
			Lua.UnregisterFunction("GotoNombre");
			Lua.UnregisterFunction("GotoEsTurnedAroundToApply");
			Lua.UnregisterFunction("GotoKeyToApply");
			Lua.UnregisterFunction("PuedeNavegarAGoTo");
		}

		[LuaAutoRegister]
		public int GetSelectedRecostarseID(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
				OpcionesDeTHSDonaDeRecostarseisponiblesQueIniciaDialogoNext componentInChildren = character.GetComponentInChildren<OpcionesDeTHSDonaDeRecostarseisponiblesQueIniciaDialogoNext>();
				OpcionesDeTHSDonaDeRecostarseisponiblesQueIniciaDialogoPrev componentInChildren2 = character.GetComponentInChildren<OpcionesDeTHSDonaDeRecostarseisponiblesQueIniciaDialogoPrev>();
				if (!componentInChildren.isSelected && !componentInChildren2.isSelected)
				{
					Debug.LogError("ninguna fue seleccionada");
					return 0;
				}
				if (componentInChildren.isSelected)
				{
					return (int)componentInChildren.selectedAnimID;
				}
				if (componentInChildren2.isSelected)
				{
					return (int)componentInChildren2.selectedAnimID;
				}
				Debug.LogError("las dos aparecen como seleccionadas");
				return 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0;
			}
		}

		[LuaAutoRegister]
		public void Recostarse(string id, float animID)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				FemaleAnimController componentEnRoot = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentEnRoot<FemaleAnimController>();
				int num = Mathf.RoundToInt(animID);
				if (num > 0)
				{
					componentEnRoot.RecostarseEnCurrentRecostable((FemaleAnimatedRecostarseIDs)num);
				}
				else
				{
					componentEnRoot.LevantarseDeCurrentRecostable();
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool GoToEsTurnAround(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<OpcionesDeTHSDonaDeGoToDisponibles>().esTurnAround;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public string GotoArticulo(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				string id3 = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<OpcionesDeTHSDonaDeGoToDisponibles>().selectedKeys.Last();
				GoToScenaManager.GoTo goTo = Singleton<GoToScenaManager>.instance.Obtener(id3);
				return ObtenerDialogosUtil.ObtenerArticuloDeterminado(goTo.nombrable.esPlural, goTo.nombrable.esFemenino, DireccionDeEstimulo.recibida);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string GotoNombre(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				string id3 = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<OpcionesDeTHSDonaDeGoToDisponibles>().selectedKeys.Last();
				return Singleton<GoToScenaManager>.instance.Obtener(id3).nombrable.nombre.GetLocalizedText().FirstLetterToLowerCase();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string GotoKeyToApply(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<OpcionesDeTHSDonaDeGoToDisponibles>().selectedKeys.Last();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public bool GotoEsTurnedAroundToApply(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
				OpcionesDeTHSDonaDeGoToDisponibles componentInChildren = character.GetComponentInChildren<OpcionesDeTHSDonaDeGoToDisponibles>();
				if (componentInChildren.esTurnAround)
				{
					return !componentInChildren.esTurnedAround;
				}
				string id3 = componentInChildren.selectedKeys.Last();
				GoToScenaManager.GoTo goTo = Singleton<GoToScenaManager>.instance.Obtener(id3);
				if (!goTo.canTurnAround)
				{
					return false;
				}
				if (MainChar.current?.bodyAnimator?.transform == null)
				{
					return UnityEngine.Random.value > 0.5f;
				}
				Vector3 vector = MainChar.current.bodyAnimator.transform.position - goTo.transform.position;
				Vector3 to = goTo.transform.rotation * Vector3.forward;
				float num = Vector3.Angle(vector, to);
				Personalidad componentEnRoot = character.GetComponentEnRoot<Personalidad>();
				if (componentEnRoot == null || !componentEnRoot.timido)
				{
					return num > 90f;
				}
				return num < 90f;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool PuedeNavegarAGoTo(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
				string id3 = character.GetComponentInChildren<OpcionesDeTHSDonaDeGoToDisponibles>().selectedKeys.Last();
				Vector3 position = Singleton<GoToScenaManager>.instance.Obtener(id3).transform.position;
				Vector3 position2 = character.bodyAnimator.transform.position;
				if (SimpleFemaleNavigation.Navigator.IsOnTarget(position2, 1f, position, character.escala))
				{
					return true;
				}
				path = new NavMeshPath();
				if (!SimpleFemaleNavigation.Navigator.Find(path, position2, 1f, position, character.escala) || path.corners.Length == 0)
				{
					return false;
				}
				return Vector3.Distance(path.corners[path.corners.Length - 1], position) < 0.4f;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return true;
			}
			finally
			{
				path = null;
			}
		}
	}
}
