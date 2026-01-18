using UnityEngine;
using Fusion;
using Fusion.Addons.SimpleKCC;
using UnityEngine.Rendering;

namespace Starter.Shooter
{
    public sealed class Player : NetworkBehaviour
    {
        [Header("References")] public Health Health;
        public SimpleKCC KCC;
        public PlayerInput PlayerInput;
        public Animator Animator;
        public Transform CameraPivot;
        public Transform CameraHandle;
        public Transform ScalingRoot;
        public UINameplate Nameplate;
        public Collider Hitbox;
        public Renderer[] HeadRenderers;
        public GameObject[] FirstPersonOverlayObjects;
        public Transform firePoint;
        public GameObject projectilePrefab;

        [Header("Ladder System")] public LayerMask LadderLayer;
        public float LadderDetectionRadius = 1.5f;

        private bool _isOnLadder = false;
        private Ladder _currentLadder = null;
        private float _ladderProgress = 0f;
        [Header("Movement Setup")] public float WalkSpeed = 2f;
        public float JumpImpulse = 10f;
        public float UpGravity = 25f;
        public float DownGravity = 40f;

        [Header("Movement Accelerations")] public float GroundAcceleration = 55f;
        public float GroundDeceleration = 25f;
        public float AirAcceleration = 25f;
        public float AirDeceleration = 1.3f;

        [Header("Fire Setup")] public LayerMask HitMask;
        public GameObject ImpactPrefab;
        public ParticleSystem MuzzleParticle;

        [Header("Animation Setup")] public Transform ChestTargetPosition;
        public Transform ChestBone;

        [Header("Sounds")] public AudioSource FireSound;
        public AudioSource FootstepSound;
        public AudioClip JumpAudioClip;
        public AudioClip LandAudioClip;

        [Networked, OnChangedRender(nameof(OnTeamChanged))]
        public Team Team { get; set; }

        [Header("VFX")] public ParticleSystem DustParticles;

        [Networked, HideInInspector, Capacity(24), OnChangedRender(nameof(OnNicknameChanged))]
        public string Nickname { get; set; }

        [Networked, HideInInspector] public int ChickenKills { get; set; }

        [Networked, OnChangedRender(nameof(OnJumpingChanged))]
        private NetworkBool _isJumping { get; set; }

        [Networked] private Vector3 _hitPosition { get; set; }

        [Networked] private Vector3 _hitNormal { get; set; }

        [Networked] private int _fireCount { get; set; }

        // Animation IDs
        private int _animIDSpeedX;
        private int _animIDSpeedZ;
        private int _animIDGrounded;
        private int _animIDPitch;
        private int _animIDShoot;

        private Vector3 _moveVelocity;
        private int _visibleFireCount;
        private GameManager _gameManager;

        public override void Spawned()
        {
            _gameManager = FindObjectOfType<GameManager>();
            Debug.Log($"[Player] Spawned - Team: {Team}, HasStateAuthority: {HasStateAuthority}");

            // ELIMINADO: Ya no necesitamos suscribirnos al evento Killed
            // if (HasStateAuthority)
            // {
            //     Health.Killed += OnKilled;
            //     Debug.Log($"[Player] Subscribed to Health.Killed event");
            // }

            if (HasStateAuthority)
            {
                Nickname = PlayerPrefs.GetString("PlayerName");
            }

            OnNicknameChanged();
            _visibleFireCount = _fireCount;

            if (HasInputAuthority)
            {
                for (int i = 0; i < HeadRenderers.Length; i++)
                    HeadRenderers[i].shadowCastingMode = ShadowCastingMode.ShadowsOnly;

                int overlayLayer = LayerMask.NameToLayer("FirstPersonOverlay");
                for (int i = 0; i < FirstPersonOverlayObjects.Length; i++)
                    FirstPersonOverlayObjects[i].layer = overlayLayer;

                KCC.Settings.ForcePredictedLookRotation = true;
            }
            else
            {
                for (int i = 0; i < HeadRenderers.Length; i++)
                    HeadRenderers[i].shadowCastingMode = ShadowCastingMode.On;

                for (int i = 0; i < FirstPersonOverlayObjects.Length; i++)
                    FirstPersonOverlayObjects[i].layer = LayerMask.NameToLayer("Default");
            }

            UpdateNameplateColor();
        }

        private void OnTeamChanged()
        {
            UpdateNameplateColor();
        }

