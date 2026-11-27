using System.IO;
using SFB;
using UnityEngine;

public class LoadFile : MonoBehaviour
{
    // Put this somewhere global
    public ProjectData data;

    public void OnLoadClicked()
    {
        Debug.Log("Loading file");
        string[] url = StandaloneFileBrowser.OpenFilePanel("Select File", Application.persistentDataPath, "*", false);

        FileStream fStream = null;
        try
        {
            fStream = File.OpenRead(url[0]);

            using (StreamReader sReader = new StreamReader(fStream))
            {
                string jsonText = sReader.ReadToEnd();
                data = JsonUtility.FromJson<ProjectData>(jsonText);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError(e);
        }
        
        if (fStream != null)
            fStream.Close();
            
        // ! Do something with the data
        // InputLoadedData();
    }
}
