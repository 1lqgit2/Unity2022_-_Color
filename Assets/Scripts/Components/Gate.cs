using ColorBlockOut.ScriptableObjects;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
//电子邮件puhalskijsemen@gmail.com
//源码网站 开vpn全局模式打开 http://web3incubators.com/
//电报https://t.me/gamecode999
//网页客服 http://web3incubators.com/kefu.html
public class Gate : MonoBehaviour
{
    [Header("Gate Settings")]
    public int gateLength = 1;
    [SerializeField] private ColorConfigSO colorConfig;
    public int colorId;
    public ColorBlockRotate colorBlockRotate;
    public SpriteRenderer mainSprite;
    public SpriteRenderer shadowSprite;
    private BoxCollider2D boxCollider;
    public Transform centerPoint;

    // Thêm các biến để lưu điểm biên
    private Vector2 leftBoundary;
    private Vector2 rightBoundary;
    private Vector2 topBoundary;
    private Vector2 bottomBoundary;

    [Header("Debug Settings")]
    [SerializeField] private bool showDebugRays = true;
    [SerializeField] private Color rayColorVertical = Color.red;
    [SerializeField] private Color rayColorHorizontal = Color.blue;
    [SerializeField] private float rayThickness = 2f;
    [SerializeField] private float raycastLengthOffset = 0.5f;
    [SerializeField] private bool showBoundaries = true; // Thêm option để bật/tắt hiển thị điểm biên
    [SerializeField] private float boundaryPointSize = 0.2f; // Kích thước điểm biên
    [SerializeField] private float epsilonGate = 0.2f;
    void Awake()
    {
        centerPoint = transform.Find("Center");
        if (centerPoint == null)
        {
            Debug.LogError($"Gate {gameObject.name} is missing Center object!");
        }
        CalculateBoundaries();
    }

    void Start()
    {

    }

    void Update()
    {

    }

    public void SetColor(ColorConfigSO colorConfig)
    {
        var config = colorConfig.GetConfigForColorId(colorId);
        if (config != null)
        {
            mainSprite.material = config.material;
            shadowSprite.material = config.shadowMaterial;
        }
    }

    public Vector2 GetRaycastDirection()
    {
        // Gate bắn raycast theo hướng tương ứng với rotation
        Vector3 localDirection = Vector3.zero;

        switch (colorBlockRotate)
        {
            case ColorBlockRotate.None:
                localDirection = Vector3.down;  // Gate hướng xuống
                break;
            case ColorBlockRotate.Rotate90:
                localDirection = Vector3.right; // Gate hướng phải
                break;
            case ColorBlockRotate.Rotate180:
                localDirection = Vector3.up;    // Gate hướng lên
                break;
            case ColorBlockRotate.Rotate270:
                localDirection = Vector3.left;  // Gate hướng trái
                break;
        }

        // Áp dụng rotation của gate vào hướng
        Vector3 worldDirection = transform.rotation * localDirection;

        // Chuyển về Vector2 vì chúng ta làm việc trong 2D
        return new Vector2(worldDirection.x, worldDirection.y).normalized;
    }

    // Thêm phương thức mới để lấy hướng nuốt
    public Vector2 GetAbsorptionDirection()
    {
        // Hướng nuốt cùng với hướng của gate
        Vector3 localDirection = Vector3.zero;

        switch (colorBlockRotate)
        {
            case ColorBlockRotate.None:
                localDirection = Vector3.down;   // Gate hướng xuống, nuốt xuống
                break;
            case ColorBlockRotate.Rotate90:
                localDirection = Vector3.right;  // Gate hướng phải, nuốt phải
                break;
            case ColorBlockRotate.Rotate180:
                localDirection = Vector3.up;     // Gate hướng lên, nuốt lên
                break;
            case ColorBlockRotate.Rotate270:
                localDirection = Vector3.left;   // Gate hướng trái, nuốt trái
                break;
        }

        return localDirection;
    }

    private bool IsVerticalGate()
    {
        return colorBlockRotate == ColorBlockRotate.None || colorBlockRotate == ColorBlockRotate.Rotate180;
    }

