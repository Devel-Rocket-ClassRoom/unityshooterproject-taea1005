using UnityEngine;

public class Wall : MonoBehaviour
{
    public GameObject blockPrefab;
    public Transform blockPoint;
    public int row = 40;
    public int col = 40;
    void Start()
    {
        Vector3 pos = blockPoint.position;
        for(int r = 0; r < row; r++)
        {
            for(int c =0; c < col; c++)
            {
                Instantiate(blockPrefab, pos, blockPoint.rotation);
                pos.x = blockPoint.position.x + c * 1.1f;
                pos.y = r * 1.1f;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