        // NUEVO: RPC que se ejecuta en el servidor para manejar muerte
        public void ServerRespawn()
        {
            // CAMBIO: Ahora este método se ejecuta en el servidor mediante RPC
            Debug.Log($"[Player] ServerRespawn called on server");

            // Obtener posición de respawn del equipo
            Vector3 spawnPos = _gameManager != null
                ? _gameManager.GetSpawnPosition(this.Team)
                : Vector3.zero;

            Debug.Log($"[Player] Team: {this.Team}, Spawn position: {spawnPos}");

            // Desactivar KCC primero
            KCC.SetActive(false);

            // Mover el transform directamente
            transform.position = spawnPos;
            transform.rotation = Quaternion.identity;

            // Reactivar el KCC en la nueva posición
            KCC.SetActive(true);
            KCC.SetPosition(spawnPos);
            KCC.SetLookRotation(0f, 0f);

            // Revivir (modifica variable networked)
            Health.Revive();

            // Resetear estado
            _moveVelocity = Vector3.zero;
            _isJumping = false;

            Debug.Log(
                $"[Player] ServerRespawn completed - Transform position: {transform.position}, KCC position: {KCC.Position}");
        }

        private void UpdateNameplateColor()
        {
            if (Nameplate == null)
                return;

            Color teamColor = Team == Team.Red ? Color.red : Color.blue;
            Nameplate.SetTeamColor(teamColor);
        }

        public override void FixedUpdateNetwork()
        {
            // Si no está vivo, desactivar KCC pero NO procesar input
            if (!Health.IsAlive)
            {
                if (KCC.IsActive)
                {
                    KCC.SetActive(false);
                }

                return;
            }

            // Si está vivo pero el KCC está desactivado, reactivarlo
            if (!KCC.IsActive)
            {
                KCC.SetActive(true);
            }

            var input = PlayerInput.CurrentInput;
            ProcessInput(input);

            if (KCC.IsGrounded) _isJumping = false;

            PlayerInput.ResetInput();
        }

        public override void Render()
        {
            if (HasStateAuthority)
                KCC.SetLookRotation(PlayerInput.CurrentInput.LookRotation, -90f, 90f);

            var moveSpeed = transform.InverseTransformVector(KCC.RealVelocity);
            Animator.SetFloat(_animIDSpeedX, moveSpeed.x, 0.1f, Time.deltaTime);
            Animator.SetFloat(_animIDSpeedZ, moveSpeed.z, 0.1f, Time.deltaTime);
            Animator.SetBool(_animIDGrounded, KCC.IsGrounded);
            Animator.SetFloat(_animIDPitch, KCC.GetLookRotation(true, false).x, 0.02f, Time.deltaTime);

            FootstepSound.enabled = KCC.IsGrounded && KCC.RealSpeed > 1f;
            ScalingRoot.localScale = Vector3.Lerp(ScalingRoot.localScale, Vector3.one, Time.deltaTime * 8f);

            var emission = DustParticles.emission;
            emission.enabled = KCC.IsGrounded && KCC.RealSpeed > 1f;

            ShowFireEffects();
            Hitbox.enabled = Health.IsAlive;
            if (_isOnLadder)
            {
                Hitbox.enabled = false;
            }
        }

        private void Awake() => AssignAnimationIDs();

            private void LateUpdate()
            {
                if (!Health.IsAlive) return;

                var pitchRotation = KCC.GetLookRotation(true, false);
                CameraPivot.localRotation = Quaternion.Euler(pitchRotation);

                float blendAmount = HasStateAuthority ? 0.05f : 0.2f;
                ChestBone.position = Vector3.Lerp(ChestTargetPosition.position, ChestBone.position, blendAmount);
                ChestBone.rotation = Quaternion.Lerp(ChestTargetPosition.rotation, ChestBone.rotation, blendAmount);

                if (HasStateAuthority && Camera.main != null)
                    Camera.main.transform.SetPositionAndRotation(CameraHandle.position, CameraHandle.rotation);
            }

            private void ProcessInput(GameplayInput input)
            {
                // ===== SISTEMA DE ESCALERAS =====
                CheckForLadder();

                if (_isOnLadder && _currentLadder != null)
                {
                    ProcessLadderMovement(input);
                    return; // No procesar movimiento normal
                }
                // ===== FIN SISTEMA DE ESCALERAS =====

                // Movimiento normal (cuando NO estás en escalera)
                KCC.SetLookRotation(input.LookRotation, -90f, 90f);

                float g = (KCC.RealVelocity.y >= 0f ? UpGravity : DownGravity);
                KCC.SetGravity(-g);

                var moveDirection = KCC.TransformRotation *
                                    new Vector3(input.MoveDirection.x, 0f, input.MoveDirection.y);
                var desiredMoveVelocity = moveDirection * WalkSpeed;

                float acceleration = desiredMoveVelocity == Vector3.zero
                    ? (KCC.IsGrounded ? GroundDeceleration : AirDeceleration)
                    : (KCC.IsGrounded ? GroundAcceleration : AirAcceleration);

                _moveVelocity = Vector3.Lerp(_moveVelocity, desiredMoveVelocity, acceleration * Runner.DeltaTime);

                float jumpImpulse = 0f;
                if (KCC.IsGrounded && input.Jump)
                {
                    jumpImpulse = JumpImpulse;
                    _isJumping = true;
                }

                KCC.Move(_moveVelocity, jumpImpulse);

                CameraPivot.localRotation = Quaternion.Euler(KCC.GetLookRotation(true, false));

                if (input.Fire)
                    Fire();
            }

