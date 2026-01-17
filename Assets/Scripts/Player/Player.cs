using UnityEngine;
using Fusion;
using Fusion.Addons.SimpleKCC;
using UnityEngine.Rendering;

namespace Starter.Shooter
{
    public sealed class Player : NetworkBehaviour
    {
        [Header("References")]
        public Health Health;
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

        [Header("Movement Setup")]
        public float WalkSpeed = 2f;
        public float JumpImpulse = 10f;
        public float UpGravity = 25f;
        public float DownGravity = 40f;

        [Header("Movement Accelerations")]
        public float GroundAcceleration = 55f;
        public float GroundDeceleration = 25f;
        public float AirAcceleration = 25f;
        public float AirDeceleration = 1.3f;

        [Header("Fire Setup")]
        public LayerMask HitMask;
        public GameObject ImpactPrefab;
        public ParticleSystem MuzzleParticle;

        [Header("Animation Setup")]
        public Transform ChestTargetPosition;
        public Transform ChestBone;

        [Header("Sounds")]
        public AudioSource FireSound;
        public AudioSource FootstepSound;
        public AudioClip JumpAudioClip;
        public AudioClip LandAudioClip;

        [Networked, HideInInspector]
        public Team Team { get; set; }

        [Header("VFX")]
        public ParticleSystem DustParticles;

        [Networked, HideInInspector, Capacity(24), OnChangedRender(nameof(OnNicknameChanged))]
        public string Nickname { get; set; }

        [Networked, HideInInspector]
        public int ChickenKills { get; set; }

        [Networked, OnChangedRender(nameof(OnJumpingChanged))]
        private NetworkBool _isJumping { get; set; }

        [Networked]
        private Vector3 _hitPosition { get; set; }

        [Networked]
        private Vector3 _hitNormal { get; set; }

        [Networked]
        private int _fireCount { get; set; }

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

            if (HasStateAuthority)
            {
                Health.Killed += OnKilled;
                Nickname = PlayerPrefs.GetString("PlayerName");
                Debug.Log($"[Player] Subscribed to Health.Killed event");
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
        }

        private void OnKilled(Health health)
        {
            // Solo el servidor maneja la lógica de muerte
            Debug.Log($"[Player] OnKilled invoked - HasStateAuthority: {HasStateAuthority}, Team: {Team}");
            
            if (!HasStateAuthority)
            {
                Debug.LogWarning("[Player] OnKilled called on client without state authority - ignoring");
                return;
            }

            if (_gameManager != null)
            {
                Debug.Log($"[Player] Adding point to opposite team of {Team}");
                _gameManager.AddPointToOppositeTeam(this.Team);
            }
            else
            {
                Debug.LogError("[Player] GameManager is null in OnKilled!");
            }

            // Respawnear inmediatamente en el spawn point del equipo
            Debug.Log($"[Player] Respawning immediately at team spawn point");
            ServerRespawn();
        }

        private void ServerRespawn()
        {
            if (!HasStateAuthority) return;
            
            Debug.Log($"[Player] ServerRespawn called - Current position: {transform.position}");
            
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
            
            Debug.Log($"[Player] ServerRespawn completed - Transform position: {transform.position}, KCC position: {KCC.Position}");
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
            KCC.SetLookRotation(input.LookRotation, -90f, 90f);

            float g = (KCC.RealVelocity.y >= 0f ? UpGravity : DownGravity);
            KCC.SetGravity(-g);

            var moveDirection = KCC.TransformRotation * new Vector3(input.MoveDirection.x, 0f, input.MoveDirection.y);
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

            Debug.Log($"[Player Fire] Shooting from {this.Nickname} (Team: {this.Team})");

            if (Physics.Raycast(CameraHandle.position, shootDirection, out var hitInfo, 200f, HitMask))
            {
                Debug.Log($"[Player Fire] Hit something: {hitInfo.collider.name}");
                
                Player targetPlayer = hitInfo.collider.GetComponentInParent<Player>();
                
                if (targetPlayer != null)
                {
                    Debug.Log($"[Player Fire] Target is player: {targetPlayer.Nickname} (Team: {targetPlayer.Team})");
                    
                    // Verificar que no sea el mismo jugador
                    if (targetPlayer == this)
                    {
                        Debug.Log($"[Player Fire] Can't shoot yourself!");
                        return;
                    }
                    
                    // Verificar que no sea del mismo equipo
                    if (targetPlayer.Team == this.Team)
                    {
                        Debug.LogWarning($"[Player Fire] FRIENDLY FIRE BLOCKED! Both are {this.Team} team");
                        return;
                    }
                    
                    // Todo OK, disparar al enemigo
                    Debug.Log($"[Player Fire] ✓ Shooting enemy {targetPlayer.Nickname} from team {targetPlayer.Team}");
                    targetPlayer.Health.TakeHit(1, true);
                }
                else
                {
                    Debug.Log($"[Player Fire] Hit object is not a player");
                }
            }
            else
            {
                Debug.Log($"[Player Fire] Raycast didn't hit anything");
            }

            if (projectilePrefab != null && firePoint != null)
            {
                GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
                proj.GetComponent<Projectile>()?.Launch(shootDirection);
            }

            _fireCount++;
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
                ScalingRoot.localScale = _isJumping ? new Vector3(0.5f, 1.5f, 0.5f) : new Vector3(1.25f, 0.75f, 1.25f);
        }

        private void OnNicknameChanged()
        {
            if (HasStateAuthority) return;
            Nameplate.SetNickname(Nickname);
        }
    }
}