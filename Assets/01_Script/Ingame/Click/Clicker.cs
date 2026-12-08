using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// 화면을 누른 자리의 카피바라를 찾아 때리는 클래스.
public class Clicker : MonoBehaviour
{
    private void Update()
    {
        // 포인터가 없거나 이번 프레임에 누르지 않았으면 끝낸다.
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame)
        {
            return;
        }

        // 출석 창 같은 UI 위를 눌렀으면 뒤의 카피바라는 맞지 않는다.
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        // 누른 화면 좌표를 월드 좌표로 바꾼다.
        Vector2 screenPosition = pointer.position.ReadValue();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        // 그 자리의 Collider2D를 찾는다.
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider == null)
        {
            return;
        }

        // Capybara가 붙어 있으면 누른 자리에 클릭 파워만큼 때린다.
        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            capybara.Hit(new ClickInfo(UpgradeManager.Instance.ClickPower, worldPosition, ClickType.Manual));
        }
    }
}