            private void Fire()
            {
                Vector3 shootDirection = CameraHandle.forward;
                Vector3 shootOrigin = CameraHandle.position;

                Debug.Log($"[Player Fire] Shooting from {this.Nickname} (Team: {this.Team})");

                // Llamar al servidor para procesar el disparo
                RPC_ProcessShot(shootOrigin, shootDirection);

                // Efectos visuales locales
                if (projectilePrefab != null && firePoint != null)
                {
                    GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
                    proj.GetComponent<Projectile>()?.Launch(shootDirection);
                }

                _fireCount++;
            }

// El servidor procesa todos los disparos
            [Rpc(RpcSources.InputAuthority, RpcTargets.StateAuthority)]
            private void RPC_ProcessShot(Vector3 origin, Vector3 direction, RpcInfo info = default)
            {
                Debug.Log($"[Player RPC] RPC_ProcessShot on server from {info.Source}");

                if (Physics.Raycast(origin, direction, out var hitInfo, 200f, HitMask))
                {
                    Debug.Log($"[Player RPC] Server raycast hit: {hitInfo.collider.name}");

                    Player targetPlayer = hitInfo.collider.GetComponentInParent<Player>();

                    if (targetPlayer != null)
                    {
                        Debug.Log(
                            $"[Player RPC] Target is player: {targetPlayer.Nickname} (Team: {targetPlayer.Team})");

                        // Verificar que no sea el mismo jugador
                        if (targetPlayer.Object.InputAuthority == info.Source)
                        {
                            Debug.Log($"[Player RPC] Can't shoot yourself!");
                            return;
                        }

                        // Verificar que no sea del mismo equipo
                        if (targetPlayer.Team == this.Team)
                        {
                            Debug.LogWarning($"[Player RPC] FRIENDLY FIRE BLOCKED!");
                            return;
                        }

                        // Todo OK, disparar al enemigo
                        Debug.Log($"[Player RPC] ✓ Applying damage to {targetPlayer.Nickname}");
                        targetPlayer.Health.TakeHit(1, true);
                    }
                }
            }


            private void ShowFireEffects()
            {
                if (_visibleFireCount < _fireCount)
                {
                    FireSound.PlayOneShot(FireSound.clip);
                    MuzzleParticle.Play();
                    Animator.SetTrigger(_animIDShoot);

                    if (_hitPosition != Vector3.zero)
                        Instantiate(ImpactPrefab, _hitPosition, Quaternion.LookRotation(_hitNormal));
                }

                _visibleFireCount = _fireCount;
            }

            private void AssignAnimationIDs()
            {
                _animIDSpeedX = Animator.StringToHash("SpeedX");
                _animIDSpeedZ = Animator.StringToHash("SpeedZ");
                _animIDGrounded = Animator.StringToHash("Grounded");
                _animIDPitch = Animator.StringToHash("Pitch");
                _animIDShoot = Animator.StringToHash("Shoot");
            }

            private void OnJumpingChanged()
            {
                if (_isJumping)
                    AudioSource.PlayClipAtPoint(JumpAudioClip, KCC.Position, 0.5f);
                else
                    AudioSource.PlayClipAtPoint(LandAudioClip, KCC.Position, 1f);

                if (!HasStateAuthority)
                    ScalingRoot.localScale =
                        _isJumping ? new Vector3(0.5f, 1.5f, 0.5f) : new Vector3(1.25f, 0.75f, 1.25f);
            }

            private void OnNicknameChanged()
            {
                if (HasStateAuthority) return;
                Nameplate.SetNickname(Nickname);
            }

