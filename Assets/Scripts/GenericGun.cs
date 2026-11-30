
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class GenericGun : MonoBehaviour
{
    [Header("Weapon")]
    [Min(1f / 60f)]
    public float fireRate = 0.1f;
    [Header("Firing")]
    public UnityEvent onFire;
    public Transform firePoint;
    public GameObject bullet;
    public Camera cam;
    public Canvas canvas;
    public RectTransform mira;
    public LayerMask capas;
    public float distancia = 100;
    [Header("Animation")]
    public float positionRecover;
    public float rotationRecover;
    public Vector3 knockbackPosition;
    public Vector3 knockbackRotation;

    Vector3 originalPosition;
    Quaternion originalRotation;
    float nextFireTime;

    private void Start()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
    }

    void Update()
    {
        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            originalPosition,
            positionRecover * Time.deltaTime
        );

        transform.localRotation = Quaternion.Lerp(
            transform.localRotation,
            originalRotation,
            rotationRecover * Time.deltaTime
        );

        ActualizarMira();

        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            Fire();
        }
    }

    void ActualizarMira()
    {
        if (firePoint == null || cam == null || canvas == null || mira == null)
            return;

        RaycastHit hit;

        Vector3 posicion = firePoint.position + firePoint.forward * distancia;

        if (Physics.Raycast(firePoint.position, firePoint.forward, out hit, distancia, capas))
        {
            posicion = hit.point;
        }

        Vector3 posicionPantalla = cam.WorldToScreenPoint(posicion);

        if (posicionPantalla.z <= 0)
        {
            mira.gameObject.SetActive(false);
            return;
        }

        mira.gameObject.SetActive(true);

        RectTransform padre = mira.parent as RectTransform;

        if (padre == null)
            return;

        Camera camUI = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        Vector2 posicionLocal;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            padre,
            posicionPantalla,
            camUI,
            out posicionLocal))
        {
            mira.anchoredPosition = posicionLocal;
        }
    }

    public void Fire()
    {
        if (Time.time < nextFireTime)
            return;

        if (firePoint == null || bullet == null)
            return;

        nextFireTime = Time.time + fireRate;

        Destroy(Instantiate(bullet, firePoint.position, firePoint.rotation), 10);

        onFire.Invoke();

        StartCoroutine(Knockback_Corutine());
    }

    IEnumerator Knockback_Corutine()
    {
        yield return null;

        transform.localPosition -= new Vector3(
            Random.Range(-knockbackPosition.x, knockbackPosition.x),
            Random.Range(0, knockbackPosition.y),
            Random.Range(-knockbackPosition.z, -knockbackPosition.z * 0.5f)
        );

        transform.localEulerAngles -= new Vector3(
            Random.Range(knockbackRotation.x * 0.5f, knockbackRotation.x),
            Random.Range(-knockbackRotation.y, knockbackRotation.y),
            Random.Range(-knockbackRotation.z, knockbackRotation.z)
        );
    }
}
