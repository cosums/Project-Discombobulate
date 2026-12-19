using UnityEngine;
using UnityEngine.AI;

public class EntityController : MonoBehaviour
{
    public Transform HeadAnchor;
    public Transform BodyAnchor;
    public MeshRenderer Renderer;


    public Transform Player;
    public Transform PlayerCamera;

    public Color[] colors = new Color[4];

    public NavMeshAgent Agent;
    public AIPathfollower Pathfollower;
    public SummonManager SummoningManager;

    public float CenterFOV = 30f;
    public float PeripheryFOV = 40f;


    public Visibility PlayerVisibility;
    public bool HasLineOfSight;

    public LayerMask VisibilityLayerMask;

    public AINodeManager NodeManager;
    public AINode CurrentTarget;

    [Header("Speed Controls")]
    public float StalkFollowSpeed = 0f;
    public float StalkHideSpeed = 0f;
    public float StalkTargetDistance = 10f;
    public float StalkMinDistance = 5f;
    public float StalkMaxDistance = 30f;

    // behavior
    private IEntityBehavior _currentBehavior;

    public readonly StalkingBehavior StalkingBehavior = new StalkingBehavior();

    private bool _therapyMode;
    
    void Start()
    {
        Agent = GetComponent<NavMeshAgent>();
        Agent.updateRotation = false;
        ChangeBehavior(StalkingBehavior);

        NodeManager.EvaluateHiddenNodes(Player);
        CurrentTarget = NodeManager.FindRandHiddenNode(Player);
        Agent.Warp(CurrentTarget.transform.position);
    }

    void OnEnable()
    {
        GameManager.OnStateEntered += HandleStateEnter;
    }

    void OnDisable()
    {
        GameManager.OnStateEntered -= HandleStateEnter;
    }

    void Update()
    {
        if (_therapyMode) return;
        
        UpdateVisibility();

        _currentBehavior.Tick(this);
    }

    void LateUpdate()
    {
        LookAtPlayer();
    }

    private void HandleStateEnter(GameState state)
    {
        switch (state)
        {
            case GameState.Therapy:
                EnterTherapy();
                break;
            default:
                ExitTherapy();
                break;
        }
    }

    private void EnterTherapy()
    {
        _therapyMode = true;
        Freeze();

        if (SummoningManager == null)
        {
            Debug.LogError("[EntityController] Cannot enter therapy because SummoningManager is missing.");
            return;
        }

        Vector3 summonPosition = SummoningManager.transform.position;
        if (!NavMesh.SamplePosition(summonPosition, out NavMeshHit hit, 1.5f, Agent.areaMask))
        {
            Debug.LogError($"[EntityController] Could not find NavMesh near the summoning circle at {summonPosition}.");
            return;
        }

        if (!Agent.Warp(hit.position))
        {
            Debug.LogError($"[EntityController] Could not warp the ghost to the summoning circle at {hit.position}.");
            return;
        }

        LookAtPlayer();
    }

    private void ExitTherapy()
    {
        _therapyMode = false;
        Unfreeze();
    }

    public bool SmartMoveToNode(AINode target, System.Func<AINode, AINode, float, float> costFn = null)
    {
        if (target == null) return false;

        AINode currentNode = NodeManager.FindNearestNode(transform.position);
        var path = AStarPathfinder.FindPath(currentNode, target, costFn);

        if (path == null || path.Count == 0) return false;
        if (path.Count > 1)
        {
            Vector3 first = path[0].transform.position;
            Vector3 second = path[1].transform.position;
            if (Vector3.Distance(transform.position, second) < Vector3.Distance(first, second))
                path.RemoveAt(0);
        }
 

        Pathfollower.SetPath(path);
        CurrentTarget = target;
        return true;
    }

    public void Freeze()
    {
        Pathfollower.Stop();
        Agent.isStopped = true;
        Agent.velocity = Vector3.zero;
    }

    public void Unfreeze()
    {
        Agent.isStopped = false;
    }

    public void MoveToNode(AINode target)
    {
        if (target == null) return;
        Pathfollower.Stop();
        Agent.SetDestination(target.transform.position);
        CurrentTarget = target;
    }

    public void ChangeBehavior(IEntityBehavior newBehavior)
    {
        _currentBehavior?.Exit(this);
        _currentBehavior = newBehavior;
        _currentBehavior?.Enter(this);
    }

    void UpdateVisibility()
    {
        Vector3 displacementToPlayer = PlayerCamera.position - HeadAnchor.position;
        float distanceToPlayer = displacementToPlayer.magnitude;
        Vector3 dirToPlayer = displacementToPlayer.normalized;
        float angle = Vector3.Angle(PlayerCamera.transform.forward, -dirToPlayer);
        
        if (angle < CenterFOV)
        {
            PlayerVisibility = Visibility.Focused;
            Renderer.material.color = colors[0];
        } else if (angle < PeripheryFOV)
        {
            PlayerVisibility = Visibility.Periphery;
            Renderer.material.color = colors[1];
        } else if (VisibilityUtility.FOVCheck(transform, Camera.main))
        {
            PlayerVisibility = Visibility.OnScreen;
            Renderer.material.color = colors[2];
        } else
        {
            PlayerVisibility = Visibility.Offscreen;
            Renderer.material.color = colors[3];
        }

        RaycastHit hit;
        if (Physics.Raycast(HeadAnchor.position, dirToPlayer, out hit, distanceToPlayer, VisibilityLayerMask))
        {
            HasLineOfSight = false;
            Debug.DrawRay(transform.position, dirToPlayer * hit.distance, Color.red);
        } else
        {
            HasLineOfSight = true;
            Debug.DrawRay(transform.position, dirToPlayer * distanceToPlayer, Color.green);
        }
    }

    void LookAtPlayer()
    {
        //if (PlayerVisibility == Visibility.Focused) return;
        HeadAnchor.LookAt(PlayerCamera.position);
        Vector3 flat = PlayerCamera.position - BodyAnchor.position;
        flat.y = 0f;
        BodyAnchor.rotation = Quaternion.LookRotation(flat);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.purple;
        if (CurrentTarget!= null) Gizmos.DrawSphere(CurrentTarget.transform.position, 0.5f);
    }
}

public enum Visibility
{
    Offscreen,
    OnScreen,
    Periphery,
    Focused
}
