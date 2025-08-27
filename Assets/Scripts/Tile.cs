using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Tile : MonoBehaviour, IPointerClickHandler
{
    [Header("ReadOnly")]
    [SerializeField] string _tileType;
    [SerializeField] int _row;
    [SerializeField] int _col;
    [SerializeField] SpriteRenderer _spriteRenderer;

    public string TileType => _tileType;
    public int Row => _row;
    public int Col => _col;

    public static event Action<Tile> OnTileClicked;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetTile(int row, int col, string type, Sprite sprite)
    {
        _row = row;
        _col = col;
        _tileType = type;
        _spriteRenderer.sprite = sprite;
        gameObject.name = $"{type} ({row}, {col})";
    }

    public void UpdateSprite(Sprite sprite)
    {
        _spriteRenderer.sprite = sprite;
    }

    public void ToggleSelection(bool isSelected)
    {
        _spriteRenderer.color = isSelected ? Color.green : Color.white;

        if(isSelected)
        {
            transform.DOScale(1.2f, 0.2f).SetEase(Ease.OutBack).OnComplete(() => { transform.localScale = new Vector3(0.5f, 0.5f, 0.5f); });
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("마우스 클릭됨");
        OnTileClicked?.Invoke(this);
    }
}
