using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI.Table;

public class BoardManager : MonoBehaviour
{
    public const int BOARD_SIZE = 8;    // 8x8 board
    public const int MATCH_LENGTH = 3;
    public const float SWAP_DURATION = 0.3f;

    [Header("Game Settings")]
    [SerializeField] GameObject _tilePrefab;
    [SerializeField] Sprite[] _tileSprites;

    [Header("UI Elements")]
    [SerializeField] Text _scoreText;
    [SerializeField] Text _messageText;
    [SerializeField] Button _restartButton;
    
    Tile[,] _allTiles;

    [Header("ReadOnly")]
    [SerializeField] Tile _selectedTile = null;
    [SerializeField] int _score = 0;
    [SerializeField] bool _isProcessing = false;

    private void Awake()
    {
        _allTiles = new Tile[BOARD_SIZE, BOARD_SIZE];
    }

    private void Start()
    {
        InitializeBoard();
        UpdateScoreText();
        SetMessage("게임 시작!");
        
        Tile.OnTileClicked += HandleTileClick;

        if (_restartButton != null)
        {
            _restartButton.onClick.AddListener(ResetGame);
        }
    }

    void InitializeBoard()
    {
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

        for (int row = 0; row < BOARD_SIZE; row++)
        {
            for (int col = 0; col < BOARD_SIZE; col++)
            {
                CreateTile(row, col);
            }
        }

        while (FindMatches().Count > 0)
        {
            foreach (Tile tile in _allTiles)
            {
                if (tile != null)
                {
                    Destroy(tile.gameObject);
                }
            }

            for (int row = 0; row < BOARD_SIZE; row++)
            {
                for (int col = 0; col < BOARD_SIZE; col++)
                {
                    CreateTile(row, col);
                }
            }
        }
    }

    //void InitializeBoard()
    //{
    //    if (_allTiles != null)
    //    {
    //        foreach (var tile in _allTiles)
    //        {
    //            if (tile != null)
    //            {
    //                Destroy(tile.gameObject);
    //            }
    //        }
    //    }

    //    int maxAttempts = 100; // 무한 루프 방지
    //    int attempt = 0;

    //    do
    //    {
    //        for (int row = 0; row < BOARD_SIZE; row++)
    //        {
    //            for (int col = 0; col < BOARD_SIZE; col++)
    //            {
    //                CreateTile(row, col);
    //            }
    //        }

    //        attempt++;
    //        if (attempt > maxAttempts)
    //        {
    //            Debug.LogError("보드 초기화 중 매치 없는 보드를 만들 수 없습니다.");
    //            break;
    //        }

    //        if (FindMatches().Count > 0)
    //        {
    //            foreach (Tile tile in _allTiles)
    //            {
    //                if (tile != null)
    //                {
    //                    Destroy(tile.gameObject);
    //                }
    //            }
    //        }
    //    } while (FindMatches().Count > 0);
    //}

    void CreateTile(int row, int col)
    {
        Vector2 tilePosition = new Vector2(col - BOARD_SIZE / 2f + 0.5f, row - BOARD_SIZE / 2f + 1.5f);
        GameObject newTileGO = Instantiate(_tilePrefab, tilePosition, Quaternion.identity, transform);
        Tile newTile = newTileGO.GetComponent<Tile>();

        int randomTypeIndex = Random.Range(0, _tileSprites.Length);
        newTile.SetTile(row, col, _tileSprites[randomTypeIndex].name, _tileSprites[randomTypeIndex]);
        _allTiles[row, col] = newTile;
    }

    void HandleTileClick(Tile clickedTile)
    {
        //Debug.Log($"HandleTileClick : {clickedTile.gameObject.name}");
        if(_isProcessing) return;

        if (_selectedTile == null)
        {
            _selectedTile = clickedTile;
            _selectedTile.ToggleSelection(true);
            SetMessage("두번째 타일을 선택하세요.");
        }
        else
        {
            if(clickedTile == _selectedTile)
            {
                _selectedTile.ToggleSelection(false);
                _selectedTile = null;
                SetMessage("다시 선택해주세요.");
                return;
            }
        }

        bool isAdjacent = (Mathf.Abs(clickedTile.Row - _selectedTile.Row) == 1 && clickedTile.Col == _selectedTile.Col) ||
                          (Mathf.Abs(clickedTile.Col - _selectedTile.Col) == 1 && clickedTile.Row == _selectedTile.Row);

        if (isAdjacent)
        {
            StartCoroutine(SwapAndProcessMatches(_selectedTile, clickedTile));
        }

        else
        {
            _selectedTile.ToggleSelection(false);
            _selectedTile = clickedTile;
            _selectedTile.ToggleSelection(true);
            SetMessage("다음 타일을 선택하세요.");
        }
    }

