using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public enum TileType
{
    Red,
    Orange,
    Yellow,
    Green,
    Blue,
    Purple,
    Horizontal,
    Vertical,
    Bomb,
    Count, // 타일 종류 개수
}

/// <summary>
/// 타일 개별 객체 클래스
/// 데이터를 담당하는 Model 역할과
/// 사용자 입력을 처리하는 Controller 역할을 동시에 수행
/// </summary>
[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class TileRevised : MonoBehaviour, IPointerClickHandler
{
    [Header("Tile Info")]
    [SerializeField] int _row;
    [SerializeField] int _col;
    [SerializeField] SpriteRenderer _spriteRenderer;
    [SerializeField] TileType _tileType;

    public int Row => _row;
    public int Col => _col;
    public Sprite Sprite => _spriteRenderer.sprite;
    public TileType TileType => _tileType;

    public event Action<TileRevised> OnTileClicked;

    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// 초기화 시 Tile을 설정하는 함수
    /// </summary>
    /// <param name="row"></param>
    /// <param name="col"></param>
    /// <param name="type"></param>
    /// <param name="sprite"></param>
    public void SetTile(int row, int col, TileType type, Sprite sprite)
    {
        _row = row;
        _col = col;
        _tileType = type;
        _spriteRenderer.sprite = sprite;
        gameObject.name = $"{type} ({row}, {col})";
    }

    /// <summary>
    /// Tile의 위치를 설정하는 함수
    /// </summary>
    /// <param name="row"></param>
    /// <param name="col"></param>
    public void SetPosition(int row, int col)
    {
        _row = row;
        _col = col;
        gameObject.name = $"{_tileType} ({row}, {col})";
    }

    /// <summary>
    /// 타일 선택 시 색상 변경 및 애니메이션 효과
    /// </summary>
    /// <param name="isSelected"></param>
    public void TileSelected(bool isSelected)
    {
        _spriteRenderer.color = isSelected ? Color.green : Color.white;

        if (isSelected)
        {
            transform.DOScale(1.2f, 0.2f).SetEase(Ease.OutBack).OnComplete(() => { transform.localScale = new Vector3(1f, 1f, 1f); });
        }

        // 사운드 및 이펙트 처리
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnTileClicked?.Invoke(this);
    }
}
