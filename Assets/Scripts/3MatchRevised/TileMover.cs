using System.Collections;
using UnityEngine;

/// <summary>
/// 타일의 이동을 담당하는 클래스
/// </summary>
public class TileMover : MonoBehaviour
{
    TileRevised _tempTile = new TileRevised();

    /// <summary>
    /// 타일을 부드럽게 이동시키는 코루틴
    /// </summary>
    /// <param name="tile">이동시킬 타일 객체</param>
    /// <param name="targetPos">이동시키려는 좌표값</param>
    /// <param name="duration">이동에 걸리는 시간</param>
    /// <returns></returns>
    IEnumerator MoveTile(TileRevised tile, Vector3 targetPos, float duration)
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
    /// <param name="tileA">교환하려는 타일1</param>
    /// <param name="tileB">교환하려는 타일2</param>
    /// <param name="duration">교환에 걸리는 시간</param>
    /// <returns></returns>
    IEnumerator SwapTiles(TileRevised tileA, TileRevised tileB, float duration)
    {
        // 두 타일의 현재 위치를 저장
        Vector3 posA = tileA.transform.position;
        Vector3 posB = tileB.transform.position;

        // 임시로 타일 A의 데이터를 저장
        int tempRow = tileA.Row;
        int tempCol = tileA.Col;
        TileType tempType = tileA.TileType;
        Sprite tempSprite = tileA.Sprite;

        // 타일 A에 타일 B의 데이터 할당
        tileA.SetTile(tileB.Row, tileB.Col, tileB.TileType, tileB.Sprite);

        // 타일 B에 임시로 저장한 타일 A의 데이터 할당
        tileB.SetTile(tempRow, tempCol, tempType, tempSprite);

        // 두 타일을 각각 이동시키는 코루틴 시작
        yield return StartCoroutine(MoveTile(tileA, posB, duration));
        yield return StartCoroutine(MoveTile(tileB, posA, duration));
    }
}
