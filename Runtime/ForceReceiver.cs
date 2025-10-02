using System;
using UnityEngine;

namespace Com.LuisLabs.Physika
{
    public class ForceReceiver : MonoBehaviour
    {
        [SerializeField] private CharacterController controller;
        [SerializeField] private float drag = 0.3f;

        private float _veritcalVelocity;
        private Vector3 _dampingVelocity;

        public Vector3 Movement => Impact + Vector3.up * _veritcalVelocity;
        public Vector3 Impact { get; private set; }
        public float VerticalVelocity { get; private set; }
        public Vector3 DampingVelocity => _dampingVelocity;
        public Action OnAddForce { get; set; }

        private void Update()
        {
            if (controller.isGrounded)
            {
                _veritcalVelocity = Physics.gravity.y * Time.deltaTime;
            }
            else
            {
                _veritcalVelocity += Physics.gravity.y * Time.deltaTime;
            }

            Impact = Vector3.SmoothDamp(Impact, Vector3.zero, ref _dampingVelocity, drag);
        }

        public void AddForce(Vector3 force)
        {
            Impact += force;
            OnAddForce?.Invoke();
        }
    }
}