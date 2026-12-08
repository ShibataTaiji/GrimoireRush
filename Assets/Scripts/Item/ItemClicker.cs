using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PhotonView))]
public class ItemClicker : MonoBehaviourPun
{
    [SerializeField]
    private Camera _camera;
    [SerializeField]
    private GameObject _missPanel;
    [SerializeField]
    private TextMeshProUGUI _text;
    [SerializeField]
    private PlayerUI[] _playersUI;

    private PlayerUI _myUI;
    private float waitTime = 0;

    void Update()
    {
        if (!InGameManager.Instance.IsClick) return;

        if (waitTime > 0)
        {
            if (!_missPanel.activeSelf)
            {
                _missPanel.SetActive(true);
            }

            waitTime -= Time.deltaTime;
            waitTime = Mathf.Max(0, waitTime);

            _text.text = waitTime.ToString("F2");
            return;
        }

        _missPanel.SetActive(false);
        _myUI.ResetIcon();

        if (!Mouse.current.leftButton.wasPressedThisFrame || waitTime > 0) return;

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector2 worldPos = _camera.ScreenToWorldPoint(screenPos);

        Collider2D hit = Physics2D.OverlapPoint(worldPos);

        if (hit != null && hit.TryGetComponent(out Item item))
        {
            item.Pick();
        }
        else
        {
            WaitValue(0.3f);
        }
    }

    private void Awake()
    {
        SetMyUI();
    }

    private void SetMyUI()
    {
        foreach(var playerUI in _playersUI)
        {
            if(playerUI.Type == InGameManager.Instance.MyType())
            {
                _myUI = playerUI;
                return;
            }
        }
    }

    public void SetWaitTime(float value)
    {
        photonView.RPC(nameof(WaitValue), RpcTarget.Others, value);
    }

    [PunRPC]
    void WaitValue(float value)
    {
        _myUI.NoClicked();
        waitTime = value;
    }
}
