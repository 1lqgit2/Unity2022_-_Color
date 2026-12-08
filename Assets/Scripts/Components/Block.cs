using UnityEngine;
using ColorBlockOut.ScriptableObjects;
using System.Collections.Generic;
using DG.Tweening;

[RequireComponent(typeof(Rigidbody2D))]
public class Block : MonoBehaviour
{
    public BlockGroupName name;

    public ColorBlockRotate colorBlockRotate;

    public int colorId;
    public BlockGroupMoveType moveType;
    public SpriteRenderer mainSprite;
    public SpriteRenderer shadowSprite;
    private GameObject horizontalArrow;
    private GameObject verticalArrow;
    [SerializeField] private GameObject draggingObj;

    private BoxCollider2D boxCollider;
    private Rigidbody2D rb;
    public Transform centerPoint;

    [Header("Debug Settings")]
    [SerializeField] private bool showCenterPoint = true;
    [SerializeField] private bool showSidePoints = true;
    [SerializeField] private float centerPointSize = 0.2f;
    [SerializeField] private float sidePointSize = 0.15f;

    [SerializeField] public int width;
    [SerializeField] public int height;
    // public List<Plane> snappedPlanes = new List<Plane>();

    // Trạng thái của block
    public bool isMoving;
    public bool isAbsorbing;

    // Thêm các điểm center cho mỗi cạnh
    private Transform centerLeftPoint;
    private Transform centerTopPoint;
    private Transform centerRightPoint;
    private Transform centerBottomPoint;

    private const float RAY_DISTANCE = 0.25f;
    private const string GATE_TAG = "Gate";
    private const int GATE_LAYER = 12; // Assuming Gate layer is 8, adjust if different

    private Vector3 lastSnapPosition;
    private bool isMovingToGate = false;
    private float collisionCheckInterval = 0.1f; 
    private float lastCollisionCheckTime;

    
    public Vector3 LastSnapPosition => lastSnapPosition;

