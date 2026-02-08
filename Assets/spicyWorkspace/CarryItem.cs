using System.Collections;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering;
using static VaseMaterialManager;

[DefaultExecutionOrder(-1)]

public class CarryItem : MonoBehaviour
{   
    [Header("Item Stats")]
    public float wetMeterCounter = 0;
    private float health = 1;
    [SerializeField] public int points = 10;

    public bool upperLevel = false;
    public bool isDelivered = false;

    public float Health
    {
        get {  return health; }
        private set 
        {
            if (value != health)
            {
                health = value;
                if (health <= 0 && !isDelivered)
                {
                    BreakObject();
                }
            }
        }
    }

    [Header("Item States")]
    [SerializeField] public GameObject intactObject;
    [SerializeField] public GameObject brokenObject;
    [SerializeField] public Outline outline ;
    public bool isBroken = false;
    public bool isHeld = false;

    [Header("Layers")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;

    public BoxCollider itemCollider;
    public Rigidbody rb;

    private Material mainMat;
    public Color color;
    public Pattern pattern;

    [SerializeField] private Renderer vaseRenderer;
    [SerializeField] private Renderer[] fragmentRenderers;

    private void Awake()
    {
        intactObject.SetActive(true);
        brokenObject.SetActive(false);
        outline.enabled = false;

        mainMat = new Material(vaseRenderer.sharedMaterial);
        vaseRenderer.material = mainMat;

        foreach (Renderer r in fragmentRenderers)
        {
            r.material = mainMat;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(isHeld)
        {
            wetMeterCounter += Time.deltaTime;
        }
        else if (!isHeld && health > 0)
        {
            wetMeterCounter -= Time.deltaTime/2;
            if(wetMeterCounter < 0)
            {
                wetMeterCounter = 0;
            }
        }
        mainMat.SetFloat("_Wetness", wetMeterCounter/30);
  

        if (health <= 0)
        {
            isBroken = true;
        }

    }

    private void BreakObject()
    {   
        intactObject.SetActive(false);
        brokenObject.SetActive(true);

        isBroken = true;
        rb.isKinematic = false;
        itemCollider.enabled = false;
        rb.constraints = RigidbodyConstraints.FreezePosition;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.useGravity = false;
        
        if(GameFlowManager.Instance != null)
        {
            GameFlowManager.Instance.UnregisterItem(this);
        }
        wetMeterCounter = 0;
        //throw parts in random directions
        foreach (Transform fragment in brokenObject.transform)
        {
            Rigidbody fragmentRb = fragment.GetComponent<Rigidbody>();
            if (fragmentRb != null)
            {
                Vector3 randomDirection = new Vector3(Random.Range(-0.8f, 0.2f), Random.Range(-0.8f, -0.5f), Random.Range(-0.2f, 0.2f)).normalized;
                float randomForce = Random.Range(0.5f, 1f);
                fragmentRb.AddForce(randomDirection * randomForce, ForceMode.Impulse);
            }
        }

        AudioManager.Instance.PlayAt(AudioEvents.Instance.environment_shatterVase, transform.position);
    }

    void OnCollisionEnter(Collision collider)
    {      
        //floor 16
        if(((1 << collider.gameObject.layer) & groundLayer.value) != 0)
        {
            Health -= 1;
        }

        // wall 15
        if(((1 << collider.gameObject.layer) & wallLayer.value) != 0)
        {
            float linearSpeed = collider.relativeVelocity.magnitude;
            if (linearSpeed > 2f)
            {
                Health -= 1;
            }
        }
    }

    public void OutlineOn()
    {
        outline.enabled = true;
    }

    public void OutlineOff()
    {
        outline.enabled = false;
    }

    public void Hold(Transform parent)
    {
        isHeld = true;

        rb.isKinematic = true;

        transform.parent = parent;

        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

    }

    public void Drop()
    {
        if (!isHeld) return;
        isHeld = false;
        Vector3 playerForward = PickUpController.Instance.transform.forward;
        transform.parent = null;

        rb.isKinematic = false;
        rb.linearVelocity += playerForward * 5f;
    }

    public void Place(Vector3 position)
    {
        if (!isHeld) return;
        isHeld = false;

        transform.parent = null;

        transform.position = position;
        transform.rotation = Quaternion.Euler(0,0,0);

        rb.isKinematic = false;
        
    }

    public void ApplyPatternAndColor(Pattern pattern, Color color)
    {
        this.pattern = pattern;
        this.color = color;

        ApplyPattern(mainMat, pattern);
        ApplyColor(mainMat, color);
    }

    void ApplyPattern(Material mat, Pattern pattern)
    {
        mat.DisableKeyword("_PATTERN_ZIGZAG");
        mat.DisableKeyword("_PATTERN_SPIRAL");
        mat.DisableKeyword("_PATTERN_STARS");
        mat.DisableKeyword("_PATTERN_STRIPES");

        mat.EnableKeyword("_PATTERN_" + pattern.ToString().ToUpper());
    }

    void ApplyColor(Material mat, Color color)
    {
        mat.SetColor("_Tint", color);
    }
}
