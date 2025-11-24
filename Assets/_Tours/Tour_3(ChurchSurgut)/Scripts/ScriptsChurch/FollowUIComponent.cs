using UnityEngine;

namespace ChurchSurgut
{

    public class FollowUIComponent : MonoBehaviour
    {
        [SerializeField] private Transform _moveTarget;
        [SerializeField] private Transform _lookTarget;
        [SerializeField] private float _distance = 3.0f;
        [SerializeField] private float _smoothTime = 0.3f;
        [SerializeField] private float _height;

        [SerializeField] private Transform _target;
        [SerializeField] private Transform _platform;
        [SerializeField] private Transform _point;

        private Vector3 _velocity = Vector3.zero;

        private void Start()
        {
            Debug.Log("FollowUIComponent готов к работе");
        }
        void Update()
        {        
            if(Vector3.Distance(_point.position, transform.position) > .2)
                transform.position = Vector3.SmoothDamp(transform.position, _point.position, ref _velocity, _smoothTime);
            else
                transform.position = Vector3.SmoothDamp(transform.position, _point.position, ref _velocity, _smoothTime, 0.03f);

            _platform.position = new Vector3(_target.position.x, _target.position.y - .8f, _target.position.z);
            _platform.eulerAngles = new Vector3(_platform.eulerAngles.x, _target.eulerAngles.y, _platform.eulerAngles.z);
            
            transform.LookAt(_platform);
        }
    }
}
