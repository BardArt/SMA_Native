using System;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.Globales;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandMoverListenerA : SequencerCommand
	{
		public void Start()
		{
			try
			{
				Character componentInParent = base.Sequencer.Listener.GetComponentInParent<Character>();
				if (componentInParent == null)
				{
					throw new ArgumentNullException("character", "character null reference.");
				}
				int id = GetParameterAsInt(0);
				ScenaCharacteresManager scenaCharacteresManager = SceneSingletonV2<ScenaCharacteresManager>.Instance(componentInParent.gameObject.scene);
				if (scenaCharacteresManager == null)
				{
					throw new ArgumentNullException("manager", "manager null reference.");
				}
				(scenaCharacteresManager.transformRegistrados.FirstOrDefault((ScenaCharacteresManager.TransformRegistrado t) => t.id == id) ?? throw new ArgumentNullException("trans", "trans null reference.")).Aplicar(componentInParent);
			}
			finally
			{
				Stop();
			}
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