    IEnumerator SwapAndProcessMatches(Tile tile1, Tile tile2)
    {
        _isProcessing = true;
        SetMessage("타일 교환 중...");

        _allTiles[tile1.Row, tile1.Col] = tile2;
        _allTiles[tile2.Row, tile2.Col] = tile1;

        int tempRow = tile1.Row;
        int tempCol = tile1.Col;

        tile1.SetTile(tile2.Row, tile2.Col, tile1.TileType, tile1.GetComponent<SpriteRenderer>().sprite);
        tile2.SetTile(tempRow, tempCol, tile2.TileType, tile2.GetComponent<SpriteRenderer>().sprite);

        Vector3 pos1 = tile1.transform.position;
        Vector3 pos2 = tile2.transform.position;

        yield return StartCoroutine(MoveTile(tile1, pos2, SWAP_DURATION));
        yield return StartCoroutine(MoveTile(tile2, pos1, SWAP_DURATION));

        List<Vector2Int> matches = FindMatches();

        if (matches.Count > 0)
        {
            // 매치 처리
            SetMessage("매치 발견! 타일 제거 중...");

            StartCoroutine(ProcessMatchesRoutine());
        }

        else
        {
            // 원상 복귀
            SetMessage("매치 없음, 원상 복귀 중...");
            _allTiles[tile1.Row, tile1.Col] = tile1;
            _allTiles[tile2.Row, tile2.Col] = tile2;

            tempRow = tile1.Row;
            tempCol = tile1.Col;

            tile1.SetTile(tile2.Row, tile2.Col, tile1.TileType, tile1.GetComponent<SpriteRenderer>().sprite);
            tile2.SetTile(tempRow, tempCol, tile2.TileType, tile2.GetComponent<SpriteRenderer>().sprite);

            yield return StartCoroutine(MoveTile(tile1, pos1, SWAP_DURATION));
            yield return StartCoroutine(MoveTile(tile2, pos2, SWAP_DURATION));

            SetMessage("타일 교환 취소, 매치 없음");
        }

        // 선택 초기화
        _isProcessing = false;
        _selectedTile.ToggleSelection(false);
        _selectedTile = null;

        yield return null;
    }

    IEnumerator MoveTile(Tile tile, Vector3 targetPos, float duration)
    {
        float timer = 0;
        Vector3 startPos = tile.transform.position;

        while (timer < duration)
        {
            tile.transform.position = Vector3.Lerp(startPos, targetPos, timer / duration);
            timer += Time.deltaTime;
            yield return null;
        }

        tile.transform.position = targetPos;
    }

    List<Vector2Int> FindMatches()
    {
        List<Vector2Int> matches = new List<Vector2Int>();

        // 가로 매치 확인
        for (int row = 0; row < BOARD_SIZE; row++)
        {
            for (int col = 0; col <= BOARD_SIZE - MATCH_LENGTH; col++)
            {
                Tile currentTile = _allTiles[row, col];
                if (currentTile == null) continue;

                int matchCount = 1;
                List<Vector2Int> currentMatch = new List<Vector2Int> { new Vector2Int(row, col) };

                for (int i = 1; i < MATCH_LENGTH; i++)
                {
                    if (_allTiles[row, col + i] != null && _allTiles[row, col + i].TileType == currentTile.TileType)
                    {
                        matchCount++;
                        currentMatch.Add(new Vector2Int(row, col + i));
                    }
                    else
                    {
                        break;
                    }
                }

                if (matchCount >= MATCH_LENGTH)
                {
                    matches.AddRange(currentMatch);
                }
            }
        }

        // 세로 매치 확인
        for(int col = 0; col < BOARD_SIZE; col++)
        {
            for(int row = 0; row <= BOARD_SIZE - MATCH_LENGTH; row++)
            {
                Tile currentTile = _allTiles[row, col];
                if (currentTile == null) continue;

                int matchCount = 1;
                List<Vector2Int> currentMatch = new List<Vector2Int> { new Vector2Int(row, col) };

                for(int i = 1; i < MATCH_LENGTH; i++)
                {
                    if(_allTiles[row + i, col] != null && _allTiles[row + i, col].TileType == currentTile.TileType)
                    {
                        matchCount++;
                        currentMatch.Add(new Vector2Int(row + i, col));
                    }
                    else
                    {
                        break;
                    }
                }
                if(matchCount >= MATCH_LENGTH)
                {
                    matches.AddRange(currentMatch);
                }
            }
        } 

        return matches.Distinct().ToList();
    }

