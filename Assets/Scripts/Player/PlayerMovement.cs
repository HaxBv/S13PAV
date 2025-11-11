using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private bool isGrounded;

    public Transform FeetReference;

    public float DetectSize = 0.1f;
    public float Distance = 0.1F;


    void Start()
    {
        
    }

    void Update()
    {
        isGrounded = CheckIfGrounded();
    }

    public bool CheckIfGrounded()
    {
        Vector2 size = new Vector2(DetectSize, DetectSize);
        RaycastHit2D[] hitInfos = Physics2D.BoxCastAll(FeetReference.transform.position, size, 10, Vector2.down,Distance);

        foreach ( var coll in hitInfos )
        {
            GameObject go = coll.collider.gameObject;
            if(go.tag == "Ground")
            {
                print(go.name);
                return true;
            }
                

        }

        return false;
        /*GameObject coll = hitInfo.collider.gameObject;

        print(coll.name);

        if (coll.tag == "Ground")
            return true;

        return false;*/

    }

    public bool IsGrounded => isGrounded;
}
