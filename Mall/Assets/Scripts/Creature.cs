using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;

public class Creature : MonoBehaviour
{
    public int speed = 8;
    CharacterController cc;

    [Header("Gravity")]
    public Transform groundCheck;
    
    public LayerMask groundMask;
    Vector3 gravityVector;
    
    public float gravityAccel;
    public float jumpPower = 10f;


    void Awake()
    {
        cc = GetComponent<CharacterController>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gravityVector = new Vector3(0,-2,0);
    }

    // Update is called once per frame
    void Update()
    {
        SimulateGravity();
    }

    public bool OnGround()
    {
        Collider[] colliders = Physics.OverlapSphere(groundCheck.position, .25f, groundMask);
        if(colliders.Length > 0)
        {
            return true;
        }
        return false;
    }
    public void SimulateGravity()
    {
        if(OnGround() && gravityVector.y <=0)
        {
            //Debug.Log("On Ground");
            gravityVector = new Vector3(0,-2,0);
        }
        gravityVector.y += gravityAccel * Time.deltaTime;
        cc.Move(gravityVector * Time.deltaTime);
    }
    public void Teleport(Vector3 position)
    {
        cc.enabled = false;
        transform.position = position;
        cc.enabled = true;
    }
    public void Move(Vector3 direction)
    {
        if (direction == Vector3.zero)
        {
            return;
        }
        direction = direction.normalized;
        cc.Move(direction * speed * Time.deltaTime);

        //transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(direction), rotate_speed * Time.deltaTime);  
    }

    public void Jump()
    {
        if (!OnGround())
        {
            return;
        }
        gravityVector = new Vector3(0, jumpPower, 0);
    }

    public void RotatePlayerForCamera(Transform cameraTransform)
    {
        transform.rotation = cameraTransform.rotation;
    }
 

   
    public void RestartGame(int timer)
    {
        Debug.Log("Game Restarting...");
        StartCoroutine(GameRestartRoutine(timer));
    }

    IEnumerator GameRestartRoutine(int timer)
    {
        yield return new WaitForSeconds(timer);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

