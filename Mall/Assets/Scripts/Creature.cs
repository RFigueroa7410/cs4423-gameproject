using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;

public class Creature : MonoBehaviour
{
    public int speed = 8;
    CharacterController cc;
    [Header("Throw Settings")]
    public float force = 20f;
    public float upwardsModifier = 1.5f;
    public ItemSO equippedItem;
    [Header("Gravity")]
    public bool noclipEnabled = false;
    public Transform groundCheck;
    Shoot shootScript;
    ThrowableLauncher throwScript;
    public LayerMask groundMask;
    Vector3 gravityVector;
    
    public float gravityAccel;
    public float jumpPower = 10f;


    void Awake()
    {
        cc = GetComponent<CharacterController>();
        shootScript = GetComponent<Shoot>();
        throwScript = GetComponent<ThrowableLauncher>();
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
        if (colliders.Length > 0)
        {
            return true;
        }
        return false;
    }
    void SimulateGravity()
    {
        if (noclipEnabled)
        {
            return;
        }
        if (OnGround() && gravityVector.y <= 0)
        {
            //Debug.Log("On Ground");
            gravityVector = new Vector3(0, -2, 0);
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
        if (noclipEnabled || !OnGround() )
        {
            return;
        }
        gravityVector = new Vector3(0, jumpPower, 0);
    }
    public void RotatePlayerForCamera(Transform cameraTransform)
    {
        transform.rotation = cameraTransform.rotation;
    }
    public void ToggleNoClip()
    {
        noclipEnabled = !noclipEnabled;

        Collider collider = GetComponentInParent<Collider>();
        if (collider != null)
        {
            collider.enabled = !noclipEnabled;
        }
    
        if (noclipEnabled)
        {
            gameObject.layer = LayerMask.NameToLayer("NoClip");
            Debug.Log("noclip ON");
        }
        else
        {
            gameObject.layer = LayerMask.NameToLayer("Default");
            Debug.Log("noclip OFF");
        }

    }
    public void SetEquippedItem(ItemSO item)
    {
        
        switch (item.itemType)
        {
            case ItemSO.ItemType.Consumable :
                shootScript.enabled = false;
                throwScript.enabled = false;
                break;
            case ItemSO.ItemType.Equipable :
                shootScript.enabled = false;
                throwScript.enabled = false;
                break;
            case ItemSO.ItemType.Throwable :
                shootScript.enabled = false;
                throwScript.enabled = true;
                break;
            case ItemSO.ItemType.Shootable :
                shootScript.enabled = true;
                throwScript.enabled = false;
                break;
            default :
                Debug.Log("Unknown Item");
                shootScript.enabled = false;
                break;

        }
    }
    public void Die()
    {
        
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

