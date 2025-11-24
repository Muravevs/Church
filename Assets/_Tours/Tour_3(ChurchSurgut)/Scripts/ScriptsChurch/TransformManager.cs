using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace church
{
    public class TransformManager : MonoBehaviour
    {
        [SerializeField] private Transform _transform;
        [SerializeField] private float _speed;

        private float _deltaTransform;

        private bool _isScale;
        private bool _isRotation;
        private bool _isVertical;
        private bool _isHorizontalX;
        private bool _isHorizontalZ;

        private void Start()
        {
            Debug.Log("Запустился TransformManager");
        }
        private void FixedUpdate()
        {
            if (_isScale)       UpdateScale();
            if (_isRotation)    UpdateRotation();
            if (_isVertical)    UpdateVertical();
            if (_isHorizontalX) UpdateHorizontalX();
            if (_isHorizontalZ) UpdateHorizontalZ();
        }

        public void ChangeScale(float deltaScale)
        {
            Debug.Log("Запустился TransformManager.ChangeScale");
            SetupDelta(deltaScale);
            _isScale = true;
        }

        public void ChangeRotation(float deltaRotation)
        {
            Debug.Log("Запустился TransformManager.ChangeRotation");
            SetupDelta(deltaRotation);
            _isRotation = true;
        }

        public void ChangeVertical(float deltaVertical)
        {
            Debug.Log("Запустился TransformManager.ChangeVertical");
            SetupDelta(deltaVertical);
            _isVertical = true;
        }

        public void ChangeHorizontalX(float deltaHorizontal)
        {
            Debug.Log("Запустился TransformManager.ChangeHorizontalX");
            SetupDelta(deltaHorizontal);
            _isHorizontalX = true;
        }

        public void ChangeHorizontalZ(float deltaHorizontal)
        {
            Debug.Log("Запустился TransformManager.ChangeHorizontalZ");
            SetupDelta(deltaHorizontal);
            _isHorizontalZ = true;
        }

        public void StopTransform()
        {
            Debug.Log("Запустился TransformManager.StopTransform");
            _isScale = false;
            _isRotation = false;
            _isVertical = false;
            _isHorizontalX = false;
            _isHorizontalZ = false;
        }

        private void UpdateScale()
        {
            var scale = _transform.localScale;
            var delta = _deltaTransform * _speed * Time.fixedDeltaTime;

            _transform.localScale = new Vector3(scale.x + delta, scale.y + delta, scale.z + delta);
        }

        private void UpdateRotation()
        { 
            var rotation = _transform.localEulerAngles;
            var delta = _deltaTransform * _speed * Time.fixedDeltaTime;

            _transform.localEulerAngles = new Vector3(rotation.x, rotation.y + delta, rotation.z);
        }

        private void UpdateVertical()
        { 
            var position = _transform.localPosition;
            var delta = _deltaTransform * _speed * Time.fixedDeltaTime;

            _transform.localPosition = new Vector3(position.x, position.y + delta, position.z);
        }

        private void UpdateHorizontalX() 
        {
            var position = _transform.localPosition;
            var delta = _deltaTransform * _speed * Time.fixedDeltaTime;

            _transform.localPosition = new Vector3(position.x + delta, position.y, position.z);
        }

        private void UpdateHorizontalZ()
        {
            var position = _transform.localPosition;
            var delta = _deltaTransform * _speed * Time.fixedDeltaTime;

            _transform.localPosition = new Vector3(position.x, position.y, position.z + delta);
        }

        private void SetupDelta(float delta)
        {
            StopTransform();
            _deltaTransform = delta;
        }
    }
}

