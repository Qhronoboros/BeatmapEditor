using UnityEngine;

public class Note : MonoBehaviour
{
    private float _screenPosition;
    private float _spawnOffsetPosition;

    public void setSpawnOffsetPosition(float spawnOffsetPosition)
    {
        _spawnOffsetPosition = spawnOffsetPosition;
    }

    public void setScreenPosition(float screenPosition)
    {
        _screenPosition = screenPosition;
    }

    private void Awake()
    {
        GameManager.instance.offsetChanged.AddListener(Move);
    }

    public void Move(float waveformOffsetPosition)
    {
        transform.position = new Vector3(_spawnOffsetPosition - waveformOffsetPosition + _screenPosition,
                transform.position.y, 0.0f);
    }
}
