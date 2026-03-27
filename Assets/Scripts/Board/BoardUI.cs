using UnityEngine;

public class BoardUI : MonoBehaviour
{
    public GameObject redPiece;
    public GameObject yellowPiece;

    public float rowsGap = 138;
    public float colsGap = 194;
    public Vector2 bottomLeftPosition = new Vector3(-582, -282);

    public void PlacePiece(int row, int col, Cell player)
    {
        GameObject prefab;
        if (player == Cell.Red) prefab = redPiece;
        else prefab = yellowPiece;

        GameObject newPiece = Instantiate(prefab, this.transform);

        Vector2 position = bottomLeftPosition + new Vector2(col * colsGap, row * rowsGap);

        newPiece.GetComponent<RectTransform>().anchoredPosition = position;
    }

    public void ClearBoard()
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);
    }
}
