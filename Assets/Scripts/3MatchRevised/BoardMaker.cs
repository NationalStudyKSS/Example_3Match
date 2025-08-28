using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 보드를 생성하는 클래스
/// </summary>
public class BoardMaker : MonoBehaviour
{
    [Header("Board Model")]
    [SerializeField] GameObject _tilePrefab;
    [SerializeField] Sprite[] _tileSprites;
    [SerializeField] int _boardSize = 8;
    [SerializeField] int _minMatchLength = 3;

    // 보드에 있는 전체 타일 객체를 저장하는 2D 배열
    TileRevised[,] _allTiles;

    // 타일 매치 찾기 클래스
    TileMatchFinder _tileMatchFinder = new();

    public int BoardSize => _boardSize;
    public int MinMatchLength => _minMatchLength;
    public TileRevised[,] AllTiles => _allTiles;

    /// <summary>
    /// BoardMaker 초기화 함수
    /// </summary>
    public void Initialize()
    {
        // 보드 크기에 맞춰 2D 배열 생성
        _allTiles = new TileRevised[_boardSize, _boardSize];

        // 보드 생성 함수 호출
        CreateBoard();
    }

    /// <summary>
    /// 보드 생성 함수
    /// </summary>
    public void CreateBoard()
    {
        // 기존에 생성된 타일이 있으면 모두 삭제
        if (_allTiles != null)
        {
            foreach (var tile in _allTiles)
            {
                if (tile != null)
                {
                    Destroy(tile.gameObject);
                }
            }
        }

        // 보드 크기만큼 타일 생성
        for (int row = 0; row < _boardSize; row++)
        {
            for (int col = 0; col < _boardSize; col++)
            {
                CreateTile(row, col);
            }
        }

        // 생성된 타일들 중에 3개 이상 매치되는 타일이 있으면 모두 삭제하고 다시 생성
        while (_tileMatchFinder.FindMatches(_boardSize, _minMatchLength, _allTiles).Count > 0)
        {
            foreach (TileRevised tile in _allTiles)
            {
                if (tile != null)
                {
                    Destroy(tile.gameObject);
                }
            }

            for (int row = 0; row < _boardSize; row++)
            {
                for (int col = 0; col < _boardSize; col++)
                {
                    CreateTile(row, col);
                }
            }
        }
    }

    /// <summary>
    /// 타일 생성 함수
    /// </summary>
    /// <param name="row">이 타일이 생성될 행</param>
    /// <param name="col">이 타일이 생성될 열</param>
    public void CreateTile(int row, int col)
    {
        // 타일 프리팹을 보드의 (col, row) 위치에 생성
        Vector2 tilePosition = new Vector2(col - _boardSize / 2f + 0.5f, row - _boardSize / 2f + 1.5f);
        // tilePosition에 빈 게임 오브젝트 생성
        GameObject newTileGO = Instantiate(_tilePrefab, tilePosition, Quaternion.identity, transform);
        // TileRevised 컴포넌트 가져오기
        TileRevised newTile = newTileGO.GetComponent<TileRevised>();

        // 스프라이트 개수 기준으로 랜덤 인덱스 생성
        int randomTypeIndex = Random.Range(0, _tileSprites.Length);

        // 랜덤한 인덱스를 이용해 타일 설정
        newTile.SetTile(row, col, (TileType)randomTypeIndex, _tileSprites[randomTypeIndex]);

        // 생성된 타일을 2D 배열에 저장
        _allTiles[row, col] = newTile;
    }

    /// <summary>
    /// 타일 제거 함수
    /// </summary>
    /// <param name="positions"></param>
    public void DestroyTiles(List<Vector2Int> positions)
    {
        foreach (var pos in positions)
        {
            if (_allTiles[pos.x, pos.y] != null)
            {
                Destroy(_allTiles[pos.x, pos.y].gameObject);
                _allTiles[pos.x, pos.y] = null;
            }
        }
    }
}
