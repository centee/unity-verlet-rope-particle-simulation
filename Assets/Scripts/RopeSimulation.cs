using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class RopeSimulation : MonoBehaviour
{
    [Header("绳索参数")]
    public int pointCount = 80;       // 质点数量
    public float ropeLength = 4f;     // 绳索总长度
    public float damping = 0.995f;    // 阻尼
    public int constraintIterations = 15;

    [Header("物理参数")]
    public Vector2 gravity = new Vector2(0, -9.81f);
    public float groundHeight = -2.2f;
    public bool useGround = true;

    [Header("固定端控制")]
    public Vector2 anchorStart = new Vector2(0, 2f);
    public float moveSpeed = 3f;

    [Header("外观")]
    public float ropeWidth = 0.035f;
    public Color ropeColor = Color.yellow;

    private Vector2[] positions;
    private Vector2[] previousPositions;

    private float segmentLength;
    private Vector2 anchorPosition;
    private Vector2 inputDirection;

    private LineRenderer line;

    void Start()
    {
        // 获取线条组件
        line = GetComponent<LineRenderer>();

        // 初始化绳索
        InitializeRope();

        // 设置绳索外观
        line.positionCount = pointCount;
        line.useWorldSpace = true;
        line.startWidth = ropeWidth;
        line.endWidth = ropeWidth;
        line.numCapVertices = 4;
        line.startColor = ropeColor;
        line.endColor = ropeColor;

        Shader shader = Shader.Find("Sprites/Default");

        if (shader == null)
        {
            shader = Shader.Find("Universal Render Pipeline/Unlit");
        }

        if (shader != null)
        {
            line.material = new Material(shader);
        }
    }

    // 初始化绳索质点
    void InitializeRope()
    {
        positions = new Vector2[pointCount];
        previousPositions = new Vector2[pointCount];

        segmentLength = ropeLength / (pointCount - 1);

        anchorPosition = anchorStart;

        for (int i = 0; i < pointCount; i++)
        {
            positions[i] = anchorPosition +
                Vector2.down * segmentLength * i;

            previousPositions[i] = positions[i];
        }
    }

    void Update()
    {
        // 获取 WASD 输入
        inputDirection = Vector2.zero;

        if (Input.GetKey(KeyCode.W))
            inputDirection.y += 1;

        if (Input.GetKey(KeyCode.S))
            inputDirection.y -= 1;

        if (Input.GetKey(KeyCode.A))
            inputDirection.x -= 1;

        if (Input.GetKey(KeyCode.D))
            inputDirection.x += 1;

        inputDirection = inputDirection.normalized;

        // 绘制绳索
        DrawRope();
    }

    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;

        // 移动绳索固定端
        anchorPosition += inputDirection * moveSpeed * dt;

        // 进行多次小步模拟，提高稳定性
        int subSteps = 4;
        float subDt = dt / subSteps;

        for (int s = 0; s < subSteps; s++)
        {
            SimulateRope(subDt);
        }
    }

    // 绳索物理模拟
    void SimulateRope(float dt)
    {
        // 固定第一个质点
        positions[0] = anchorPosition;

        // 计算每个质点的位置
        for (int i = 1; i < pointCount; i++)
        {
            Vector2 currentPosition = positions[i];

            Vector2 velocity =
                (positions[i] - previousPositions[i]) * damping;

            Vector2 acceleration = gravity * dt * dt;

            positions[i] += velocity + acceleration;

            previousPositions[i] = currentPosition;
        }

        // 约束相邻质点之间的距离
        for (int iteration = 0;
             iteration < constraintIterations;
             iteration++)
        {
            positions[0] = anchorPosition;

            for (int i = 0; i < pointCount - 1; i++)
            {
                Vector2 difference =
                    positions[i + 1] - positions[i];

                float distance = difference.magnitude;

                if (distance < 0.0001f)
                    continue;

                float error = distance - segmentLength;

                Vector2 correction =
                    difference / distance * error;

                if (i == 0)
                {
                    // 第一个点固定，只调整第二个点
                    positions[i + 1] -= correction;
                }
                else
                {
                    // 其他相邻点平均分担调整量
                    positions[i] += correction * 0.5f;
                    positions[i + 1] -= correction * 0.5f;
                }
            }

            // 防止固定端发生偏移
            positions[0] = anchorPosition;

            // 地面碰撞检测
            if (useGround)
            {
                for (int i = 1; i < pointCount; i++)
                {
                    if (positions[i].y < groundHeight)
                    {
                        positions[i].y = groundHeight;
                        previousPositions[i].y = groundHeight;
                    }
                }
            }
        }
    }

    // 使用 LineRenderer 绘制绳索
    void DrawRope()
    {
        if (positions == null)
            return;

        for (int i = 0; i < pointCount; i++)
        {
            line.SetPosition(
                i,
                new Vector3(
                    positions[i].x,
                    positions[i].y,
                    0
                )
            );
        }
    }

    // 重新初始化绳索
    public void ResetRope()
    {
        InitializeRope();
    }
}

