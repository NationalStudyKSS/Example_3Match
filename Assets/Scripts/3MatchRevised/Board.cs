using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 보드 클래스
/// </summary>
public class Board : MonoBehaviour
{
    [Header("Component References")]
    [SerializeField] TileMover _tileMover;
   
    [SerializeField] BoardMaker _boardMaker;
    [SerializeField] BoardView _boardView;

    [SerializeField] float _moveDuration = 0.2f;
    [SerializeField] float _swapDuration = 0.3f;

    // 타일 매치 찾기 클래스
    TileMatchFinder _tileMatchFinder = new TileMatchFinder();

    [Header("ReadOnly")]
    [SerializeField] TileRevised _selectedTile = null;      // 현재 선택된 타일
    [SerializeField] int _score = 0;                        // 현재 점수
    [SerializeField] bool _isProcessing = false;            // 타일 이동 및 매치 처리 중인지 여부

    private void Start()
    {
        _boardMaker.Initialize();
        _boardView.Initialize();

        foreach(var tile in _boardMaker.AllTiles)
        {
            tile.OnTileClicked += HandleTileClick;
        }

        _boardView.OnRestartButtonClicked += ResetGame;
    }

    /// <summary>
    /// 타일을 클릭했을 때 호출되는 함수
    /// </summary>
    /// <param name="clickedTile">클릭한 타일</param>
    void HandleTileClick(TileRevised clickedTile)
    {
        // 이미 타일을 움직이는 중이면 무시
        if (_isProcessing) return;

        // 만약 아직 선택된 타일이 없으면
        if (_selectedTile == null)
        {
            // 지금 선택한 타일을 선택된 타일로 설정
            _selectedTile = clickedTile;
            _selectedTile.TileSelected(true);
            _boardView.SetMessage("두번째 타일을 선택하세요.");
        }

        // 이미 선택된 타일이 있으면
        else
        {
            // 같은 타일을 선택했으면 선택 해제
            if (clickedTile == _selectedTile)
            {
                _selectedTile.TileSelected(false);
                _selectedTile = null;
                _boardView.SetMessage("같은 타일을 선택하셨습니다. 다시 선택해주세요.");
                return;
            }
        }

        // 선택된 타일과 클릭한 타일이 인접해 있는지 확인(Col은 같은데 Row가 1 차이나거나, Row는 같은데 Col이 1 차이나는 경우)
        bool isAdjacent = (Mathf.Abs(clickedTile.Row - _selectedTile.Row) == 1 && clickedTile.Col == _selectedTile.Col) ||
                          (Mathf.Abs(clickedTile.Col - _selectedTile.Col) == 1 && clickedTile.Row == _selectedTile.Row);

        // 인접해 있으면 타일 교환 시도
        if (isAdjacent)
        {
            StartCoroutine(SwapTilesRoutine(_selectedTile, clickedTile));
        }

        // 인접해 있지 않으면 선택된 타일을 클릭한 타일로 변경
        else
        {
            _selectedTile.TileSelected(false);
            _selectedTile = clickedTile;
            _selectedTile.TileSelected(true);
            _boardView.SetMessage("인접한 타일을 선택해주세요.");
        }
    }

    IEnumerator SwapTilesRoutine(TileRevised tile1, TileRevised tile2)
    {
        // 현재 타일 교환 중임을 표시하기 위한 bool 변수 true로 설정
        _isProcessing = true;

        _boardView.SetMessage("타일 교환 중...");

        yield return StartCoroutine(_tileMover.SwapTiles(_boardMaker.AllTiles, tile1, tile2, _swapDuration));
        
        List<Vector2Int> matches = _tileMatchFinder.FindMatches(_boardMaker.BoardSize, _boardMaker.MinMatchLength, _boardMaker.AllTiles);

        // 만약 발견된 매치가 있으면
        if (matches.Count > 0)
        {
            // 매치 처리
            _boardView.SetMessage("매치 발견! 타일 제거 중...");

            StartCoroutine(TileMatched(matches));
        }

        else
        {
            // 원상 복귀
            _boardView.SetMessage("매치 없음, 원상 복귀 중...");

            yield return StartCoroutine(_tileMover.SwapTiles(_boardMaker.AllTiles, tile1, tile2, _swapDuration));

            _boardView.SetMessage("타일 교환 취소, 매치 없음");
        }

        // 선택 초기화
        _isProcessing = false;
        _selectedTile.TileSelected(false);
        _selectedTile = null;

        yield return null;
    }

    /// <summary>
    /// 타일이 매치되었을 때 실행될 함수
    /// </summary>
    /// <param name="matchedTiles"></param>
    IEnumerator TileMatched(List<Vector2Int> matchedTiles)
    {
        do
        {
            if (matchedTiles.Count == 0) break;

            // 점수 추가
            _score += matchedTiles.Count * 10; // 매치된 타일 개수에 비례하여 점수 추가

            _boardView.SetScoreText(_score);

            // 매치된 타일 제거
            _boardMaker.DestroyTiles(matchedTiles);

            // 떨어져야 하는 타일 개수 계산
            Dictionary<TileRevised, int> fallCount = new Dictionary<TileRevised, int>();
            fallCount = _tileMover.FallCount(_boardMaker.AllTiles, _boardMaker.BoardSize);

            // 타일 낙하
            _tileMover.DropTiles(_boardMaker.AllTiles, fallCount, _boardMaker.BoardSize, _moveDuration);

            // 빈칸 채우기
            FillEmptySpaces();

            matchedTiles = _tileMatchFinder.FindMatches(_boardMaker.BoardSize, _boardMaker.MinMatchLength, _boardMaker.AllTiles);
            if (matchedTiles.Count > 0)
            {
                _boardView.SetMessage("연속 매치 발견!");
            }

            yield return null; // 다음 프레임까지 대기

        } while (true);
    }

    void FillEmptySpaces()
    {
        for (int col = 0; col < _boardMaker.BoardSize; col++)
        {
            for (int row = 0; row < _boardMaker.BoardSize; row++)
            {
                if (_boardMaker.AllTiles[row, col] == null)
                {
                    _boardMaker.CreateTile(row, col);
                }
            }
        }
    }

    /// <summary>
    /// 게임 초기화 시 실행될 함수
    /// </summary>
    public void ResetGame()
    {
        // 기존 타일 클릭 이벤트 해제
        foreach (var tile in _boardMaker.AllTiles)
        {
            tile.OnTileClicked -= HandleTileClick;
        }

        _selectedTile = null;
        _score = 0;
        _boardView.SetScoreText(_score);
        _boardView.SetMessage("게임이 재시작되었습니다.");

        _boardMaker.CreateBoard();

        // 새로 생성된 타일 클릭 이벤트 등록
        foreach (var tile in _boardMaker.AllTiles)
        {
            tile.OnTileClicked += HandleTileClick;
        }
    }
}
