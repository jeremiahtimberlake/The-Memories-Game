using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovementController : MonoBehaviour
{
    public CharacterController _playerController;

    [SerializeField] private float _playerSpeed = 4f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 movePlayer = transform.right * x + transform.forward * z;

        _playerController.Move(movePlayer * _playerSpeed * Time.deltaTime);
    }
}
