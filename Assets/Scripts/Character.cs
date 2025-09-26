using UnityEngine;

public class Character : MonoBehaviour
{
    public float velo = 2;
    public float rotVelo = 10;
    bool atirando;
    float movX;
    float movZ;
    Rigidbody rigib;
    Animator anima;

    void Start()
    {
        rigib = GetComponent<Rigidbody>();
        anima = GetComponent<Animator>();
    }

    void Update()
    {
        movX = Input.GetAxis("Horizontal");
        movZ = Input.GetAxis("Vertical");
        atirando = Input.GetKey(KeyCode.Space);

        anima.SetBool("Atirando", atirando);

    }

    void FixedUpdate()
    {
        Vector3 move = new Vector3(movX, 0, movZ);

        if (move.magnitude > 1)
        {
            move = move.normalized;
        }

        Vector3 moveVelo = move * velo * Time.deltaTime;

        rigib.MovePosition(transform.position + moveVelo);

        anima.SetFloat("Velo", (move * velo).magnitude);

        if (move.magnitude > 0)
        {
            Quaternion rotation = Quaternion.LookRotation(move);
            rigib.rotation = Quaternion.Slerp(rigib.rotation, rotation, rotVelo * Time.deltaTime);
            //rigib.rotation = rotat;
        }
    }
}