    // Lấy vùng bao tổng hợp của tất cả BoxCollider2D con
    private Bounds GetCombinedChildCollidersBounds()
    {
        var colliders = GetComponentsInChildren<BoxCollider2D>();
        if (colliders.Length == 0) return new Bounds(transform.position, Vector3.zero);
        Bounds combined = colliders[0].bounds;
        for (int i = 1; i < colliders.Length; i++)
        {
            combined.Encapsulate(colliders[i].bounds);
        }
        return combined;
    }


    // Tính toán các điểm biên dựa vào center point và hướng
    private void CalculateBoundaries()
    {
        Vector2 center = centerPoint.position;
        float halfLength = gateLength / 2f;

        switch (colorBlockRotate)
        {
            case ColorBlockRotate.None: // Gate hướng xuống
                leftBoundary = center + Vector2.left * halfLength;
                rightBoundary = center + Vector2.right * halfLength;
                break;
            case ColorBlockRotate.Rotate90: // Gate hướng phải
                topBoundary = center + Vector2.up * halfLength;
                bottomBoundary = center + Vector2.down * halfLength;
                break;
            case ColorBlockRotate.Rotate180: // Gate hướng lên
                leftBoundary = center + Vector2.left * halfLength;
                rightBoundary = center + Vector2.right * halfLength;
                break;
            case ColorBlockRotate.Rotate270: // Gate hướng trái
                topBoundary = center + Vector2.up * halfLength;
                bottomBoundary = center + Vector2.down * halfLength;
                break;
        }
    }

    // Kiểm tra xem một điểm có nằm giữa hai điểm biên không
    public bool IsPositionBetweenBoundaries(Vector2 position)
    {
        switch (colorBlockRotate)
        {
            case ColorBlockRotate.None: // Gate hướng xuống
            case ColorBlockRotate.Rotate180: // Gate hướng lên
                return position.x >= leftBoundary.x && position.x <= rightBoundary.x;
            case ColorBlockRotate.Rotate90: // Gate hướng phải
            case ColorBlockRotate.Rotate270: // Gate hướng trái
                return position.y >= bottomBoundary.y && position.y <= topBoundary.y;
            default:
                return false;
        }
    }

    // Kiểm tra kích thước block có phù hợp với hướng của gate không
    public bool IsBlockSizeValid(Block block)
    {
        bool isVerticalGate = colorBlockRotate == ColorBlockRotate.Rotate90
         || colorBlockRotate == ColorBlockRotate.Rotate270;

        if (isVerticalGate)
        {
            // Gate dọc (top-down) chỉ chấp nhận block có width phù hợp với gateLength
            return block.height <= gateLength;
        }
        else
        {
            // Gate ngang (left-right) chỉ chấp nhận block có height phù hợp với gateLength
            return block.width <= gateLength;
        }
    }

    // Thêm property để truy cập centerPoint

