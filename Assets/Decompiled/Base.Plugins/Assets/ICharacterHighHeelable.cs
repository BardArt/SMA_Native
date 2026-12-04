using UnityEngine;

namespace Assets
{
	public interface ICharacterHighHeelable
	{
		ModificableDeFloat grounderIkWeigthModificable { get; }

		float currentHeelLocalHeight { get; }

		float currentToeLocalHeight { get; }

		float currentHeelWorldHeight { get; }

		float currentToeWorldHeight { get; }

		float currentRealHeelLocalHeight { get; }

		float currentRealToeLocalHeight { get; }

		float currentHeelWorldTotalHeight { get; }

		float currentToeWorldTotalHeight { get; }

		float currentRealHeelWorldHeight { get; }

		float currentRealToeWorldHeight { get; }

		float currentRealHeelWorldTotalHeight { get; }

		float currentRealToeWorldTotalHeight { get; }

		void ResetHeight();

		void SetHeight(float toeLocalHeight, float heelLocalHeight, float toePoseWeight, float heelPoseWeight);

		Vector3 GetDownDirectionFromHeelsR();

		Vector3 GetDownDirectionFromHeelsL();

		Vector3 GetDownDirectionFromToesR();

		Vector3 GetDownDirectionFromToesL();

		Vector3 GetVirtualDownDirectionFromHeelR();

		Vector3 GetVirtualDownDirectionFromHeelL();

		Vector3 GetVirtualDownDirectionFromToeR();

		Vector3 GetVirtualDownDirectionFromToeL();
	}
}
