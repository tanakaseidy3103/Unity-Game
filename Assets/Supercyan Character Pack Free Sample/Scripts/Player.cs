using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float playerSpeed = 5.0f; // プレイヤーの移動速度
    public float rotationSpeed = 10f; // 回転速度
    public float jumpHeight = 2f; // ジャンプの高さ
    public float gravity = -9.81f; // 重力
    public GameObject mainCamera; // メインカメラ

    private CharacterController _controller; // キャラクターコントローラー
    private float verticalVelocity; // 垂直方向の速度
    private Animator anim; // <<< 1. VARIÁVEL PARA GUARDAR O ANIMATOR

    void Start()
    {
        _controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>(); // <<< 2. PEGA O COMPONENTE NO INÍCIO
    }

    void Update()
    {
        // --- 入力を取得 ---
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // --- Envia velocidade para o Animator ---
        float speed = new Vector3(horizontal, 0, vertical).magnitude;
        anim.SetFloat("Speed", speed); // <<< 3. ENVIA A VELOCIDADE (0 ou 1)

        // --- カメラのY回転を考慮して移動方向を決定 ---
        Quaternion cameraRotationY = Quaternion.Euler(0, mainCamera.transform.rotation.eulerAngles.y, 0);
        Vector3 moveDirection = cameraRotationY * new Vector3(horizontal, 0, vertical);
        moveDirection.Normalize();

        // --- プレイヤーの向きを移動方向に合わせて回転 ---
        if (moveDirection.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // --- ジャンプと重力の処理 ---

        // Envia o estado "isGrounded" para o Animator
        anim.SetBool("isGrounded", _controller.isGrounded); // <<< 4. (EXTRA, MAS IMPORTANTE) AVISA SE ESTÁ NO CHÃO

        if (_controller.isGrounded)
        {
            verticalVelocity = -1f; // 地面に張り付ける

            if (Input.GetButtonDown("Jump"))
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity); // ジャンプの初速
                anim.SetTrigger("Jump"); // <<< 5. ENVIA O COMANDO DE PULO
            }
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime; // 重力を加える
        }

        // --- プレイヤーを移動 ---
        Vector3 totalMove = moveDirection * playerSpeed + Vector3.up * verticalVelocity;
        _controller.Move(totalMove * Time.deltaTime);
    }
}