            private void CheckForLadder()
            {
                // Si ya estamos en una escalera, verificar si queremos salir
                if (_isOnLadder)
                {
                    // Salir con Espacio o si llegamos arriba/abajo
                    if (Input.GetKeyDown(KeyCode.Space) || _ladderProgress >= 1f || _ladderProgress <= 0f)
                    {
                        ExitLadder();
                    }

                    return;
                }

                // Buscar escaleras cercanas
                Collider[] colliders = Physics.OverlapSphere(transform.position, LadderDetectionRadius, LadderLayer);

                foreach (var col in colliders)
                {
                    Ladder ladder = col.GetComponent<Ladder>();
                    if (ladder != null && ladder.IsPlayerInRange(transform.position))
                    {
                        // Intentar montar la escalera con W
                        if (Input.GetKey(KeyCode.W))
                        {
                            MountLadder(ladder);
                            break;
                        }
                    }
                }
            }

            private void MountLadder(Ladder ladder)
{
    _isOnLadder = true;
    _currentLadder = ladder;
    _ladderProgress = 0f;

    // NO desactivar el KCC completamente, solo desactivar la física
    KCC.SetGravity(0f); // Sin gravedad en escalera
    
    // Detener movimiento
    _moveVelocity = Vector3.zero;

    // Posicionar al jugador en el punto de montaje
    Vector3 mountPos = ladder.GetMountPosition();
    KCC.SetPosition(mountPos);

    Debug.Log($"[Player] Montando escalera: {ladder.gameObject.name}");
}

private void ProcessLadderMovement(GameplayInput input)
{
    if (_currentLadder == null)
    {
        ExitLadder();
        return;
    }

    // Movimiento vertical en la escalera (W/S)
    float verticalInput = input.MoveDirection.y;
    
    Vector3 startPos = _currentLadder.GetMountPosition();
    Vector3 endPos = _currentLadder.GetDismountPosition();
    
    // Calcular progreso
    float ladderDistance = Vector3.Distance(startPos, endPos);
    if (ladderDistance > 0)
    {
        _ladderProgress += verticalInput * _currentLadder.ClimbSpeed * Runner.DeltaTime / ladderDistance;
    }
    _ladderProgress = Mathf.Clamp01(_ladderProgress);

    // Mover al jugador a lo largo de la escalera usando KCC
    Vector3 targetPos = Vector3.Lerp(startPos, endPos, _ladderProgress);
    
    // Usar KCC.SetPosition en lugar de transform.position
    KCC.SetPosition(targetPos);

    // Rotar para mirar en la dirección de la escalera
    Vector3 ladderForward = (endPos - startPos).normalized;
    if (ladderForward != Vector3.zero)
    {
        // Calcular rotación mirando hacia la escalera
        Vector3 lookDirection = Vector3.ProjectOnPlane(ladderForward, Vector3.up);
        if (lookDirection.magnitude > 0.01f)
        {
            float yaw = Mathf.Atan2(lookDirection.x, lookDirection.z) * Mathf.Rad2Deg;
            KCC.SetLookRotation(yaw, 0f);
        }
    }

    // Permitir rotación de cámara pero limitada
    Vector2 currentLook = KCC.GetLookRotation(true, false);
    currentLook.x += input.LookRotation.x * 0.5f; // Mitad de sensibilidad
    currentLook.x = Mathf.Clamp(currentLook.x, -60f, 60f);
    
    CameraPivot.localRotation = Quaternion.Euler(currentLook.x, 0f, 0f);

    // Auto-salir al llegar arriba
    if (_ladderProgress >= 0.99f)
    {
        Ladder ladderRef = _currentLadder;
        ExitLadder();
        
        if (ladderRef != null)
        {
            Vector3 exitDirection = ladderRef.transform.forward;
            _moveVelocity = exitDirection * WalkSpeed * 0.5f;
        }
    }

    // Auto-salir al llegar abajo
    if (_ladderProgress <= 0.01f && verticalInput < 0)
    {
        ExitLadder();
    }

    Debug.Log($"[Player] En escalera - Progreso: {_ladderProgress:F2}");
}

private void ExitLadder()
{
    if (!_isOnLadder)
        return;

    _isOnLadder = false;
    
    // Reactivar gravedad normal
    float g = UpGravity;
    KCC.SetGravity(-g);
    
    // Si estamos arriba, posicionar en el punto de desmontaje
    if (_ladderProgress >= 0.5f && _currentLadder != null)
    {
        Vector3 dismountPos = _currentLadder.GetDismountPosition();
        Vector3 forwardOffset = _currentLadder.transform.forward * 0.5f;
        KCC.SetPosition(dismountPos + forwardOffset);
    }
    
    _currentLadder = null;
    _ladderProgress = 0f;
    _moveVelocity = Vector3.zero;

    Debug.Log("[Player] Saliendo de la escalera");
}

        }
    }