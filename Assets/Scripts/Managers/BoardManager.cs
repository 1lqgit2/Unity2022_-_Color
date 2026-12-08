using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ColorBlockOut.ScriptableObjects;
using System.Linq;
using DG.Tweening;
using ColorBlockOut.Components;
using Lofelt.NiceVibrations;
using System;

public class BoardManager : MonoBehaviour
{
    public BoardData levelData;
    public Transform boardParent;
    public Transform blocksParent;
    public Transform gatesParent;
    public Transform bricksParent;
    public Transform planesParent;
    [SerializeField] private ObjectFactory objectFactory;
    [SerializeField] private ColorConfigSO colorConfig;

    [Header("Board Generation Settings")]
    [SerializeField] private bool useNewBrickGeneration = false; // Toggle between old and new brick generation
    [SerializeField] private bool useSimpleBrickGeneration = false; // Toggle for simple brick generation (only TopSide bricks)

    [Header("Drag Settings")]
    [SerializeField] private float dragSpeed = 30f;
    [SerializeField] private float smoothTime = 0.05f;
    [SerializeField] private float dragVelocity = 20f;
    [SerializeField] private float snapThreshold = 0.5f;

    [Header("Gate Absorption Settings")]
    [SerializeField] private float gateDetectionRadius = 1.2f;
    [SerializeField] private float absorptionSpeed = 8f;
    [SerializeField] private float minBlockSizeForAbsorption = 0.8f;

    [Header("Gate Settings")]
    [SerializeField] private int gateLength = 1; 
    private Block currentDraggingBlock;
    private Vector2 dragOffset;
    private Camera mainCamera;
    private bool isDragging = false;
    private Vector2 currentVelocity;
    private Vector2[,] gridPositions; 
    private List<Plane> highlightedPlanes = new List<Plane>();
    public Dictionary<Vector2Int, Plane> planeMap = new Dictionary<Vector2Int, Plane>();
    public List<Plane> snappedPlanes = new List<Plane>();
    private List<Gate> gates = new List<Gate>();
    private Block currentBlock; 
    private List<Gate> gateList = new List<Gate>(); 
    public LayerMask gateLayer;
    public BlockBreakVfx blockBreakVfx;
    private int currentBlockCount;
    private Block targetDestroyBlock;
    void Awake()
    {
        Application.targetFrameRate = 60;
        mainCamera = Camera.main;
    }

    public void SetLevelData(BoardData levelData)
    {
        this.levelData = levelData;
    }

    public void GenerateLevel()
    {
        FixCameraSize();
        GenerateWallsAndGates();
        GenerateBlocks();
        InitializeGridPositions();
        gateList = new List<Gate>(gates);
        if (GameManager.Instance.GetCurrentLevel() == 1 && !PlayerPrefs.HasKey("Tutorial"))
        {
            GameManager.Instance.uiManager.uiTutorial.Show();
            StartCoroutine(DisableTutorial());
        }
    }

    IEnumerator DisableTutorial()
    {
        yield return new WaitForSeconds(5.0f);
        GameManager.Instance.uiManager.uiTutorial.Hide();
        PlayerPrefs.SetInt("Tutorial", 1);
    }

