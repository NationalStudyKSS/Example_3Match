using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 보드에 보여지는 UI 요소들을 관리하는 클래스입니다.
/// </summary>
public class BoardView : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] Text _scoreText;
    [SerializeField] Text _messageText;
    [SerializeField] Button _restartButton;

    [SerializeField] string _startMessage = "퍼즐 게임을 시작합니다.";

    public event Action OnRestartButtonClicked;

    public void Initialize()
    {
        SetScoreText(0);
        SetMessage(_startMessage);

        if (_restartButton != null)
        {
            _restartButton.onClick.AddListener(RestartButtonClicked);
        }
    }

    /// <summary>
    /// 보드에 보여지는 점수를 갱신하는 함수
    /// </summary>
    /// <param name="score"></param>
    public void SetScoreText(int score)
    {
        if (_scoreText != null)
        {
            _scoreText.text = $"Score: {score}";
        }
    }

    /// <summary>
    /// 보드에 보여지는 게임 메시지를 설정하는 함수
    /// </summary>
    /// <param name="msg"></param>
    public void SetMessage(string msg)
    {
        if (_messageText != null)
        {
            _messageText.text = msg;
        }
    }

    /// <summary>
    /// 재시작 버튼을 클릭했을 때 호출되는 함수
    /// </summary>
    void RestartButtonClicked()
    {
        OnRestartButtonClicked?.Invoke();
    }
}
