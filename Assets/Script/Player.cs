using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour {

    public static Player Instance { get; private set; }

    public event EventHandler<OnSelectedCounterChangedEventArgs> OnSelectedCounterChanged;
    public class OnSelectedCounterChangedEventArgs : EventArgs {
        public ClearCounter selectedCounter;
    }

    [SerializeField] private GameInput gameInput;
    [SerializeField] private float speed = 10f;
    [SerializeField] private LayerMask countersLayerMask;

    private bool isWalking;
    private Vector3 lastInteractDir;
    private ClearCounter selectedCounter;

    private void Awake() {
        if(Instance != null) {
            Debug.Log("Have more than one player");
        }
        Instance = this;
    }

    private void Start() {
        gameInput.OnInteractAction += GameInput_OnInteractAction;
    }

    private void GameInput_OnInteractAction(object sender, System.EventArgs e) {
        if (selectedCounter != null) {
            selectedCounter.Interact();
        }
    }

    private void Update() {
        HandleMovement();
        HandleInteractions();
    }

    public bool IsWalking() {
        return isWalking;
    }

    private void HandleInteractions() {
        Vector2 inputVector = gameInput.GetMovementVectorNormalized();

        Vector3 moveDir = new Vector3(inputVector.x, 0f, inputVector.y);


        if (moveDir != Vector3.zero) {
            lastInteractDir = moveDir;
        }

        float interactDistance = 2f;
        bool isInteract = Physics.Raycast(transform.position, lastInteractDir, out RaycastHit raycastHit, interactDistance, countersLayerMask);

        SetSelectedCounter(null);
        if (isInteract) {
            if (raycastHit.transform.TryGetComponent(out ClearCounter clearCounter)) {
                if (clearCounter != selectedCounter) {
                    SetSelectedCounter(clearCounter);
                }
            }
        }

    }

    private void HandleMovement() {
        Vector2 inputVector = gameInput.GetMovementVectorNormalized();
        float playerRadius = .7f;
        float playerHeight = 2f;
        float rotateSpeed = 10f;
        float moveDistance = speed * Time.deltaTime;
        Vector3 moveDir = new Vector3(inputVector.x, 0f, inputVector.y);


        Vector3 p2 = transform.position + Vector3.up * playerHeight;

        bool cannotMove = Physics.CapsuleCast(transform.position, p2, playerRadius, moveDir, moveDistance);

        /// Movimentação do personagem quando há colisão 
        if (cannotMove) {
            Vector3 moveDirX = new Vector3(moveDir.x, 0, 0).normalized;
            cannotMove = Physics.CapsuleCast(transform.position, p2, playerRadius, moveDirX, moveDistance);

            if (!cannotMove) {
                moveDir = moveDirX;
            } else {
                Vector3 moveDirZ = new Vector3(0, 0, moveDir.z).normalized;
                cannotMove = Physics.CapsuleCast(transform.position, p2, playerRadius, moveDirZ, moveDistance);

                if (!cannotMove) {
                    moveDir = moveDirZ;
                }
            }
        }

        ///  Movimentação do personagem quando não há colisão
        if (!cannotMove) {
            transform.position += moveDir * moveDistance;
        }


        isWalking = moveDir != Vector3.zero;
        transform.forward = Vector3.Slerp(transform.forward, moveDir, Time.deltaTime * rotateSpeed);

    }

    private void SetSelectedCounter(ClearCounter selectedCounter) {
        this.selectedCounter = selectedCounter;
        OnSelectedCounterChanged?.Invoke(this, new OnSelectedCounterChangedEventArgs {
            selectedCounter = this.selectedCounter
        });
    }
}