    void Awake()
    {
        gameObject.tag = "Block";
       
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }
        rb.bodyType = RigidbodyType2D.Static;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

     
        centerPoint = transform.Find("Center");
        if (centerPoint == null)
        {
            Debug.LogError($"Block {gameObject.name} is missing Center object!");
        }

       
        InitializeSidePoints();

     
        ConfigureSpriteRenderers();
    }

    private void ConfigureSpriteRenderers()
    {
       
        SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer renderer in renderers)
        {
            renderer.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
        }
    }

    private void InitializeSidePoints()
    {
      
        centerLeftPoint = CreateSidePoint("CenterLeft");
        centerTopPoint = CreateSidePoint("CenterTop");
        centerRightPoint = CreateSidePoint("CenterRight");
        centerBottomPoint = CreateSidePoint("CenterBottom");

       
        UpdateSidePointsPosition();
    }

    private Transform CreateSidePoint(string name)
    {
        GameObject point = new GameObject(name);
        point.transform.SetParent(transform);
        point.transform.localPosition = Vector3.zero;
        return point.transform;
    }

    public void UpdateSidePointsPosition()
    {
        if (centerLeftPoint == null || centerTopPoint == null ||
            centerRightPoint == null || centerBottomPoint == null) return;

       
        float halfWidth = width * 0.5f;
        float halfHeight = height * 0.5f;

    
        Vector3 leftDir = Vector3.left; 
        Vector3 rightDir = Vector3.right; 
        Vector3 upDir = Vector3.up;
        Vector3 downDir = Vector3.down; 

      
        centerLeftPoint.position = centerPoint.position + leftDir * halfWidth;
        centerRightPoint.position = centerPoint.position + rightDir * halfWidth;
        centerTopPoint.position = centerPoint.position + upDir * halfHeight;
        centerBottomPoint.position = centerPoint.position + downDir * halfHeight;

    }

  
    public Transform CenterLeftPoint => centerLeftPoint;
    public Transform CenterTopPoint => centerTopPoint;
    public Transform CenterRightPoint => centerRightPoint;
    public Transform CenterBottomPoint => centerBottomPoint;

    public void SetLastSnapPosition(Vector3 position)
    {
        lastSnapPosition = position;
    }

    public void StartMovingToGate()
    {
        isMovingToGate = true;
        lastCollisionCheckTime = Time.time;
    }

    public void StopMovingToGate()
    {
        isMovingToGate = false;
    }

    private void Update()
    {
        if (isMovingToGate && Time.time - lastCollisionCheckTime >= collisionCheckInterval)
        {
            CheckForCollisions();
            lastCollisionCheckTime = Time.time;
        }
    }

    private void CheckForCollisions()
    {
       
        Collider2D[] myColliders = GetComponents<Collider2D>();
        foreach (Collider2D myCollider in myColliders)
        {
          
            List<Collider2D> results = new List<Collider2D>();

         
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(LayerMask.GetMask("Default")); 

            if (Physics2D.OverlapCollider(myCollider, filter, results) > 0)
            {
                foreach (Collider2D otherCollider in results)
                {
                    if (otherCollider.gameObject != gameObject && otherCollider.CompareTag("Block"))
                    {
                        Debug.Log("Collision detected with Block " + otherCollider.gameObject.name);
                        HandleCollision();
                        return;
                    }
                }
            }
        }
    }

    private void HandleCollision()
    {
       
        StopMovingToGate();

      
        DOTween.Kill(transform);

       
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.bodyType = RigidbodyType2D.Static;
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

       
        Sequence returnSequence = DOTween.Sequence();

        returnSequence.Append(transform.DOScale(0.95f, 0.1f).SetEase(Ease.OutQuad));

      
        returnSequence.Append(transform.DOMove(lastSnapPosition, 0.3f)
            .SetEase(Ease.OutBack, 1.5f)); 

     
        returnSequence.Append(transform.DOScale(1f, 0.1f).SetEase(Ease.OutQuad));

    
        returnSequence.OnComplete(() =>
        {
            
            transform.position = lastSnapPosition;

     
            StopMoving();
            StopAbsorbing();
        });

  
        if (GameManager.Instance.boardManager!= null)
        {
           GameManager.Instance.boardManager.OnBlockAbsorptionCancelled(this);
        }
    }

    public void SetArrow()
    {
        if (moveType != BlockGroupMoveType.None)
        {
            horizontalArrow = transform.Find("HorizontalArrow").gameObject;
            verticalArrow = transform.Find("VerticalArrow").gameObject;
        }

        if (moveType == BlockGroupMoveType.Horizontal)
        {
            horizontalArrow.SetActive(true);
            verticalArrow.SetActive(false);
        }
        else if (moveType == BlockGroupMoveType.Vertical)
        {
            horizontalArrow.SetActive(false);
            verticalArrow.SetActive(true);
        }

     
        if (colorBlockRotate == ColorBlockRotate.Rotate90 || colorBlockRotate == ColorBlockRotate.Rotate270)
        {
            if (moveType == BlockGroupMoveType.Horizontal)
            {
                moveType = BlockGroupMoveType.Vertical;
            }
            else if (moveType == BlockGroupMoveType.Vertical)
            {
                moveType = BlockGroupMoveType.Horizontal;
            }
        }
    }
    public void SetColor(int colorID, ColorConfigSO colorConfig)
    {
        var config = colorConfig.GetConfigForColorId(colorID);
        if (config != null)
        {
            mainSprite.material = config.material;
            shadowSprite.material = config.shadowMaterial;
        }
    }

 
    public void StartMoving()
    {
        isMoving = true;
    }

  
    public void StopMoving()
    {
        isMoving = false;
    }

   
    public void StartAbsorbing()
    {
        isAbsorbing = true;
    }

  
    public void StopAbsorbing()
    {
        isAbsorbing = false;
    }

    private GateDirection ConvertToGateDirection(ColorBlockRotate rotate)
    {
        switch (rotate)
        {
            case ColorBlockRotate.None:
                return GateDirection.Bottom;
            case ColorBlockRotate.Rotate90:
                return GateDirection.Right;
            case ColorBlockRotate.Rotate180:
                return GateDirection.Top;
            case ColorBlockRotate.Rotate270:
                return GateDirection.Left;
            default:
                return GateDirection.Top;
        }
    }

    public bool CanBeAbsorbedByGate(Gate gate)
    {
        return CanBeAbsorbedByRaycast(gate);
    }

    public bool CanBeAbsorbedByRaycast(Gate gate)
    {
        bool hitCenter = false;
        bool hitUpper = false;
        bool hitLower = false;
        GateDirection gateDirection = ConvertToGateDirection(gate.colorBlockRotate);
        Vector2 rayDirection;
        Vector2 centerRayStart;
        Vector2 offsetDirection;
        float offsetDistance;
        //Debug.Log("CanBeAbsorbedByGate " + gateDirection);
        switch (gateDirection)
        {
            case GateDirection.Top:
                rayDirection = Vector2.up;
                centerRayStart = centerTopPoint.position;
                offsetDirection = Vector2.right;
                offsetDistance = width * 0.45f;
                break;
            case GateDirection.Bottom:
                rayDirection = Vector2.down;
                centerRayStart = centerBottomPoint.position;
                offsetDirection = Vector2.right;
                offsetDistance = width * 0.45f;
                break;
            case GateDirection.Right:
                rayDirection = Vector2.right;
                centerRayStart = centerRightPoint.position;
                offsetDirection = Vector2.up;
                offsetDistance = height * 0.45f;
                break;
            case GateDirection.Left:
                rayDirection = Vector2.left;
                centerRayStart = centerLeftPoint.position;
                offsetDirection = Vector2.up;
                offsetDistance = height * 0.45f;
                break;
            default:
                return false;
        }

        // Cast center ray
        RaycastHit2D centerHit = Physics2D.Raycast(centerRayStart, rayDirection,
         RAY_DISTANCE, GameManager.Instance.boardManager.gateLayer);
        if (centerHit.collider != null)
        {
            if (centerHit.collider.CompareTag(GATE_TAG))
            {
                Gate gateHit = centerHit.collider.transform.parent.GetComponent<Gate>();
                if (gateHit.colorId == colorId)
                {
                    hitCenter = true;
                }
                else
                    hitCenter = false;
            }
        }
        else
            hitCenter = false;

        //if (!IsValidGateHit(centerHit)) return false;

        // Cast left/upper offset ray
        Vector2 leftUpperStart = centerRayStart - offsetDirection * offsetDistance;
        RaycastHit2D leftUpperHit = Physics2D.Raycast(leftUpperStart, rayDirection, RAY_DISTANCE, GameManager.Instance.boardManager.gateLayer);
        if (leftUpperHit.collider != null)
        {
            if (leftUpperHit.collider.CompareTag(GATE_TAG))
            {
                Gate gateHit = leftUpperHit.collider.transform.parent.GetComponent<Gate>();
                if (gateHit.colorId == colorId)
                {
                    //Debug.Log("CanBeAbsorbedByRaycast " + leftUpperStart);
                    hitUpper = true;
                }
                else
                    hitUpper = false;
            }
        }
        else
            hitUpper = false;
        //if (!IsValidGateHit(leftUpperHit)) return false;

        // Cast right/lower offset ray
        Vector2 rightLowerStart = centerRayStart + offsetDirection * offsetDistance;
        RaycastHit2D rightLowerHit = Physics2D.Raycast(rightLowerStart, rayDirection, RAY_DISTANCE, 1 << GATE_LAYER);
        if (rightLowerHit.collider != null)
        {
            if (rightLowerHit.collider.CompareTag(GATE_TAG))
            {
                Gate gateHit = rightLowerHit.collider.transform.parent.GetComponent<Gate>();
                if (gateHit.colorId == colorId)
                {
                    //Debug.Log("CanBeAbsorbedByRaycast " + rightLowerStart);
                    hitLower = true;
                }
                else
                    hitLower = false;
            }
        }
        else
            hitLower = false;
        //if (!IsValidGateHit(rightLowerHit)) return false;

        return hitCenter && hitUpper && hitLower;
    }

    private bool IsValidGateHit(RaycastHit2D hit)
    {
        return hit.collider != null && hit.collider.CompareTag(GATE_TAG);
    }

    void OnDrawGizmos()
    {
        if (!showCenterPoint || centerPoint == null) return;

       
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(centerPoint.position, centerPointSize);

        if (!showSidePoints) return;

      
        if (centerLeftPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(centerLeftPoint.position, sidePointSize);
        
            Gizmos.DrawLine(centerPoint.position, centerLeftPoint.position);
        }

        if (centerTopPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(centerTopPoint.position, sidePointSize);
        
            Gizmos.DrawLine(centerPoint.position, centerTopPoint.position);
        }

        if (centerRightPoint != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(centerRightPoint.position, sidePointSize);
         
            Gizmos.DrawLine(centerPoint.position, centerRightPoint.position);
        }

        if (centerBottomPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(centerBottomPoint.position, sidePointSize);
            
            Gizmos.DrawLine(centerPoint.position, centerBottomPoint.position);
        }
    }

    public void ShowDragging(bool show)
    {
        if (draggingObj == null) return;
        if(show)
        {
            draggingObj.SetActive(true);
        }
        else
        {
            draggingObj.SetActive(false);
        }
    }
}

public enum GateDirection
{
    Top,
    Bottom,
    Left,
    Right
}