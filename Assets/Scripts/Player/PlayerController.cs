using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    public PlayerInputs InputManager;
  
    public PlayerMovement playerMovement;

    public static int x;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    void Start()
    {
        if(InputManager == null) InputManager = GetComponent<PlayerInputs>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        
    }
}
