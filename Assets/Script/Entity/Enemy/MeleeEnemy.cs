using System.Collections;
using UnityEngine;

public class MeleeEnemy : Enemy
{
    public Transform target;

    [SerializeField] float detectRange = 8f;
    [SerializeField] float alertRange = 5f;
    [SerializeField] float meleeRange = 1f;

    [SerializeField] float alertDuration = 1f;
    [SerializeField] float alertSwaySpeed = 3f;
    [SerializeField] float alertSwayAmount = 0.3f;
    [SerializeField] float dashSpeed = 12f;
    [SerializeField] float dashDuration = 0.3f;
    [SerializeField] float dashCool = 2f;

    BTNode root;
    bool isDashing;
    bool isSwaying;
    Vector2 swayOrigin;
    float alertTimer;
    float dashCoolTimer;

    void Awake()
    {
        root = new BTSelector(
            new BTSequence(
                new BTCondition(() => isDashing),
                new BTAction(() => NodeState.Running)
            ),
            new BTSequence(
                new BTCondition(InMeleeRange),
                new BTAction(MeleeAttack)
            ),
            new BTSequence(
                new BTCondition(InAlertRange),
                new BTAction(AlertStance)
            ),
            new BTSequence(
                new BTCondition(InDetectRange),
                new BTAction(ApproachTarget)
            ),
            new BTAction(Idle)
        );
    }

    void Update()
    {
        if (target == null || (health != null && health.isDeath))
        {
            return;
        }

        if (atkCool > 0)
        {
            atkCool -= Time.deltaTime * (stat != null ? stat.GetResultValue("atkSpeed") : 100) / 100;
        }
        if (dashCoolTimer > 0)
        {
            dashCoolTimer -= Time.deltaTime;
        }
        if (!InAlertRange() || InMeleeRange())
        {
            alertTimer = 0;
            isSwaying = false;
        }

        root.Evaluate();
    }

    float DistanceToTarget()
    {
        return Vector2.Distance(transform.position, target.position);
    }

    bool InMeleeRange() => DistanceToTarget() <= meleeRange;
    bool InAlertRange() => DistanceToTarget() <= alertRange;
    bool InDetectRange() => DistanceToTarget() <= detectRange;

    NodeState ApproachTarget()
    {
        FaceTarget();
        Chase(target);
        return NodeState.Success;
    }

    NodeState AlertStance()
    {
        FaceTarget();

        if (!isSwaying)
        {
            swayOrigin = transform.position;
            isSwaying = true;
        }

        float targetX = swayOrigin.x + Mathf.Sin(Time.time * alertSwaySpeed) * alertSwayAmount;
        transform.Translate(new Vector2(targetX - transform.position.x, 0));

        alertTimer += Time.deltaTime;
        if (alertTimer >= alertDuration && dashCoolTimer <= 0)
        {
            alertTimer = 0;
            isSwaying = false;
            dashCoolTimer = dashCool;
            StartCoroutine(DashRoutine());
        }

        return NodeState.Success;
    }

    NodeState MeleeAttack()
    {
        FaceTarget();
        Attack();
        return NodeState.Success;
    }

    IEnumerator DashRoutine()
    {
        isDashing = true;
        Vector2 dir = (target.position - transform.position).normalized;
        float timer = dashDuration;

        while (timer > 0 && !InMeleeRange())
        {
            SetVelocity(dir * dashSpeed);
            timer -= Time.deltaTime;
            yield return null;
        }

        SetVelocity(Vector2.zero);
        isDashing = false;
    }

    NodeState Idle()
    {
        return NodeState.Success;
    }

    void FaceTarget()
    {
        direction = target.position.x > transform.position.x ? 1 : -1;
    }
}
