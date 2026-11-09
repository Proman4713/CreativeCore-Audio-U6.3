using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class FootstepManager : MonoBehaviour {
	[Serializable]
	public struct StepAudioMapping {
		public string stepType;
		public List<AudioClip> audioSteps;
		public float volume;
	}

	[SerializeField]
	private List<StepAudioMapping> stepMappings = new();

	private Dictionary<string, List<AudioClip>> stepLists = new();
	private Dictionary<string, float> stepVolumes = new();

	private List<AudioClip> currentList;
	private float currentStepVolume = 1.0f;

	private AudioSource source;

	private void Start() {
		source = GetComponent<AudioSource>();
	}

	private void Awake() {
		foreach (StepAudioMapping mapping in stepMappings) {
			stepLists[mapping.stepType] = mapping.audioSteps;
			stepVolumes[mapping.stepType] = mapping.volume;
		}
	}

	public void PlayStep() {
		if (currentList == null)
			return;

		AudioClip clip = currentList[UnityEngine.Random.Range(0, currentList.Count)];
		source.PlayOneShot(clip, currentStepVolume);
	}

	private void OnControllerColliderHit(ControllerColliderHit hit) {
		string listName = $"{hit.transform.tag.ToLower()}Steps";

		if (stepLists.ContainsKey(listName)) {
			currentList = stepLists[listName];
			currentStepVolume = stepVolumes[listName];
		} else currentList = null;

		//switch (hit.transform.tag) {
		//	case "Grass":
		//		currentList = grassSteps;
		//		break;
		//	case "Water":
		//		currentList = waterSteps;
		//		break;
		//	case "Cave":
		//		currentList = caveSteps;
		//		break;
		//	default:
		//		currentList = null;
		//		break;
		//}
	}

}
