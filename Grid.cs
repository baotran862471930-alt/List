internal class Grid
{
    //1.Attributes
    private int n; //số hàng
    private int m; //số cột
    private int[,] matrix; //mảng 2 chiều biểu diễn lưới
    //2.Properties
    public int N{ get { return n; } set { n = value; } }
    public int M{ get { return m; } set { m = value; } }
    public int[,] Matrix{ get { return matrix; } set { matrix = value; } }
    //3.Constructors
    public Grid(){}
    public Grid(int n, int m)
    {
        matrix = new int[n + 1, m + 1];
    }
    //4.Methods
    public void Read_Grid_FromFile(string fileIn, out int startX, out int startY, out int endX, out int endY)
    {
        StreamReader sr = new StreamReader(fileIn);
        string line1 = sr.ReadLine();
        string[] arr = line1.Trim().Split(' ');
        n = int.Parse(arr[0]);
        m = int.Parse(arr[1]);
        matrix = new int[n + 1, m + 1];

        string line2 = sr.ReadLine();
        arr = line2.Trim().Split(' ');
        startX = int.Parse(arr[0]);
        startY = int.Parse(arr[1]);

        endX = int.Parse(arr[2]);
        endY = int.Parse(arr[3]);

        while(sr.EndOfStream == false)
        {
            string line;
            for(int i = 1; i < matrix.GetLength(0); i++)
            {
                line = sr.ReadLine();
                arr = line.Trim().Split(' ');
                for(int j = 1; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] = int.Parse(arr[j - 1]);
                }
            }
        }
        sr.Close();
    }
    public void Print_Grid()
    {
        for(int i = 1; i < matrix.GetLength(0); i++)
        {
            for(int j = 1; j < matrix.GetLength(1); j++)
            {
                Console.Write(matrix[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
    public List<Tuple<int, int>> BFS_Grid(int startX, int startY, ref bool[,] visited, ref Tuple<int, int>[,] pre)
    {
        Queue<Tuple<int, int>> queue = new Queue<Tuple<int, int>>();
        List<Tuple<int, int>> lstCacDinhDaDuyet = new List<Tuple<int, int>>();

        visited[startX, startY] = true;
        queue.Enqueue(new Tuple<int, int>(startX, startY));

        lstCacDinhDaDuyet.Add(new Tuple<int, int>(startX, startY));
        pre[startX, startY] = new Tuple<int, int>(-1,-1);

        while(queue.Count != 0)
        {
            Tuple<int, int> u = queue.Dequeue();
            List<Tuple<int, int>> lstKeCuaU = new List<Tuple<int, int>>();
            //di len
            int keX = u.Item1 -1;
            int keY = u.Item2;
            lstKeCuaU.Add(new Tuple<int, int>(keX, keY));
            //di xuong
            keX = u.Item1 +1;
            keY = u.Item2;
            lstKeCuaU.Add(new Tuple<int, int>(keX, keY));
            //di qua trai
            keX = u.Item1;
            keY = u.Item2 -1;
            lstKeCuaU.Add(new Tuple<int, int>(keX, keY));
            //di qua phai
            keX = u.Item1;
            keY = u.Item2 +1;
            lstKeCuaU.Add(new Tuple<int, int>(keX, keY));

            foreach(Tuple<int, int> v in lstKeCuaU)
            {
                keX = v.Item1;
                keY = v.Item2;
                if((keX >= 1 && keX <= n) && (keY >= 1 && keY <= m)) //kiem tra dinh ke co thuoc grid ko
                {
                    if(matrix[keX, keY] == 0 || visited[keX, keY] == true)
                    continue;
                    else
                    {
                        visited[keX, keY] = true;
                        queue.Enqueue(new Tuple<int, int>(keX, keY));
                        lstCacDinhDaDuyet.Add(new Tuple<int, int>(keX, keY));
                        pre[keX, keY] = new Tuple<int, int>(u.Item1, u.Item2);
                    }
                }
            }
        }
        return lstCacDinhDaDuyet;
    }
    public void Print_BFS_Grid(string fileIn, string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        //1.Đọc lưới từ file
        int startX, startY, endX, endY;
        Read_Grid_FromFile(fileIn, out startX, out startY, out endX, out endY);
        //2.Khai báo mảng visited và pre
        bool[,] visited = new bool[n + 1, m + 1];
        Tuple<int, int>[,] pre = new Tuple<int, int>[n + 1, m + 1];
        for(int i = 0; i < pre.GetLength(0); i++)
        {
            for(int j = 1; j <pre.GetLength(1); j++)
            {
                pre[i, j] = new Tuple<int, int>(-1,-1);
            }
        }
        BFS_Grid(3, 2, ref visited, ref pre);

        LinkedList<Tuple<int, int>> path = new LinkedList<Tuple<int, int>>();
        Tuple<int, int> diemTruyVet = new Tuple<int, int>(endX, endY);
        while(!diemTruyVet.Equals(new Tuple<int, int>(-1,-1)))
        {
            path.AddFirst(diemTruyVet);
            int diemTruyVetX = diemTruyVet.Item1;
            int diemTruyVetY = diemTruyVet.Item2;
            diemTruyVet = pre[diemTruyVetX, diemTruyVetY];
        }
        sw.WriteLine(path.Count);
        Console.WriteLine(path.Count);

        foreach(Tuple<int, int> diem in path)
        {
            Console.WriteLine("[" + diem.Item1 + " " + diem.Item2 + "]");
            sw.WriteLine(diem.Item1 + " " + diem.Item2);
        }
        sw.Close();
    }
}