

using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class ParticleController : MonoBehaviour
{
    // 粒子系统
    private ParticleSystem ps;
    private ParticleSystem.MainModule main;

    // 初始发射器旋转
    private Quaternion initialRotation;

    // 粒子颜色
    private Color[] colors =
    {
        new Color(1f, 0.25f, 0.35f),  // 粉红色
        new Color(0.2f, 0.8f, 1f),    // 蓝色
        new Color(1f, 0.85f, 0.2f),   // 黄色
        new Color(0.3f, 1f, 0.4f),    // 绿色
        new Color(0.8f, 0.3f, 1f),    // 紫色
        Color.white                   // 白色
    };

    private int colorIndex = 0;

    // 粒子大小
    private float particleSize = 0.08f;

    // 粒子速度
    private float particleSpeed = 3.5f;

    // 大小和速度调整幅度
    public float sizeStep = 0.02f;
    public float speedStep = 0.5f;

    // 大小范围
    public float minSize = 0.02f;
    public float maxSize = 0.3f;

    // 速度范围
    public float minSpeed = 0.5f;
    public float maxSpeed = 12f;

    void Start()
    {
        // 获取粒子系统
        ps = GetComponent<ParticleSystem>();

        // 获取 Main 模块
        main = ps.main;

        // 设置初始旋转：X=-90，Y=0，Z=0
        initialRotation = Quaternion.Euler(-90f, 0f, 0f);
        transform.rotation = initialRotation;

        // 设置初始粒子大小
        main.startSize = particleSize;

        // 设置初始粒子速度
        main.startSpeed = particleSpeed;

        // 设置初始粒子颜色
        main.startColor = colors[colorIndex];
    }

    void Update()
    {
        ControlDirection();
        ControlColor();
        ControlSize();
        ControlSpeed();
    }

    // 方向键控制粒子发射方向
    void ControlDirection()
    {
        Vector2 direction = Vector2.zero;

        if (Input.GetKey(KeyCode.UpArrow))
            direction.y += 1;

        if (Input.GetKey(KeyCode.DownArrow))
            direction.y -= 1;

        if (Input.GetKey(KeyCode.LeftArrow))
            direction.x -= 1;

        if (Input.GetKey(KeyCode.RightArrow))
            direction.x += 1;

        // 没有按方向键时，保持当前方向
        if (direction.sqrMagnitude < 0.001f)
            return;

        direction.Normalize();

        // 计算目标方向相对于初始向上方向的旋转角度
        float angle = Mathf.Atan2(direction.y, direction.x)
                      * Mathf.Rad2Deg - 90f;

        // 先设置初始旋转，再绕世界Z轴旋转
        transform.rotation =
            Quaternion.AngleAxis(angle, Vector3.forward)
            * initialRotation;
    }

    // 空格键切换颜色
    void ControlColor()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            colorIndex++;

            if (colorIndex >= colors.Length)
                colorIndex = 0;

            main.startColor = colors[colorIndex];
        }
    }

    // 1、2键控制粒子大小
    void ControlSize()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) ||
            Input.GetKeyDown(KeyCode.Keypad1))
        {
            particleSize += sizeStep;
        }

        if (Input.GetKeyDown(KeyCode.Alpha2) ||
            Input.GetKeyDown(KeyCode.Keypad2))
        {
            particleSize -= sizeStep;
        }

        particleSize = Mathf.Clamp(
            particleSize,
            minSize,
            maxSize
        );

        main.startSize = particleSize;
    }

    // 3、4键控制粒子速度
    void ControlSpeed()
    {
        if (Input.GetKeyDown(KeyCode.Alpha3) ||
            Input.GetKeyDown(KeyCode.Keypad3))
        {
            particleSpeed += speedStep;
        }

        if (Input.GetKeyDown(KeyCode.Alpha4) ||
            Input.GetKeyDown(KeyCode.Keypad4))
        {
            particleSpeed -= speedStep;
        }

        particleSpeed = Mathf.Clamp(
            particleSpeed,
            minSpeed,
            maxSpeed
        );

        main.startSpeed = particleSpeed;
    }
}
