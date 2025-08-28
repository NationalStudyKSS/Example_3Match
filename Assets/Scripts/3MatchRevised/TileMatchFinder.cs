using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 타일 n개가 연속으로 일치하는지 여부를 확인하는 클래스
/// 단순히 매치된 타일 위치를 반환하는 역할만 수행하기 때문에
/// Monoehaviour일 필요가 없고 필요 시 new로 생성하여 사용
/// </summary>
public class TileMatchFinder 
{
    /// <summary>
    /// 매치된 타일의 col, row값을 리스트로 반환하는 함수
    /// </summary>
    /// <param name="boardSize"></param>
    /// <param name="matchLength"></param>
    /// <param name="allTiles"></param>
    /// <returns></returns>
    public List<Vector2Int> FindMatches(int boardSize, int matchLength, TileRevised[,] allTiles)
    {
        // 반환할 매치된 타일 위치 리스트
        List<Vector2Int> matches = new List<Vector2Int>();

        // 가로 매치 확인
        // 행은 8줄 모두 돌아도됨
        for (int row = 0; row < boardSize; row++)
        {
            // 열은 3칸 매치를 확인해야 하므로 6까지만 돌아야함(그래야 6,7,8 3칸 매치 확인 가능)
            for (int col = 0; col <= boardSize - matchLength; col++)
            {
                // 현재 타일을 확인하기 위해 타일 객체를 하나 생성하여 현재 타일을 할당
                TileRevised currentTile = allTiles[row, col];

                // null 체크
                if (currentTile == null) continue;

                // 3칸 매치를 확인하기 위한 카운트 변수
                int matchCount = 1;

                // 이번 루프에서 매치된 타일 위치를 저장할 리스트
                // 이번 루프에서 chLength(3) 이상 매치되면 matches 리스트에 추가될 예정
                // 만약 3칸 매치가 안되면 버려짐(GC가 알아서 처리)
                List<Vector2Int> currentMatch = new List<Vector2Int> { new Vector2Int(row, col) };

                // 현재 타일과 오른쪽 타일 2칸을 비교하여 매치되는지 확인
                for (int i = 1; i < matchLength; i++)
                {
                    // 오른쪽 타일이 null이 아니고, 현재 타일과 타입이 같다면
                    if (allTiles[row, col + i] != null && allTiles[row, col + i].TileType == currentTile.TileType)
                    {
                        // 매치 카운트 하나 증가
                        matchCount++;
                        // 이번 루프에서 매치된 타일 위치 리스트에 추가
                        currentMatch.Add(new Vector2Int(row, col + i));
                    }
                    // 매치가 끊기면 반복문 탈출
                    else
                    {
                        break;
                    }
                }

                // 3칸 이상 매치되었으면 matches 리스트에 이번 루프에서 매치된 타일 위치 리스트를 추가
                if (matchCount >= matchLength)
                {
                    matches.AddRange(currentMatch);
                }
            }
        }

        // 세로 매치 확인
        for (int col = 0; col < boardSize; col++)
        {
            for (int row = 0; row <= boardSize - matchLength; row++)
            {
                TileRevised currentTile = allTiles[row, col];
                if (currentTile == null) continue;

                int matchCount = 1;
                List<Vector2Int> currentMatch = new List<Vector2Int> { new Vector2Int(row, col) };

                for (int i = 1; i < matchLength; i++)
                {
                    if (allTiles[row + i, col] != null && allTiles[row + i, col].TileType == currentTile.TileType)
                    {
                        matchCount++;
                        currentMatch.Add(new Vector2Int(row + i, col));
                    }
                    else
                    {
                        break;
                    }
                }
                if (matchCount >= matchLength)
                {
                    matches.AddRange(currentMatch);
                }
            }
        }

        return matches.Distinct().ToList();
    }
}
