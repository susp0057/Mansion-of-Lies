using UnityEngine;

public class DoorController : MonoBehaviour
{
    // ตำแหน่งที่ประตูเปิดเต็มที่ (กำหนดใน Inspector)
    public Vector3 OpenPosition = new Vector3(0, 90f, 0);
    // ความเร็วในการเปิด/ปิดประตู
    public float Speed = 2f;

    private Vector3 closedPosition;
    private bool isOpened = false;

    void Start()
    {
        // เก็บตำแหน่งเริ่มต้นของประตูไว้เป็นตำแหน่งปิด
        closedPosition = transform.localEulerAngles;
    }

    void Update()
    {
        // กำหนดเป้าหมายการหมุน (Rotation)
        Vector3 target = isOpened ? OpenPosition : closedPosition;

        // ค่อยๆ หมุนประตูไปยังตำแหน่งเป้าหมาย
        transform.localEulerAngles = Vector3.Lerp(
            transform.localEulerAngles,
            target,
            Time.deltaTime * Speed
        );
    }

    // --- เมธอดสาธารณะสำหรับสั่งเปิดประตู ---
    public void OpenDoor()
    {
        isOpened = true;
    }

    // --- เมธอดสาธารณะสำหรับสั่งปิดประตู ---
    public void CloseDoor()
    {
        isOpened = false;
    }
}