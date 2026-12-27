using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerFPSController : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public Transform weaponRoot;
    public LayerMask hitMask = ~0;

    [Header("Movement")]
    public float walkSpeed = 4.5f;
    public float gravity = -22f;
    public float jumpHeight = 1.1f;

    [Header("Look")]
    public float mouseSensitivity = 2.0f;
    public float touchSensitivity = 0.12f;
    public float maxLookAngle = 85f;

    [Header("Weapon")]
    public float fireRate = 0.12f;
    public float range = 180f;
    public int magazineSize = 30;
    public float reloadSeconds = 1.6f;
    public int Ammo { get; private set; }

    CharacterController controller;
    Vector3 velocity;
    float pitch;
    float nextShot;
    bool reloading;
    float moveX, moveY;
    float lookX, lookY;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        Ammo = magazineSize;
        if (!playerCamera) playerCamera = GetComponentInChildren<Camera>();
    }

    void Update()
    {
        ReadDesktopInput();
        Move();
        Look();
        if (Input.GetMouseButton(0)) Fire();
        if (Input.GetKeyDown(KeyCode.R)) Reload();
        if (Input.GetKeyDown(KeyCode.E)) Interact();
    }

    void ReadDesktopInput()
    {
        if (Application.isMobilePlatform) return;
        moveX = Input.GetAxisRaw("Horizontal");
        moveY = Input.GetAxisRaw("Vertical");
        lookX += Input.GetAxis("Mouse X") * mouseSensitivity;
        lookY -= Input.GetAxis("Mouse Y") * mouseSensitivity;
    }

    void Move()
    {
        Vector3 direction = transform.right * moveX + transform.forward * moveY;
        if (direction.sqrMagnitude > 1f) direction.Normalize();
        controller.Move(direction * walkSpeed * Time.deltaTime);
        if (controller.isGrounded && velocity.y < 0) velocity.y = -2f;
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void Look()
    {
        pitch = Mathf.Clamp(lookY, -maxLookAngle, maxLookAngle);
        transform.rotation = Quaternion.Euler(0, lookX, 0);
        if (playerCamera) playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
    }

    public void SetMoveInput(Vector2 value) { moveX = value.x; moveY = value.y; }
    public void AddLookInput(Vector2 delta)
    {
        lookX += delta.x * touchSensitivity;
        lookY -= delta.y * touchSensitivity;
    }
    public void FireButtonDown() { Fire(); }
    public void ReloadButton() { Reload(); }
    public void InteractButton() { Interact(); }
    public void JumpButton()
    {
        if (controller.isGrounded) velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    public void Fire()
    {
        if (reloading || Ammo <= 0 || Time.time < nextShot || !playerCamera) return;
        nextShot = Time.time + fireRate;
        Ammo--;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward,
            out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
        {
            hit.collider.GetComponentInParent<IDamageable>()?.TakeDamage(25f);
            DoorInteractable door = hit.collider.GetComponentInParent<DoorInteractable>();
            if (door) door.Open();
        }
    }

    public void Reload()
    {
        if (!reloading && Ammo < magazineSize) StartCoroutine(ReloadRoutine());
    }

    System.Collections.IEnumerator ReloadRoutine()
    {
        reloading = true;
        yield return new WaitForSeconds(reloadSeconds);
        Ammo = magazineSize;
        reloading = false;
    }

    public void Interact()
    {
        if (!playerCamera) return;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward,
            out RaycastHit hit, 3.2f, hitMask, QueryTriggerInteraction.Ignore))
            hit.collider.GetComponentInParent<DoorInteractable>()?.Toggle();
    }
}

public interface IDamageable { void TakeDamage(float amount); }
