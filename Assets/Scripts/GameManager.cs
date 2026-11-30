using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
	public static GameManager instance { get; private set;}
    public static CommandManager commandManager;
    public static AudioWaveDisplay audioWaveDisplay;
    // public static UIManager uiManager;

    public static bool waveformIsSet = false;
    public static ProjectData data;

    public UnityEvent<float> offsetChanged;
    // Audio clip and song title
    public UnityEvent<AudioClip, string> musicSet;

	private void Awake()
	{
		if (instance == null)
			instance = this;
		else 
		{
			Debug.LogError($"A GameManager already exists, deleting self: {name}");
			Destroy(gameObject);
		}
	}
}