    /// <summary>
    /// 매치 제거 -> 타일 낙하 -> 빈칸 채우기 -> 매치 확인 반복
    /// </summary>
    /// <returns></returns>
    IEnumerator ProcessMatchesRoutine()
    {
        List<Vector2Int> matchesFound;

        do
        {
            matchesFound = FindMatches();

            if (matchesFound.Count == 0) break;

            // 매치된 타일 제거
            foreach (var pos in matchesFound)
            {
                if (_allTiles[pos.x, pos.y] != null)
                {
                    Destroy(_allTiles[pos.x, pos.y].gameObject);
                    _allTiles[pos.x, pos.y] = null;
                }
            }

            _score += matchesFound.Count * 10; // 매치된 타일 개수에 비례하여 점수 추가
            UpdateScoreText();
            yield return new WaitForSeconds(0.1f);

            yield return StartCoroutine(DropTilesRoutine());
            yield return new WaitForSeconds(0.1f);

            FillEmptySpaces();
            yield return new WaitForSeconds(0.2f);

            matchesFound = FindMatches();
            if (matchesFound.Count > 0)
            {
                SetMessage("연속 매치 발견!");
                yield return new WaitForSeconds(0.1f);
            }
        } while (true);
        
        yield return null;
    }

    IEnumerator DropTilesRoutine()
    {
        bool anyTileMoved = false;

        for(int col = 0; col < BOARD_SIZE; col++)
        {
            for(int row = 0; row < BOARD_SIZE; row++)
            {
                if(_allTiles[row, col] == null)
                {
                    for(int r_above = row + 1; r_above < BOARD_SIZE; r_above++)
                    {
                        if(_allTiles[r_above, col] != null)
                        {
                            Tile tileToMove = _allTiles[r_above, col];

                            _allTiles[r_above, col] = null;
                            _allTiles[row, col] = tileToMove;

                            tileToMove.SetTile(row, col, tileToMove.TileType, tileToMove.GetComponent<SpriteRenderer>().sprite);

                            Vector2 targetPos = new(col - BOARD_SIZE / 2f + 0.5f, row - BOARD_SIZE / 2f + 1.5f);

                            yield return StartCoroutine(MoveTile(tileToMove, targetPos, SWAP_DURATION));
                            anyTileMoved = true;
                            break; // 한 칸만 이동시키고 다음 칸으로
                        }
                    }
                }
            }
        }

        if(anyTileMoved)
        {
            yield return new WaitForSeconds(0.1f);
        }

        yield return new WaitForSeconds(0.2f);
    }

    void FillEmptySpaces()
    {
        for(int col = 0; col < BOARD_SIZE; col++)
        {
            for(int row = 0; row < BOARD_SIZE; row++)
            {
                if(_allTiles[row, col] == null)
                {
                    CreateTile(row, col);
                }
            }
        }
    }

    void UpdateScoreText()
    {
        if (_scoreText != null)
        {
            _scoreText.text = $"Score: {_score}";
        }
    }

    void SetMessage(string msg)
    {
        if (_messageText != null)
        {
            _messageText.text = msg;
        }
    }

    public void ResetGame()
    {
        _selectedTile = null;
        _score = 0;
        UpdateScoreText();
        SetMessage("새 게임 시작");

        InitializeBoard();
    }
}
