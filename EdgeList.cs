internal class EdgeList
{
    private int soDinh;
    private int soCanh;
    private LinkedList<Tuple<int, int>> e;
    //
    public int SoDinh { get { return soDinh; } set { soDinh = value; } }
    public int SoCanh { get { return soCanh; } set { soCanh = value; } }
    public LinkedList<Tuple<int, int>> E { get { return e; } set { e = value; } }
    //
    public EdgeList()
    {
        this.soDinh = 0;
        this.soCanh = 0;
        this.e = new LinkedList<Tuple<int, int>>();
    }
    public EdgeList(int soDinh, int soCanh)
    {
        this.soDinh = soDinh;
        this.soCanh = soCanh;
        this.e = new LinkedList<Tuple<int, int>>();
    }
    //4.Methods
    //4a.Đọc danh sách cạnh từ file
    public void Read_EdgeList(string fileIn)
    {
        StreamReader sr = new StreamReader(fileIn);
        //a.đọc số đỉnh và số cạnh 
        string line = sr.ReadLine();
        string[] arr = line.Split(' ');
        soDinh = int.Parse(arr[0]);
        soCanh = Convert.ToInt32(arr[1]);
        //b.đọc chi tiết các cạnh, mỗi dòng là cạnh kết nối giữa 2 đỉnh(đỉnh 1, đỉnh 2)
        while (sr.EndOfStream == false)
        {
            line = sr.ReadLine();
            arr = line.Split(' ');
            e.AddLast(new Tuple<int, int>(int.Parse(arr[0]), Convert.ToInt32(arr[1])));
        }
        sr.Close();
    }
    //4b.In danh sách cạnh ra file
    public void Print_EdgeList(string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        for (int i = 0; i < e.Count; i++)
        {
            Tuple<int, int> t = e.ElementAt(i);
            Console.WriteLine($"({t.Item1} , {t.Item2})");
            sw.WriteLine($"({t.Item1} , {t.Item2})");
        }
        sw.Close();
    }
    //4c.In số bậc của các đỉnh trong danh sách cạnh
    public void Print_Degree_of_EdgeList(string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        //in số đỉnh
        Console.WriteLine(this.soDinh);
        sw.WriteLine(this.soDinh);
        // ý tưởng: tạo mảng đếm, 1 chiều, lưu kết quả đếm từng bậc của từng đỉnh
        int[] count = new int[this.soDinh + 1];
        // duyệt qua từng cạnh trong danh sách cạnh
        foreach(Tuple<int,int> t in e)
        {
            //lấy đỉnh cần đếm bậc, tập trung tại đỉnh item1
            int dinh = t.Item1;
            count[dinh]++;
            // sau khi tăng biến đếm cho item1, thì thực hiện đếm cho đếm item2, do đây là đồ thị vô hướng
            // ngược lại, nếu là đồ thị có hướng thì chỉ cần tập trung item1, phần này sẽ bị lược bỏ
            dinh = t.Item2;
            count[dinh]++;
        }
        //In ra danh sách bậc các đỉnh trong mảng đếm []count
        for (int i = 1; i < count.Length; i++)
        {
            Console.WriteLine(count[i] + " ");
            sw.WriteLine(count[i] + " ");  
        }
        sw.Close();
    }
    //Bài 1- Buổi 2
    //4d. Chuyển đổi từ danh sách cạnh sang danh sách kề
    public void Convert_From_EdgeList_to_AdjacencyList(string fileIn, string fileOut)
    {
        //a.Goi hàm Đọc vào danh sách cạnh
        Read_EdgeList(fileIn);
        //b.Chuyển đổi
        //b1.Khai báo 1 danh sách kề
        //lấy đỉnh của danh sách kề
        int soDinh_DSKe = this.soDinh;
        //Gọi contructor để tạo danh sách kề
        AdjacencyList adjList = new AdjacencyList(soDinh_DSKe);
        //b2.Khởi tạo các phần tử danh sách kề trong mảng v của adjList
        //Tất cả các phần tử trong mảng v[i] phải được khởi tạo mới sử dụng được
        for (int i = 0; i < adjList.V.Length; i++)
        {
            adjList.V[i] = new LinkedList<int>();
        }
        //b3.Duyệt từng cạnh và chuyển vào danh sách kề tương ứng
        foreach (Tuple<int, int> t in this.e)
        {
            int dinh1 = t.Item1;
            int dinh2 = t.Item2;
            //do đây là 1 đồ thị vô hướng nên cần thêm cả 2 chiều
            //nếu là đồ thị có hướng thì chỉ cần thêm phần tử cho v[dinh1]
            adjList.V[dinh1].AddLast(dinh2);
            adjList.V[dinh2].AddLast(dinh1);
        }
        //c.In danh sách cạnh, sau đó in ra danh sách kề chuyển đổi
        Console.WriteLine("Danh sách CẠNH TRƯỚC CHUYỂN ĐỔI: ");
        //Gọi hàm in danh sách cạnh
        Print_EdgeList(fileOut);
        Console.WriteLine("\n------Danh sách KỀ SAU KHI CHUYỂN ĐỔI: ");
        //Gọi hàm in danh sách kề từ Class AdjacencyList
        adjList.Print_AdjacencyList_To_File(fileOut);
    }
    //Bài 2- Buổi 2
    //4e.InDanh sách các cạnh ra file
    public void Print_EdgeList_ToFile(string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        //in số đỉnh và số cạnh
        Console.WriteLine(this.soDinh + " " + this.soCanh);
        sw.WriteLine(this.soDinh + " " + this.soCanh);
        //in chi tiết các cạnh
        for (int i = 0; i < e.Count; i++)
        {
            Tuple<int, int> t = e.ElementAt(i);
            Console.WriteLine($"{t.Item1} {t.Item2}");
            sw.WriteLine($"{t.Item1} {t.Item2}");
        }
        sw.Close();
    }
    //4f. Đổi với đồ thị vô hướng khi chuyển từ danh sách kề sang danh sách cạnh thì (2,1) và (1,2) sẽ được gộp thành 1
    //vì vậy ta cần viết hàm kiểm tra 
    //nếu cạnh (1,2) đã thêm vào danh sách cạnh rồi thì khi gặp (2,1) sẽ không thêm nữa
    public bool KiemTraCanh(Tuple<int, int> canhCanKiemTra)
    {
        for (int i =0; i< this.e.Count; i++)
        {
            Tuple<int, int> t = this.e.ElementAt(i);
            if((t.Item1 == canhCanKiemTra.Item1 && t.Item2 == canhCanKiemTra.Item2) ||
               (t.Item1 == canhCanKiemTra.Item2 && t.Item2 == canhCanKiemTra.Item1))
                return true; //cạnh đã tồn tại trong danh sách cạnh
        }
        return false; //cạnh chưa tồn tại trong danh sách cạnh
    }
}