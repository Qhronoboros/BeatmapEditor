using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
	public static GameManager instance { get; private set;}
    public static CommandManager commandManager;
    public static AudioWaveDisplay audioWaveDisplay;
    // public static UIManager uiManager;

    public static bool waveformIsSet = false;

    public UnityEvent<float> offsetChanged;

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
