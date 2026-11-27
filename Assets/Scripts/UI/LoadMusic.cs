using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using SFB;
using TMPro;
using System.Linq;

public class LoadMusic : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioWaveDisplay audioWaveDisplay;
    public TMP_Text songTitleLabel;

    public void OnLoadMusicClicked()
    {
        Debug.Log("Loading Music");
        string[] url = StandaloneFileBrowser.OpenFilePanel("Select File", Application.persistentDataPath, "*", false);

        string uri = "file://" + url[0];

        StartCoroutine(LoadAndPlay(uri));
    }

    IEnumerator LoadAndPlay(string uri)
    {
        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(uri, AudioType.MPEG))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error: " + www.error);
            }
            else
            {
                AudioClip clip = DownloadHandlerAudioClip.GetContent(www);
                audioSource.clip = clip;
                audioSource.Play();

                Debug.Log("Music Loaded");
                songTitleLabel.text = uri.Split('\\').Last();

                audioWaveDisplay.SetDisplay();
            }
        }
    }
}
