using UnityEngine;
using UnityEngine.Tilemaps;

namespace Rogue.Overworld
{
    /// <summary>
    /// MonoBehaviour representing an overworld actor instance in the scene.
    /// Bridges authored definition, runtime data, and a controller.
    /// </summary>
    public sealed class OverworldActor : MonoBehaviour
    {
        [Header("Definition")]
        public OverworldActorDefinition definition;

        [Header("Grid")]
        [Tooltip("World units per tile (e.g. 1 if 1 tile = 1 unit).")]
        [Min(0.0001f)] public float tileWorldSize = 1f;

        [Header("Runtime")]
        [SerializeField] private OverworldActorData data = new OverworldActorData();
        public GameEvent onActorMoved;

        private IOverworldActorController _controller;

        public OverworldActorData Data => data;

        /// <summary>Which stat is at 0, or null if none. Use after DecreaseNeeds or poll anytime.</summary>
        public StatType? StatAtZero => _actorStats?.GetStatAtZero();

        public SpriteRenderer _spriteRenderer;

        public ActorStats _actorStats;

        public ActorStatsGameEvent onActorStatsChanged;

        private void Awake()
        {
            if (definition == null)
            {
                Debug.LogWarning($"{nameof(OverworldActor)} on {gameObject.name} has no definition assigned.");
                return;
            }
            
            _spriteRenderer = GetComponent<SpriteRenderer>();
            
                  if (definition.visualTile is Tile tile)
                _spriteRenderer.sprite = tile.sprite;

            data.Initialize(definition, transform.position);

            _controller = GetComponent<IOverworldActorController>();
            _controller?.Initialize(this);

            SnapToGrid();
            _actorStats = new ActorStats(definition.maxHealth, 100,100,100);
            _actorStats.SetDecreaseRates(1, 1, 2, 1);
        }

        public void Start()
        {
            
        }

        public void DecreaseNeeds()
        {
            StatType? statAtZero = _actorStats.DecreaseNeeds();
            onActorStatsChanged.Raise(_actorStats);
            if (statAtZero is StatType stat)
            {
                Debug.Log("Player is dead of " + stat);
                this.transform.gameObject.SetActive(false);
            }
        }

        private void Update()
        {

        }


        /// <summary>
        /// Moves the actor exactly one tile in the given direction.
        /// Direction is snapped to the dominant cardinal axis (N/S/E/W).
        /// Snaps to grid before moving to avoid drift from floating point.
        /// Only moves if the target tile is walkable (per WorldDataQuery).
        /// </summary>
        public void Move(Vector2 direction)
        {
            if (direction.sqrMagnitude <= 0f) return;
            Vector2 cardinal = GetCardinalDirection(direction);
            Vector3 delta = new Vector3(cardinal.x, cardinal.y, 0f) * tileWorldSize;
            Vector3 targetPos = transform.position + delta;

        
                int targetX = Mathf.FloorToInt(targetPos.x / tileWorldSize);
                int targetY = Mathf.FloorToInt(targetPos.y / tileWorldSize);
                if (!WorldDataQuery.Instance.IsWalkable(targetX, targetY))
                {
                    Debug.LogWarning($"Actor {gameObject.name} cannot move to ({targetX}, {targetY}) because it is not walkable.");
                    return;
                }else
                {
                    //Debug.Log($"Actor {gameObject.name} moved to ({targetX}, {targetY}).");
                }
                 
            if(onActorMoved != null)
            {
                //Debug.Log($"Raising onActorMoved event for {gameObject.name}");
                onActorMoved.Raise();
            }

            transform.position = targetPos;
            data.WorldPosition = transform.position;
        }

        private static Vector2 GetCardinalDirection(Vector2 direction)
        {
            if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
                return new Vector2(Mathf.Sign(direction.x), 0f);
            return new Vector2(0f, Mathf.Sign(direction.y));
        }
        
        public void SnapToGrid()
        {
            Vector3 pos = transform.position;
            float s = tileWorldSize;
            float half = s * 0.5f;
            Vector3 snapped = new Vector3(
                Mathf.Floor(pos.x / s) * s + half,
                Mathf.Floor(pos.y / s) * s + half,
                pos.z
            );
            transform.position = snapped;
            data.WorldPosition = snapped;
        }

        public void ApplyDamage(float amount)
        {
            data.ApplyDamage(amount);
        }
    }
}
