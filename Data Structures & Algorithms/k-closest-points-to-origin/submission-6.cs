public class Solution {
    public int[][] KClosest(int[][] points, int k) {
        QuickSelect(points, 0, points.Length-1, k);
        return points.Take(k).ToArray();
    }

    private void QuickSelect(int[][] points, int start, int end, int k)
    {
        if(start >= end) return;
        
        int partition = Partition(points, start, end);

        if(partition == k) return;
        if(partition < k) QuickSelect(points, partition + 1, end, k);
        else QuickSelect(points, start, partition - 1, k);

    }

    private int Partition(int[][] points, int start, int end)
    {
        int left = start;
        int pivotDistance = Distance(points[end]);

        for(int i = start; i < end; i++)
        {
            if(Distance(points[i]) < pivotDistance)
            {
                Swap(points, left, i);
                left++;
            }
        }

        Swap(points, left, end);
        return left;
    }

    private void Swap(int[][] points, int a, int b)
    {
        int[] temp = points[a];
        points[a] = points[b];
        points[b] = temp;
    }

    private int Distance(int[] p)
    {
        return p[0] * p[0] + p[1] * p[1];
    }

    

}
