// Xoay người/camera từ input nhìn; hành trình sở hữu pause và cursor, tránh mở khóa lại sau resume.
// Player và Eye được cấu hình trong Inspector; Journey là tùy chọn theo scene.
// Không tìm hoặc tạo camera/component để bù cấu hình thiếu.
using UnityEngine;
using UnityEngine.InputSystem;

[UnityEngine.Scripting.APIUpdating.MovedFrom(true, null, "Assembly-CSharp", "MouseMovement")]
public class DieuKhienGocNhin : MonoBehaviour
{
 
    public float mouseSensitivity = 100f;
 
    float xRotation = 0f;
    [SerializeField] DieuKhienDiChuyen player;
    [SerializeField] Transform eye;
    [SerializeField] DieuPhoiHanhTrinh journey;
    public bool IsConfigured => player && player.IsConfigured && eye;
    public bool IsConfiguredFor(DieuKhienDiChuyen expectedPlayer, Transform expectedEye) =>
        IsConfigured && player == expectedPlayer && eye == expectedEye;
    public void RestorePitch(float pitch){xRotation=Mathf.Clamp(Mathf.DeltaAngle(0,pitch),-90,90);}
 
    void Start()
    {
      if (!IsConfigured)
      {
        Debug.LogError("Look controller is not configured. Assign Player and Eye in the Inspector before Play Mode.", this);
        enabled = false;
        return;
      }
      xRotation = Mathf.DeltaAngle(0, eye.localEulerAngles.x);
      //Locking the cursor to the middle of the screen and making it invisible
      if (Application.isFocused) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
    }
 
    void Update()
    {
       // Dung han khi da vao ending.
       if (QuanLyTrangThaiGame.Instance != null && QuanLyTrangThaiGame.Instance.DaKetThuc) return;

       if (!IsConfigured || !Application.isFocused) return;
       // Journey owns Esc pause/resume and cursor capture together. Unlocking
       // again here after its resume left live movement with an unlocked mouse.
       if (!journey && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
       { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
       if (Mouse.current != null && (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame))
       { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
       if (Cursor.lockState != CursorLockMode.Locked) return;
       float mouseX = player.LookInput.x * mouseSensitivity * .0002f;
       float mouseY = player.LookInput.y * mouseSensitivity * .0002f;
 
       //control rotation around x axis (Look up and down)
       xRotation -= mouseY;
 
       //we clamp the rotation so we cant Over-rotate (like in real life)
       xRotation = Mathf.Clamp(xRotation, -90f, 90f);
 
       //control rotation around y axis (Look up and down)
       player.transform.Rotate(Vector3.up, mouseX, Space.World);
 
       //applying both rotations
       eye.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
 
    }
}
