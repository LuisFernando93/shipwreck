using UnityEngine;

public class PlayerClimb : MonoBehaviour
{
    public LayerMask climbableMask;
    [SerializeField] private float detectionClimbDistance = 0.6f;
    [SerializeField] private float climbSpeed = 3f;
    [SerializeField] private float horizontalClimbSpeed = 1f;
    [SerializeField] private float stickToWallForce = 5f;

    private CharacterController controller;
    public bool isClimbing {  get; private set; } = false;
    private Vector3 wallNormal, wallRight;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {

        if (IsClimbableWall()) isClimbing = true;
        if (!IsClimbableWall()) isClimbing = false;
    }

    private bool IsClimbableWall()
    {
        bool wallDetected;
        RaycastHit hit;
        wallDetected = Physics.Raycast(transform.position, transform.forward, out hit, detectionClimbDistance, climbableMask);
        if (wallDetected) 
        {
            wallNormal = hit.normal;
            wallRight = -Vector3.Cross(Vector3.up, wallNormal).normalized;
        }
        return wallDetected;
    }

    public void ClimbMovement( Vector2 moveInput)
    {
        // Move o jogador para cima ou para baixo
        Vector3 climbVelocity = (Vector3.up * moveInput.y * climbSpeed) + (wallRight * moveInput.x * horizontalClimbSpeed);

        // Empurra o jogador contra a parede para ele não se afastar
        // O -wallNormal é a direção oposta à face da parede (para dentro dela)
        Vector3 stickVelocity = -wallNormal * stickToWallForce;

        // Aplica os dois movimentos
        controller.Move((climbVelocity + stickVelocity) * Time.deltaTime);
    }
}
