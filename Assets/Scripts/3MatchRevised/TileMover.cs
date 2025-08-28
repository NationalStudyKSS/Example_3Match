using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 타일의 이동을 담당하는 클래스
/// </summary>
public class TileMover : MonoBehaviour
{
    /// <summary>
    /// 타일을 부드럽게 이동시키는 코루틴
    /// </summary>
    /// <param name="tile">이동시킬 타일 객체</param>
    /// <param name="targetPos">이동시키려는 좌표값</param>
    /// <param name="duration">이동에 걸리는 시간</param>
    /// <returns></returns>
    public IEnumerator MoveTile(TileRevised tile, Vector3 targetPos, float duration)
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

    /// <summary>
    /// 두 타일의 위치 및 데이터를 교환하는 함수
    /// </summary>
    /// <param name="allTiles">보드에 있는 모든 타일객체의 2차원 배열</param> 
    /// <param name="tileA">교환하려는 타일1</param>
    /// <param name="tileB">교환하려는 타일2</param>
    /// <param name="duration">교환에 걸리는 시간</param>
    /// <returns></returns>
    //public IEnumerator SwapTiles(TileRevised[,] allTiles, TileRevised tileA, TileRevised tileB, float duration)
    //{
    //    allTiles[tileA.Row, tileA.Col] = tileB;
    //    allTiles[tileB.Row, tileB.Col] = tileA;

    //    //int tempRow = tileA.Row;
    //    //int tempCol = tileA.Col;

    //    //tileA.SetTile(tileB.Row, tileB.Col, tileA.TileType, tileA.Sprite);
    //    //tileB.SetTile(tempRow, tempCol, tileB.TileType, tileB.Sprite);

    //    // 두 타일의 현재 위치를 저장
    //    Vector3 posA = tileA.transform.position;
    //    Vector3 posB = tileB.transform.position;

    //    // 두 타일을 각각 이동시키는 코루틴 시작
    //    StartCoroutine(MoveTile(tileA, posB, duration));
    //    StartCoroutine(MoveTile(tileB, posA, duration));

    //    yield return new WaitForSeconds(duration);
    //}

    public IEnumerator SwapTiles(TileRevised[,] allTiles, TileRevised tileA, TileRevised tileB, float duration)
    {
        // 두 타일의 현재 위치를 저장
        Vector3 posA = tileA.transform.position;
        Vector3 posB = tileB.transform.position;

        // 두 타일를 동시에 이동
        Coroutine moveA = StartCoroutine(MoveTile(tileA, posB, duration));
        Coroutine moveB = StartCoroutine(MoveTile(tileB, posA, duration));

        // 이동이 끝날 때까지 대기
        yield return moveA;
        yield return moveB;

        // ----- 로직적인 부분 -----
        // 임시로 타일 A의 데이터를 저장
        int tempRow = tileA.Row;
        int tempCol = tileA.Col;
        TileType tempType = tileA.TileType;
        Sprite tempSprite = tileA.Sprite;

        // 타일 A와 B의 데이터를 교환
        tileA.SetTile(tileB.Row, tileB.Col, tileB.TileType, tileB.Sprite);
        tileB.SetTile(tempRow, tempCol, tempType, tempSprite);

        // 배열 업데이트
        allTiles[tileA.Row, tileA.Col] = tileA;
        allTiles[tileB.Row, tileB.Col] = tileB;
    }


    /// <summary>
    /// 보드에 빈 공간이 생겼을 때, 위에 있는 타일들이 빈 공간으로 떨어지도록 하는 함수
    /// </summary>
    /// <param name="fallCounts">각 타일별로 떨어져야 할 칸을 담는 딕셔너리</param>
    /// <param name="boardSize">보드의 사이즈</param>
    /// <param name="duration">떨어지는데 걸리는 시간</param>
    public void DropTiles(TileRevised[,] allTiles, Dictionary<TileRevised, int> fallCounts, int boardSize, float duration)
    {
        fallCounts = FallCount(allTiles, boardSize);

        // 딕셔너리를 순회하면서
        foreach (var kvp in fallCounts)
        {
            // 지역 변수에 타일 객체 저장
            TileRevised tile = kvp.Key;

            // 지역 변수에 타일이 떨어져야 하는 칸 수 저장
            int fallCount = kvp.Value;

            // 이전의 위치를 빈 칸으로 설정
            allTiles[tile.Row, tile.Col] = null;

            // 타일의 새로운 행 위치 계산
            int newRow = tile.Row - fallCount;

            // 타일의 데이터를 새로운 행 위치로 업데이트
            tile.SetTile(newRow, tile.Col, tile.TileType, tile.Sprite);

            // 타일의 목표 위치 계산
            Vector3 targetPos = new(tile.Col - boardSize / 2f + 0.5f, newRow - boardSize / 2f + 1.5f, 0);

            // 타일을 부드럽게 이동시키는 코루틴 시작
            StartCoroutine(MoveTile(tile, targetPos, duration));
        }
    }

    /// <summary>
    /// 각 타일이 몇 칸 떨어져야하는지 계산하는 함수
    /// </summary>
    /// <param name="alltiles">보드에 있는 모든 타일객체의 2차원 배열</param>
    /// <param name="boardSize">보드의 크기</param>
    /// <returns>각 타일마다 몇칸씩 떨어져야 하는지에 대한 딕셔너리</returns>
    public Dictionary<TileRevised, int> FallCount(TileRevised[,] alltiles, int boardSize)
    {
        // 각 타일마다 몇 칸씩 떨어져야 하는지에 대한 딕셔너리 생성
        Dictionary<TileRevised, int> fallCounts = new Dictionary<TileRevised, int>();

        // 모든 열을 돌기 위한 반복문
        for (int col = 0; col < boardSize; col++)
        {
            // 각 열에서 빈 칸의 개수를 세기 위한 변수
            int emptyCount = 0;

            // 각 행을 돌기 위한 반복문
            for (int row = 0; row < boardSize; row++)
            {
                // 현재 칸이 빈 칸이면 빈 칸 개수 증가
                if (alltiles[row, col] == null)
                {
                    emptyCount++;
                }
                // 현재 칸이 빈 칸이 아니고, 빈 칸 개수가 0보다 크면
                else if (alltiles[row, col] != null && emptyCount > 0)
                {
                    // 현재 타일과 떨어져야 하는 칸 수를 딕셔너리에 추가
                    fallCounts[alltiles[row, col]] = emptyCount;
                }
            }
        }

        // 딕셔너리 반환
        return fallCounts;
    }
}
