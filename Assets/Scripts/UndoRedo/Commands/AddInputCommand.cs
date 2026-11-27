using UnityEngine;
using UnityEngine.InputSystem;

public class AddInputCommand : ICommand
{
    private GameObject _notePrefab;
    private GameObject _parent;
    private GameObject _noteObject;
    private float _positionY = 0.0f;

    private float _spawnPositionX = Mathf.Infinity;
    private int _spawnOffsetPosition = -1;

    public AddInputCommand(GameObject notePrefab, GameObject parent, float positionY)
    {
        _notePrefab = notePrefab;
        _parent = parent;
        _positionY = positionY;
    }

    public void Execute()
    {
        if (!GameManager.waveformIsSet) return;
        // Should be on mouse release

        if (_spawnPositionX == Mathf.Infinity)
            _spawnPositionX = Input.mousePosition.x;
        if (_spawnOffsetPosition == -1)
            _spawnOffsetPosition = GameManager.audioWaveDisplay.Offset;

        _noteObject = Object.Instantiate(_notePrefab, new Vector3(
                _spawnOffsetPosition - GameManager.audioWaveDisplay.Offset + _spawnPositionX, _positionY, 0.0f), Quaternion.identity);
        _noteObject.transform.SetParent(_parent.transform);
        _noteObject.transform.localPosition = new Vector3(_noteObject.transform.position.x, 0.0f, 0.0f);
        _noteObject.GetComponent<Note>().setSpawnOffsetPosition(_spawnOffsetPosition);
        _noteObject.GetComponent<Note>().setScreenPosition(_spawnPositionX);
    }

    public void Undo()
    {
        Object.Destroy(_noteObject);
    }
}
