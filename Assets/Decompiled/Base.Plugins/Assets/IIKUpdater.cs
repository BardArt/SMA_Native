using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	public interface IIKUpdater
	{
		bool physicsIKEnabled { get; set; }

		bool ikEnabled { get; set; }

		IReadOnlyList<Component> sortedIKs { get; }

		int cantidadDeIKs { get; }

		int cantidadDeLayers { get; }

		int cantidadDeIKsActivos { get; }

		bool esPhysicsIK { get; }

		event Action<IIKUpdater> onFixingTransforms;

		event Action<IIKUpdater> onFixedTransforms;

		event Action<IIKUpdater> onAllIKsUpdating;

		event IIKUpdateEventoHandler onSingleIKUpdating;

		event IIKPassEventoHandler onSingleIKUpdatingJustPass0;

		event IIKPassEventoHandler onSingleIKUpdatingJustPass1;

		event IIKPassEventoHandler onSingleIKUpdatingJustPass2;

		event IIKPassEventoHandler onSingleIKUpdatingJustPass3;

		event IIKPassEventoHandler onSingleIKUpdatingPass1;

		event IIKPassEventoHandler onSingleIKUpdatingPass2;

		event IIKPassEventoHandler onSingleIKUpdatingPass3;

		event IIKPassEventoHandler onSingleIKUpdatedPass1;

		event IIKPassEventoHandler onSingleIKUpdatedPass2;

		event IIKPassEventoHandler onSingleIKUpdatedPass3;

		event IIKPassEventoHandler onSingleIKUpdatedPostPasses;

		event IIKUpdateEventoHandler onSingleIKUpdated;

		event Action<IIKUpdater> onAllIKsUpdated;

		event Action<IIKUpdater> onPhysicsIKUpdating;

		event Action<IIKUpdater> onPhysicsIKUpdated;

		[Obsolete("", true)]
		event Action<IIKUpdater> iKsFixedTransforms;

		[Obsolete("", true)]
		event Action<IIKUpdater> lookAtIKsBodyUpdating;

		[Obsolete("", true)]
		event Action<IIKUpdater> lookAtIKsBodyUpdated;

		[Obsolete("", true)]
		event Action<IIKUpdater> lookAtIKsHeadUpdating;

		[Obsolete("", true)]
		event Action<IIKUpdater> lookAtIKsHeadUpdated;

		IReadOnlyList<Component> SortedIKsDeLayer(int layer);

		int LayerDeIK(Component IK);

		int InvertLayerDeIK(Component IK);

		int IndexEnLayerDeIK(Component IK, out bool ultimoDeLayer);

		void SwitchLayerIks(int layer);

		int IDDeIK(Component IK);

		[Obsolete("", true)]
		int InvertIDDeIK(Component IK);

		Component IKDeID(int IKID);

		bool IKEstaActivo(int IKID);

		int CantidadDePasadasDeIK(int IKID);

		int CantidadDePasadasDeIK(Component IK);

		int CurrentPassIndexDeIK(int IKID);

		int CurrentPassIndexDeIK(Component IK);
	}
}
