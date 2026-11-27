using System.IO;
using SFB;
using UnityEngine;

public class SaveFile : MonoBehaviour
{
    // Put this somewhere global
    public ProjectData data;

    public void OnSaveClicked()
    {
        Debug.Log("Saving file");
        // ! Put current project data in data variable
        // SetData();
        
        string url = StandaloneFileBrowser.SaveFilePanel("Select File", Application.persistentDataPath, "newFile.txt", "");

        FileStream fStream = null;
        try
        {
            fStream = File.Create(url);

            using(StreamWriter sWriter = new StreamWriter(fStream))
            {
                string jsonText = JsonUtility.ToJson(data);
                sWriter.Write(jsonText);
            }

            fStream.Flush();
        }
        catch (System.Exception e)
        {
            Debug.LogError(e);
        }
        
        if (fStream != null)
            fStream.Close();
    }
}