    void InitializeGridPositions()
    {
        int rows = levelData.map.arrays.Length;
        int cols = levelData.map.arrays[0].ints.Length;
        gridPositions = new Vector2[rows, cols];

       
        float offsetX = -(cols - 1) / 2f;
        float offsetY = (rows - 1) / 2f;

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
              
                if (levelData.map.arrays[y].ints[x] == 0)
                {
                    gridPositions[y, x] = new Vector2(x + offsetX, -y + offsetY);
                }
            }
        }
    }

    void GenerateWallsAndGates()
    {
        int rows = levelData.map.arrays.Length;
        int cols = levelData.map.arrays[0].ints.Length;

      
        float offsetX = -(cols - 1) / 2f;
        float offsetY = (rows - 1) / 2f;

       
        gates.Clear();

        for (int y = 0; y < rows; y++)
        {
            var row = levelData.map.arrays[y];
            cols = levelData.map.arrays[y].ints.Length;
            for (int x = 0; x < cols; x++)
            {
                int cell = row.ints[x];
              
                Vector2 position = new Vector2(x + offsetX, -y + offsetY);

                if (useSimpleBrickGeneration)
                {
                    if (cell == 0) 
                    {
                        GenerateSimpleBrick(x, y, cols, rows, position);
                    }
                }
                else
                {
                    if (cell == -1)
                    {
                        Brick.BrickType brickType = GetBrickType(x, y, cols, rows);
                        objectFactory.CreateBrick(brickType, position, bricksParent);
                    }
                }

            
                if (cell == 0)
                {
                    var planeGO = objectFactory.CreatePlane(position, planesParent);
                    var plane = planeGO.GetComponent<Plane>();
                    if (plane != null)
                    {
                        plane.gridIndex = new Vector2Int(x, y);
                        planeMap[new Vector2Int(x, y)] = plane;
                    }
                }
                else if (cell > 0)
                {
                    var gateData = levelData.colorGates[cell - 1];
                    var gateGO = objectFactory.CreateGate(gateData.name, gateData.colorBlockRotate, gateData.colorId, position, gatesParent);
                    var gate = gateGO.GetComponent<Gate>();
                    if (gate != null)
                    {
                       
                        gates.Add(gate);
                    }
                }
            }
        }
    }

    private void GenerateSimpleBrick(int x, int y, int cols, int rows, Vector2 position)
    {
       
        bool hasTopObstacle = y > 0 && (levelData.map.arrays[y - 1].ints[x] == -1 || levelData.map.arrays[y - 1].ints[x] > 0);
        bool hasBottomObstacle = y < rows - 1 && (levelData.map.arrays[y + 1].ints[x] == -1 || levelData.map.arrays[y + 1].ints[x] > 0);
        bool hasLeftObstacle = x > 0 && (levelData.map.arrays[y].ints[x - 1] == -1 || levelData.map.arrays[y].ints[x - 1] > 0);
        bool hasRightObstacle = x < cols - 1 && (levelData.map.arrays[y].ints[x + 1] == -1 || levelData.map.arrays[y].ints[x + 1] > 0);

      
        Vector2 topOffset = new Vector2(0, 1.0f);
        Vector2 bottomOffset = new Vector2(0, -1.0f);
        Vector2 leftOffset = new Vector2(-0.5f, 0);
        Vector2 rightOffset = new Vector2(0.5f, 0);

      
        Vector2 topLeftOffset = new Vector2(-0.5f, 0.5f);
        Vector2 topRightOffset = new Vector2(0.5f, 0.5f);
        Vector2 bottomLeftOffset = new Vector2(-0.5f, -0.55f);
        Vector2 bottomRightOffset = new Vector2(0.5f, -0.55f);

      
        float topLeftRotation = 0f;
        float topRightRotation = -90f;
        float bottomLeftRotation = -270f;
        float bottomRightRotation = 180f;

      
        if (hasTopObstacle && hasLeftObstacle)
        {
            objectFactory.CreateNewBrick(Brick.BrickType.TopLeftCorner, position + topLeftOffset, bricksParent, topLeftRotation);
        }
        if (hasTopObstacle && hasRightObstacle)
        {
            objectFactory.CreateNewBrick(Brick.BrickType.TopRightCorner, position + topRightOffset, bricksParent, topRightRotation);
        }
        if (hasBottomObstacle && hasLeftObstacle)
        {
            objectFactory.CreateNewBrick(Brick.BrickType.BottomLeftCorner, position + bottomLeftOffset, bricksParent, bottomLeftRotation);
        }
        if (hasBottomObstacle && hasRightObstacle)
        {
            objectFactory.CreateNewBrick(Brick.BrickType.BottomRightCorner, position + bottomRightOffset, bricksParent, bottomRightRotation);
        }

       
        if (hasTopObstacle)
        {
            objectFactory.CreateNewBrick(Brick.BrickType.TopSide, position + topOffset, bricksParent, 180);
        }
        if (hasBottomObstacle)
        {
            objectFactory.CreateNewBrick(Brick.BrickType.BottomSide, position + bottomOffset, bricksParent, 0);
        }
        if (hasLeftObstacle)
        {
            objectFactory.CreateNewBrick(Brick.BrickType.LeftSide, position + leftOffset, bricksParent, 90);
        }
        if (hasRightObstacle)
        {
            objectFactory.CreateNewBrick(Brick.BrickType.RightSide, position + rightOffset, bricksParent, -90);
        }
    }

    private Brick.BrickType GetBrickType(int x, int y, int cols, int rows)
    {
        // Original brick type determination
        if (x == 0 && y == 0)
            return Brick.BrickType.TopLeftCorner;

        if (x == cols - 1 && y == 0)
            return Brick.BrickType.TopRightCorner;

        if (x == 0 && y == rows - 1)
            return Brick.BrickType.BottomLeftCorner;

        if (x == cols - 1 && y == rows - 1)
            return Brick.BrickType.BottomRightCorner;

        if (y == 0)
            return Brick.BrickType.TopSide;

        if (x == cols - 1)
            return Brick.BrickType.RightSide;

        if (y == rows - 1)
            return Brick.BrickType.BottomSide;

        if (x == 0)
            return Brick.BrickType.LeftSide;

        Debug.LogError($"Invalid brick position at x={x}, y={y}");
        return Brick.BrickType.TopSide;
    }

    void GenerateBlocks()
    {
        int rows = levelData.objectMap.arrays.Length;
        int cols = levelData.objectMap.arrays[0].ints.Length;

       
        float offsetX = -(cols - 1) / 2f;
        float offsetY = (rows - 1) / 2f;

        for (int y = 0; y < rows; y++)
        {
            var row = levelData.objectMap.arrays[y];
            for (int x = 0; x < row.ints.Length; x++)
            {
                int cell = row.ints[x];
           
                Vector2 position = new Vector2(x + offsetX, -y + offsetY);

                if (cell > 0)
                {
                    var blockData = levelData.colorBlockGroups[cell - 1];
                    objectFactory.CreateBlock(blockData.name, blockData.colorBlockRotate,
                     blockData.colorBlockObject.moveType, blockData.colorId, position, blocksParent);
                    currentBlockCount++;
                }
            }
        }
    }

    void Update()
    {
        HandleBlockDrag();
    }

    void HandleBlockDrag()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);
            Block block = null;
            if (hit.collider != null)
            {
                block = hit.collider.GetComponent<Block>();
                targetDestroyBlock = block;
            }
            if (GameManager.Instance.currentState == GameState.InHammer)
            {
                if (block != null)
                {
                    DestroyOneBlock();
                }
            }
            else if (GameManager.Instance.currentState == GameState.InMagic)
            {
                if (block != null)
                {
                    DestroyBlocksWithSameColor();
                }
            }
            if (GameManager.Instance.currentState != GameState.Playing)
                return;
            if (hit.collider != null)
            {
                if (block != null)
                {
                    currentDraggingBlock = block;
                    currentBlock = block; 
                    dragOffset = (Vector2)block.transform.position - mousePosition;
                    isDragging = true;
                    currentDraggingBlock.ShowDragging(true);

                 
                    Rigidbody2D rb = block.GetComponent<Rigidbody2D>();
                    if (rb != null)
                    {
                        rb.bodyType = RigidbodyType2D.Dynamic;
                        rb.gravityScale = 0f;
                        rb.drag = 0f;
                        rb.angularDrag = 0f;
                        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
                        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
                        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
                    }
                }
            }
        }
        else if (Input.GetMouseButtonUp(0))
        {
            if (isDragging && currentDraggingBlock != null)
            {

               
                Vector2 snapPosition = FindNearestGridPosition(currentDraggingBlock.transform.position);

             
                currentDraggingBlock.transform.position = snapPosition;
                currentDraggingBlock.ShowDragging(false);
                Rigidbody2D rb = currentDraggingBlock.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.velocity = Vector2.zero;
                    rb.gravityScale = 0f;
                    rb.drag = 0.5f;
                    rb.angularDrag = 0.5f;
                    rb.bodyType = RigidbodyType2D.Static;
                }
              
                CheckGateAbsorption();
             
                ClearHighlightedPlanes();
                currentDraggingBlock = null;
                currentBlock = null;
                isDragging = false;
            }
        }

        if (isDragging && currentDraggingBlock != null)
        {
            Vector2 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector2 targetPosition = mousePosition + dragOffset;
            Vector2 currentPosition = currentDraggingBlock.transform.position;

          
            BlockGroupMoveType moveType = currentDraggingBlock.moveType;

           
            if (moveType == BlockGroupMoveType.Horizontal)
            {
                targetPosition.y = currentPosition.y;
            }
            else if (moveType == BlockGroupMoveType.Vertical)
            {
                targetPosition.x = currentPosition.x;
            }

           
            Vector2 newPosition = Vector2.SmoothDamp(
                currentPosition,
                targetPosition,
                ref currentVelocity,
                smoothTime,
                dragSpeed
            );

         
            Rigidbody2D rb = currentDraggingBlock.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 direction = (newPosition - currentPosition).normalized;
                rb.velocity = direction * dragVelocity;
                rb.MovePosition(newPosition);
            }

         
        }
    }

    private Vector2 FindNearestGridPosition(Vector2 currentPosition)
    {
        Vector2 nearestPosition = currentPosition;
        float minDistance = float.MaxValue;

   
        for (int y = 0; y < gridPositions.GetLength(0); y++)
        {
            for (int x = 0; x < gridPositions.GetLength(1); x++)
            {
            
                if (levelData.map.arrays[y].ints[x] == 0)
                {
                    float distance = Vector2.Distance(currentPosition, gridPositions[y, x]);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        nearestPosition = gridPositions[y, x];
                    }
                }
            }
        }

        return nearestPosition;
    }

    void FixCameraSize()
    {

        mainCamera.orthographicSize = 7.0f;
        //Debug.Log("levelData.map.arrays[0].ints.Length " + levelData.map.arrays[0].ints.Length);
        if (levelData.map.arrays[0].ints.Length >= 8)
        {
            mainCamera.orthographicSize = 8.0f;
        }
         if (levelData.map.arrays.Length >= 10)
        {
            mainCamera.orthographicSize = 8.5f;
        }
        if (levelData.map.arrays.Length >= 12)
        {
            mainCamera.orthographicSize = 9.0f;
        }
        if (levelData.map.arrays[0].ints.Length >= 9)
        {
            mainCamera.orthographicSize = 10.0f;
        }

        if (levelData.map.arrays[0].ints.Length >= 11)
        {
            mainCamera.orthographicSize = 11.0f;
        }

    }

    void OnDrawGizmos()
    {
      
        if (currentDraggingBlock != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(currentDraggingBlock.transform.position, gateDetectionRadius);
        }
    }

 
    private Vector2 RoundSnapPosition(Vector2 pos)
    {
        return new Vector2(Mathf.Round(pos.x * 100f) / 100f, Mathf.Round(pos.y * 100f) / 100f);
    }
    private void ClearHighlightedPlanes()
    {
        foreach (var plane in highlightedPlanes)
        {
            if (plane != null)
                plane.HideHighlight();
        }
        highlightedPlanes.Clear();
    }

    private Vector2Int ToGridKey(Vector2 pos)
    {
        return new Vector2Int(Mathf.RoundToInt(pos.x), Mathf.RoundToInt(pos.y));
    }

    private Vector2Int WorldToGridIndex(Vector2 worldPos, float offsetX, float offsetY)
    {
        int x = Mathf.RoundToInt(worldPos.x - offsetX);
        int y = Mathf.RoundToInt(-worldPos.y + offsetY);
        return new Vector2Int(x, y);
    }

    private void CheckGateAbsorption()
    {
        if (currentBlock == null || gateList == null || gateList.Count == 0) return;
        //Debug.Log("Checking gate absorption : " + gateList.Count);

      
        var matchingGates = gateList.Where(gate => gate != null && gate.colorId == currentBlock.colorId).ToList();
        //Debug.Log("COUNT MATCHING " + matchingGates.Count + " " + currentBlock.colorId);

        for (int i = 0; i < matchingGates.Count; i++)
        {
            Gate gate = matchingGates[i];
            //Debug.Log("COUNT MATCHING " + matchingGates[i].colorId);
            if (currentBlock.CanBeAbsorbedByGate(gate))
            {
                //Debug.Log("Block can be absorbed by gate " + gate.transform.position);
                StartCoroutine(AbsorbBlockToGate(currentBlock, gate));
                return;
            }
            else
            {
              
            }
        }
    }

    private Vector2 GetGateMouthSnapPosition(Block block, Gate gate)
    {
        Vector2 gateCenter = gate.centerPoint.position;
        Vector2 blockCenter = block.transform.position;
        float snapDistance = 1.0f; 

    
        bool isVerticalGate = gate.colorBlockRotate == ColorBlockRotate.Rotate90 ||
                            gate.colorBlockRotate == ColorBlockRotate.Rotate270;

        if (isVerticalGate)
        {
           
            float xOffset = gate.colorBlockRotate == ColorBlockRotate.Rotate90 ? snapDistance : -snapDistance;
            return new Vector2(gateCenter.x + xOffset, blockCenter.y);
        }
        else
        {
           
            float yOffset = gate.colorBlockRotate == ColorBlockRotate.None ? -snapDistance : snapDistance;
            return new Vector2(blockCenter.x, gateCenter.y + yOffset);
        }
    }

    private bool IsBlockInGateRange(Block block, Gate gate)
    {
        if (block.centerPoint == null || gate.centerPoint == null) return false;

      
        if (gate.IsPositionBetweenBoundaries(block.centerPoint.position))
        {
           
            return gate.IsBlockSizeValid(block);
        }

        return false;
    }

    private bool IsBlockSizeValidForGate(Block block, Gate gate)
    {
      
        return (block.width == 2 && block.height == 1) || (block.width == 1 && block.height == 2);
    }

    private IEnumerator AbsorbBlockToGate(Block block, Gate gate)
    {
        if (block.centerPoint == null || gate.centerPoint == null) yield break;

        Vector3 startPosition = block.transform.position;
        float absorptionDistance = 2.0f; 

    
        Vector2 absorptionDirection = gate.GetAbsorptionDirection();

      
        block.SetLastSnapPosition(block.transform.position);
        SoundManager.Instance.PlaySFX(SoundManager.Instance.blockBreak);
    
        gate.transform.DOScale(new Vector3(1.1f, 1.1f, 1.1f), 0.1f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                gate.transform.DOScale(Vector3.one, 0.1f)
                    .SetEase(Ease.InQuad);
            })
            .SetLoops(5, LoopType.Restart);

       
        block.StartMovingToGate();
        block.StartMoving();
        block.StartAbsorbing();
        if (VibrationManager.Instance.isShock == 1)
            StartCoroutine(PlayHaptic());
        block.transform
            .DOMove(startPosition + (Vector3)(absorptionDirection * absorptionDistance), 2f / absorptionSpeed)
            .SetEase(Ease.InOutQuad)
            .OnComplete(() =>
            {
              
                block.StopMovingToGate();
                if (blockBreakVfx != null)
                {
                    blockBreakVfx.PlayBreakEffect(block.colorId, gate.centerPoint.position, absorptionDirection);
                }
                Destroy(block.gameObject);
                currentBlockCount--;
                CheckGameWin();
            });

        yield return null;

    }

    IEnumerator PlayHaptic()
    {
        HapticPatterns.PlayPreset(HapticPatterns.PresetType.MediumImpact);
        yield return new WaitForSeconds(0.1f);
        HapticPatterns.PlayPreset(HapticPatterns.PresetType.MediumImpact);
        yield return new WaitForSeconds(0.1f);
        HapticPatterns.PlayPreset(HapticPatterns.PresetType.LightImpact);
        yield return new WaitForSeconds(0.1f);
        HapticPatterns.PlayPreset(HapticPatterns.PresetType.LightImpact);
        yield return new WaitForSeconds(0.1f);
        HapticPatterns.PlayPreset(HapticPatterns.PresetType.LightImpact);
    }

    public void OnBlockAbsorptionCancelled(Block block)
    {
       
        DOTween.Kill(block.transform);

      
        block.StopMoving();
        block.StopAbsorbing();

     
        Rigidbody2D rb = block.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.bodyType = RigidbodyType2D.Static;
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

    }

    public void CheckGameWin()
    {
        if (currentBlockCount == 0)
        {
            GameManager.Instance.GameWin();
        }
    }

    public void ClearBoard()
    {
     
        foreach (Transform child in blocksParent)
        {
            Destroy(child.gameObject);
        }

    
        foreach (Transform child in gatesParent)
        {
            Destroy(child.gameObject);
        }

      
        foreach (Transform child in bricksParent)
        {
            Destroy(child.gameObject);
        }

      
        foreach (Transform child in planesParent)
        {
            Destroy(child.gameObject);
        }

       
        gates.Clear();
        gateList.Clear();
        planeMap.Clear();
        snappedPlanes.Clear();
        highlightedPlanes.Clear();

    
        currentDraggingBlock = null;
        currentBlock = null;
        isDragging = false;
        currentVelocity = Vector2.zero;
        currentBlockCount = 0;

     
        if (gridPositions != null)
        {
            gridPositions = new Vector2[0, 0];
        }
    }
    public void DestroyOneBlock()
    {
        PropManager.Instance.UseProp(PropType.Hammer);
        SoundManager.Instance.PlaySFX(SoundManager.Instance.useHammer);
        Destroy(targetDestroyBlock.gameObject);
        targetDestroyBlock = null;
        currentBlockCount--;
        CheckGameWin();
        GameManager.Instance.uiManager.uiGame.OnCloseBoosterPanel();
    }

    public void DestroyBlocksWithSameColor()
    {
        if (targetDestroyBlock == null) return;
        PropManager.Instance.UseProp(PropType.Magic);
        SoundManager.Instance.PlaySFX(SoundManager.Instance.useHammer);
        int colorId = targetDestroyBlock.colorId;

       
        List<Block> blocksToDestroy = new List<Block>();

        foreach (Transform child in blocksParent)
        {
            Block block = child.GetComponent<Block>();
            if (block != null && block.colorId == colorId)
            {
                blocksToDestroy.Add(block);
            }
        }

        foreach (Block block in blocksToDestroy)
        {
            Destroy(block.gameObject);
            currentBlockCount--;
        }
        targetDestroyBlock = null;
        CheckGameWin();
        GameManager.Instance.uiManager.uiGame.OnCloseBoosterPanel();
    }
}