    public bool IsBlockNearGate(Block block)
    {
        if (block == null || centerPoint == null) return false;

        float epsilon = 0.3f; // Độ sai số cho phép
        // Lấy các điểm center của block
        Vector3 blockCenterTop = block.CenterTopPoint.position;
        Vector3 blockCenterBottom = block.CenterBottomPoint.position;
        Vector3 blockCenterLeft = block.CenterLeftPoint.position;
        Vector3 blockCenterRight = block.CenterRightPoint.position;
        Vector3 blockCenter = block.centerPoint.position;

        // Lấy vị trí center của gate
        Vector3 gateCenter = centerPoint.position;

        // Kiểm tra dựa trên hướng của gate
        switch (colorBlockRotate)
        {
            case ColorBlockRotate.None: // Gate hướng xuống
                // Kiểm tra y của gate center và block bottom center
                bool isYAligned = Mathf.Abs(gateCenter.y - blockCenterBottom.y) < epsilon;
                isYAligned = Vector2.Distance(gateCenter, blockCenterBottom) < epsilon;
                // Kiểm tra x của block center có nằm giữa leftBoundary và rightBoundary
                bool isXInRange = blockCenterBottom.x >= leftBoundary.x + epsilonGate
                && blockCenterBottom.x <= rightBoundary.x - epsilonGate;
                Debug.Log(blockCenterBottom.x + " " + leftBoundary.x + " " + rightBoundary.x + " Distance "
                + Vector2.Distance(gateCenter, blockCenterBottom));
                Debug.Log(gateCenter + " " + blockCenterBottom);
                return isYAligned && isXInRange;

            case ColorBlockRotate.Rotate180: // Gate hướng lên
                // Kiểm tra y của gate center và block top center
                isYAligned = Mathf.Abs(gateCenter.y - blockCenterTop.y) < epsilon;
                isYAligned = Vector2.Distance(gateCenter, blockCenterTop) < epsilon;
                // Kiểm tra x của block center có nằm giữa leftBoundary và rightBoundary
                isXInRange = blockCenterTop.x >= leftBoundary.x + epsilonGate
                 && blockCenterTop.x <= rightBoundary.x - epsilonGate;
                Debug.Log(blockCenterBottom.x + " " + leftBoundary.x + " " + rightBoundary.x);
                return isYAligned && isXInRange;

            case ColorBlockRotate.Rotate90: // Gate hướng phải
                // Kiểm tra x của gate center và block right center
                bool isXAligned = Mathf.Abs(gateCenter.x - blockCenterRight.x) < epsilon;
                isXAligned = Vector2.Distance(gateCenter, blockCenterRight) < epsilon;
                // Kiểm tra y của block center có nằm giữa topBoundary và bottomBoundary
                bool isYInRange = blockCenterRight.y <= topBoundary.y + epsilonGate
                && blockCenterRight.y >= bottomBoundary.y - epsilonGate;
                return isXAligned && isYInRange;

            case ColorBlockRotate.Rotate270: // Gate hướng trái
                // Kiểm tra x của gate center và block left center
                isXAligned = Mathf.Abs(gateCenter.x - blockCenterLeft.x) < epsilon;
                isXAligned = Vector2.Distance(gateCenter, blockCenterLeft) < epsilon;
                // Kiểm tra y của block center có nằm giữa topBoundary và bottomBoundary
                isYInRange = blockCenterLeft.y <= topBoundary.y + epsilonGate
                && blockCenterLeft.y >= bottomBoundary.y - epsilonGate;
                Debug.Log(gateCenter + " " + blockCenterBottom);
                return isXAligned && isYInRange;

            default:
                return false;
        }
    }

    void OnDrawGizmos()
    {
        if (!showBoundaries) return;

        // Tính toán lại điểm biên trong OnDrawGizmos để đảm bảo luôn cập nhật
        CalculateBoundaries();

        // Vẽ điểm biên
        Gizmos.color = Color.red;

        switch (colorBlockRotate)
        {
            case ColorBlockRotate.None: // Gate hướng xuống
            case ColorBlockRotate.Rotate180: // Gate hướng lên
                Gizmos.DrawSphere(leftBoundary + Vector2.right * epsilonGate, boundaryPointSize);
                Gizmos.DrawSphere(rightBoundary + Vector2.left * epsilonGate, boundaryPointSize);
                // Vẽ đường nối giữa hai điểm biên
                Gizmos.DrawLine(leftBoundary, rightBoundary);
                break;
            case ColorBlockRotate.Rotate90: // Gate hướng phải
            case ColorBlockRotate.Rotate270: // Gate hướng trái
                Gizmos.DrawSphere(topBoundary + Vector2.down * epsilonGate, boundaryPointSize);
                Gizmos.DrawSphere(bottomBoundary + Vector2.up * epsilonGate, boundaryPointSize);
                // Vẽ đường nối giữa hai điểm biên
                Gizmos.DrawLine(topBoundary, bottomBoundary);
                break;
        }

        // Vẽ center point
        if (centerPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(centerPoint.position, boundaryPointSize * 0.5f);
        }

        // Vẽ hướng của gate
        Gizmos.color = Color.blue;
        Vector2 direction = GetRaycastDirection();
        Gizmos.DrawRay(centerPoint.position, direction * 1f);
    }

}