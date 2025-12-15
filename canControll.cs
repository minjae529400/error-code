using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class canControll : MonoBehaviour
{
    [Header("Box Settings")]
    [SerializeField] private Transform boxCenter;           // 박스 중심(예: 공격 위치)
    [SerializeField] private Vector2 boxSize = new Vector2(2f, 1f);
    [SerializeField] private float angleDeg = 0f;           // 회전 각도
    [SerializeField] private LayerMask targetLayer;
    [SerializeField] private float offsetX = 2f;

    [Header("NonAlloc Buffer")]
    [SerializeField] private int bufferSize = 1;           // 감지 최대 개수
    private Collider2D[] hits;

    [Header("플레이어")]
    PlayerManager pm;
    Transform Player_tf;

    [Header("변수")]
    [SerializeField] private int damage = 10;
    [SerializeField] private int nextMove;
    [SerializeField] private float distance;
    [SerializeField] private Vector2 size;
    [SerializeField] private bool atk;

    [Header("느낌표 오브젝트 및 속성들")]
    public GameObject warning;
    public bool isWarning;
    Rigidbody2D rb;
    public Animator anim;
    Transform tf;
    SpriteRenderer spriteRenderer;
    Coroutine warningCoroutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        Player_tf = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        if (Player_tf == null)
        {
            Debug.LogError("Player object not found!");
        }
        tf = GetComponent<Transform>();
        Think();
        hits = new Collider2D[(bufferSize)];
        pm = GameObject
                .FindGameObjectWithTag("Player")
                .GetComponent<PlayerManager>();
    }

    void Think()
    {
        FollowMove();

        Invoke("Think", 2);
    }

    private void Update()
    {
        StartCoroutine(FollowMove());
    }

    public void Move()
    {
        rb.AddForce(new Vector2(nextMove, 0) * 100f, ForceMode2D.Impulse);
    }

    public IEnumerator FollowMove()
    {
        if (atk) yield break;
        Vector3 vector3 = Player_tf.position - tf.position;
        distance = vector3.magnitude;

        nextMove = vector3.x > 0 ? 1 : -1;
        spriteRenderer.flipX = nextMove == 1 ? true : false;

        if (Mathf.Abs(distance) <= 1.4f)
        {
            anim.SetTrigger("atk");
            nextMove = 0;
            atk = true;
            yield return new WaitForSeconds(1.0f);
            DoAttackOnce_Single();
            yield return new WaitForSeconds(0.3f);
            Debug.Log("Attack Finished");
            atk = false;
        }
        else if (Mathf.Abs(distance) <= 5f)
        {
            if (warningCoroutine == null)
            {
                warningCoroutine = StartCoroutine(Warning());
            }
        }
        else
        {
            nextMove = Random.Range(-2, 1);
            if (warningCoroutine != null)
            {
                StopCoroutine(warningCoroutine);
                warningCoroutine = null;
            }
            warning.SetActive(false);
        }
    }
    IEnumerator Warning()
    {
        warning.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        warning.SetActive(false);

    }
    public void DoAttackOnce_Single()
    {
        Vector2 c = boxCenter ? (Vector2)boxCenter.position : (Vector2)transform.position;

        float dir = spriteRenderer.flipX ? 1f : -1f;
        c.x += dir * offsetX;

        Collider2D hit = Physics2D.OverlapBox(c, boxSize, angleDeg, targetLayer);
        if (!hit) return;

        if (hit.transform.root == transform.root) return; // 자기 자신 제외(원하면)
        if (hit.CompareTag("Player"))
            pm.Hpmous(damage);

    }
    private void OnDrawGizmos()
    {
        if (!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
        if (!spriteRenderer) return;

        Vector2 c = boxCenter ? (Vector2)boxCenter.position : (Vector2)transform.position;

        float dir = spriteRenderer.flipX ? 1f : -1f;
        c.x += dir * offsetX;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(c, boxSize);
    }

    public void Atk()
    {
        StartCoroutine(AtkCorutin());
    }
    IEnumerator AtkCorutin()
    {
        DoAttackOnce_Single();
        while (true)
        {
            AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);

            if (state.IsName("atk") &&
                state.normalizedTime >= 1f)
            {
                break;
            }
            yield return null;
        }
        Debug.Log("Attack Finished");
        atk = false;
    }

}
