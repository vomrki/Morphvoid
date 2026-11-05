using UnityEngine;

public class MainCameraMove : MonoBehaviour
{
    private Transform _target;
    [SerializeField] private float smoothSpeed = 5f;

    private Vector3 offset;

    void Start()
    {
        _target = GameObject.FindGameObjectWithTag("Main Hero").transform;
        offset = transform.position - _target.position;
    }

    private void Update()
    {
        if (_target != null)
        {
            _target = GameObject.FindGameObjectWithTag("Main Hero").transform;
        }
        
    }

    void LateUpdate()
    {
        if (_target != null)
        {
            Vector3 targetPosition = _target.position + offset;

            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition,
                smoothSpeed * Time.deltaTime
            );
        }
        
    }
}