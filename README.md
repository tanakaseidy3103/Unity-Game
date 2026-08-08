# Unity-Game (ユニティ・ちゃん アニメーション & ロコモーションデモ)

このプロジェクトは、Unity 3D環境下で「ユニティちゃん（Unity-Chan）」のキャラクターモデル、ロコモーション（移動処理）、各種アニメーション制御スクリプトを統合したインタラクティブなデモプロジェクトです。

## プロジェクト概要

キャラクターの滑らかな移動制御（サードパーソン表示）、表情のアニメーション、および髪の毛や衣装の揺れもの物理（SpringBone）を実装したUnity 3Dプロジェクトです。

### 主な機能
- **ダイナミック・ロコモーション (Dynamic Locomotion)**: キーボードやゲームパッド入力に追従するスムーズな移動機能。
- **表情・アニメーション制御**: 自動まばたき、表情の切り替え、アイドリングモーションのランダム遷移。
- **揺れもの物理 (Spring Physics)**: 髪の毛や衣装が揺れる物理演算スクリプト（SpringBone / SpringManager）の実装。

## スクリーンショット / デモ画面

Unityエディタ上での開発および実行画面：

![ゲームプレイ](Assets/Screenshots/gameplay.png)

## スクリプト構成 (Assets/unity-chan!/Unity-chan! Model/Scripts)

- **AutoBlink.cs**: 目元の自然な自動まばたきを制御します。
- **CameraControl.cs**: キャラクターに追従するカメラの挙動を管理します。
- **FaceUpdate.cs**: アニメーションに連動して表情のブレンドシェイプを更新します。
- **IdleChanger.cs**: アイドル状態（待機時）のアニメーションをランダムに切り替えます。
- **IKCtrlRightHand.cs**: 右手に対するIK（インバース・キネマティクス）制御の実装例です。
- **Move.cs**: キャラクターの入力ベースの移動処理。
- **RandomWind.cs**: 揺れもの（髪の毛など）に対してランダムな風エフェクトをシミュレートします。
- **SpringBone.cs / SpringCollider.cs / SpringManager.cs**: 髪や服の動きを物理シミュレートする簡易スプリングジョイント制御。
- **ThirdPersonCamera.cs**: 三人称視点カメラのオービット回転とズーム挙動を処理します。
- **UnityChanControlScriptWithRgidBody.cs**: Rigidbodyを使用した物理演算ベースの移動と状態管理を行います。
