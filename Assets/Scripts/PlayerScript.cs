using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    Rigidbody rb;
    public Vector3 hvel;
    [SerializeField] float runSpeed = 50f;
    [SerializeField] float jumpHeight = 6f;
    private bool isGrounded;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit hit;
        Vector3 downLil = 0.89f * Vector3.down;

        if (Input.GetKey(KeyCode.W))
        {
            hvel = transform.forward * runSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.S))
        {
            hvel = -transform.forward * runSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.A))
        {
            hvel = -transform.right * runSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.D))
        {
            hvel = transform.right * runSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.Space)&& isGrounded)
        {
            hvel.y = jumpHeight;
        }

        
        
        if (Physics.Raycast(rb.position+downLil, Vector3.forward, out hit, 0.3f))
        {
            Debug.DrawRay(rb.position + downLil, Vector3.forward * hit.distance, Color.red);
            if(hvel.z > 0)
            {
                hvel.z = 0;
                Debug.LogError("FDASDAD");
            }
        }
        if (Physics.Raycast(rb.position+ downLil, Vector3.back, out hit, 0.3f))
        {
            Debug.DrawRay(rb.position + downLil, Vector3.back * hit.distance, Color.red);
            if(hvel.z < 0)
            {
                hvel.z = 0;
                Debug.LogError("FDASDAD");
            }
        }
        if (Physics.Raycast(rb.position+ downLil, Vector3.right, out hit, 0.3f))
        {
            Debug.DrawRay(rb.position + downLil, Vector3.left * hit.distance, Color.red);
            if(hvel.x > 0)
            {
                hvel.x = 0;
                Debug.LogError("FDASDAD");
            }
        }
        if (Physics.Raycast(rb.position+ downLil, Vector3.left, out hit, 0.3f))
        {
            Debug.DrawRay(rb.position + downLil, Vector3.left * hit.distance, Color.red);
            if(hvel.x < 0)
            {
                hvel.x = 0;
                Debug.LogError("FDASDAD");
            }
        }




        rb.linearVelocity += hvel;
        hvel = Vector3.zero;


    }

    public void spawnPlayer()
    {
        Vector3 spawnPosition = new Vector3(Random.Range(0, 16),100, Random.Range(0, 16));
        RaycastHit hit;
        if (Physics.Raycast(spawnPosition, Vector3.down, out hit, Mathf.Infinity))
        {
            //Debug.DrawRay(spawnPosition, Vector3.down * hit.distance, Color.red,30);
            transform.position = hit.point + Vector3.up;
        }
    }
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.tag == "Block")
        {
            isGrounded = true;
        } 
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Block")
        {
            isGrounded = false;
        }
    }
}
