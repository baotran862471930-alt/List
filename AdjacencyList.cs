internal class AdjacencyList
{
    //1.Attributes
    private int n; //số đỉnh
    private LinkedList<int>[] v; //mảng các danh sách kề
    //2.Properties
    public int N { get { return n; } set { n = value; } }
    public LinkedList<int>[] V { get { return v; } set { v = value; } }
    //3.Constructors
    public AdjacencyList() { }
    public AdjacencyList(int n)
    {
        this.n = n;
        this.V = new LinkedList<int>[n + 1];
        //vì sao: n+1 đỉnh, do các đỉnh tính từ 1, trong khi mảng 1 chiều thì đánh index từ 0 nên phải tạo dư 1 đỉnh và chấp nhận phớt lò đỉnh 0
        //nếu các đỉnh tính từ 0 thì vẫn tạo n đỉnh bình thường this.V = new LinkedList<int>[n];
    }
    //4.Methods
    public void Read_AdjacencyList(string fileIn)
    {
        StreamReader sr = new StreamReader(fileIn);
        //a.đọc dòng đầu tiên trong file để lấy số đỉnh n
        int soDinh = int.Parse(sr.ReadLine());
        this.n = soDinh;
        //b. khởi tạo mảng các danh sách kề
        //mỗi phần tử có kiểu dữ liệu là 1 danh sách liên kết
        this.v = new LinkedList<int>[n + 1];
        //c. đọc các dòng tiếp theo để điền giá trị vào danh sách kề
        while (sr.EndOfStream == false)
        {
            //duyệt đinh từ 1, do đỉnh trong bài toán này từ đỉnh 1(không có đỉnh 0) 
            for (int i = 1; i < this.v.Length; i++)
            {
                //đưa các phần tử vừa cắt vào trong mỗi đỉnh i của danh sách kề
                string line = sr.ReadLine();
                //Cắt chuỗi dựa trên khoảng trắng
                string[] arr = line.Split(' ');
                
                int j =0;
                this.v[i] = new LinkedList<int>();
                while (j < arr.Length)
                {
                    //bổ sung thêm 2 câu lệnh (if ... break) để xử lý trường hợp đỉnh không có đỉnh kết nối
                    if (arr[j] == "" && arr.Length==1)
                        break;
                    this.v[i].AddLast(Convert.ToInt32(arr[j]));//AddLast: thêm phần tử vào cuối danh sách liên kết
                    j++;    
                }
            }
        }
        sr.Close();
    }
    //4b. In danh sách kề ra file
    public void Print_AdjacencyList(string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        for (int i = 1; i < this.v.Length; i++)
        {
            Console.Write($"{i}: ");
            int j=0;//biến j điều khiểu index của danh sách liên kết tại vị trí i
            while (j < this.v[i].Count)
            {
                Console.Write(this.v[i].ElementAt(j) + "--> ");
                j++;        
            }
            Console.Write("null");
            Console.WriteLine();
        }
            sw.Close();
    }
    //4c.In thông tin bậc các đỉnh trong đồ thị(dạnh danh sách kề)
    public void Print_Degree_of_AdjacencyList(string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        //in số đỉnh
        Console.WriteLine(this.N);
        sw.WriteLine(this.N);
        //ý tưởng: tại mỗi phần tử i trong mảng v[], đếm số lượng phần tử trong danh sách liên kết tại vị trí i đó
        int soBac = 0;
        for (int i = 1; i < this.v.Length; i++)
        {
            //Ghi kết quả ra màn hinh Console 
            Console.Write(v[i].Count + " ");
            //Ghi kết quả ra file
            sw.Write(v[i].Count + " ");
        }
        sw.Close();
    }
    //Bài Bài1Bài- Buổi 2
    //4d.Print_AdjacencyList_To_File
    public void Print_AdjacencyList_To_File(string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        //in số đỉnh
        Console.WriteLine(this.N);
        sw.WriteLine(this.N);
        //in thông tin chi tiết kết nối các đỉnh
        for (int i = 1; i < this.v.Length; i++)
        {
            LinkedList<int> list = this.v[i];
            for (int j = 0; j < list.Count; j++)
            {
                Console.Write(list.ElementAt(j) + " ");
                sw.Write(list.ElementAt(j) + " ");
            }
            //in xuông dòng để chuyển sang in cho đỉnh kế tiếp
            Console.WriteLine();
            sw.WriteLine();
        }
        sw.Close();
    }
    //Bài 2- Buổi 2
    //4e. Chuyển đổi từ danh sách kề sang danh sách cạnh
    public void Convert_From_AdjacencyList_to_EdgeList(string fileIn, string fileOut)
    {
        //a.Gọi hàm đọc danh sách kề
        Read_AdjacencyList(fileIn);
        //b.Chuyển đổi
        //b1.Khai báo 1 danh sách cạnh
        //lay số đỉnh của danh sách cạnh
        int soDinh_DSCanh = this.n;
        //Gọi contructor để tạo danh sách cạnh
        EdgeList edgeList = new EdgeList();
        edgeList.SoDinh = soDinh_DSCanh;
        //b2.Duyệt từng phần tử trong mảng v[i] của danh sách kề, mỗi v[i] tương đương 1 đỉnh
        //VD: v[1] là đỉnh 1, v[2] là đỉnh 2,...
        for (int i = 1; i < this.v.Length; i++)
        {
            //mỗi phần tử v[] là 1 danh sách liên kết nối tại đỉnh i
            LinkedList<int> ds = this.v[i];
            //đưa từng phần tử trong danh sách liên kết vào danh sách cạnh
            for (int j = 0; j < ds.Count; j++)
            {
                int dinh1 = i; 
                int dinh2 = ds.ElementAt(j); 
                //thêm cạnh (dinh1, dinh2) vào danh sách cạnh
                //phải kiểm tra cạnh đó tồn tại trong danh sách cạnh hay chưa, nếu tồn tại rồi thì không thêm nữa
                Tuple<int, int> canhCanKiemTra = new Tuple<int, int>(dinh1, dinh2);
                bool kq = edgeList.KiemTraCanh(canhCanKiemTra);
                if (kq == false)//nếu cạnh chưa tồn tại trong danh sách cạnh thì thêm vào
                {
                    edgeList.E.AddLast(canhCanKiemTra);
                }
            }
        }
        //c Gan lại biến số cạnh cho danh sách cạnh
        edgeList.SoCanh = edgeList.E.Count;
        //d.In danh sách kề, sau đó in ra danh sách cạnh chuyển đổi
        Console.WriteLine("Danh sách KỀ TRƯỚC CHUYỂN ĐỔI: ");
        //Gọi hàm in danh sách kề
        Print_AdjacencyList_To_File(fileOut);
        Console.WriteLine("\n------Danh sách CẠNH SAU KHI CHUYỂN ĐỔI: ");
        //Gọi hàm in danh sách cạnh từ Class EdgeList
        edgeList.Print_EdgeList_ToFile(fileOut);
    }
    //Bài 5- Buổi 2
    //Đồ thị chuyển vị
    public AdjacencyList ReverseGraph_AdjacencyList(string fileIn, string fileOut)
    {
        //a.Đọc danh sách kề từ file
        Read_AdjacencyList(fileIn);
        //b.Tạo đồ thị chuyển vị
        AdjacencyList reverseGraph = new AdjacencyList(this.n);
        // chép số đỉnh từ đồ thị ban đầu sang đồ thị chuyển vị
        reverseGraph.n = this.n;
        //b1.Duyệt từng đỉnh i trong danh sách kề
        for (int i = 1; i < reverseGraph.v.Length; i++)
        {
            reverseGraph.v[i] = new LinkedList<int>();
        }
        //c.Xoay ngược chiều đồ thị cũ và chuyển sang đồ thị mới
        for (int i = 1; i < this.v.Length; i++)
        {
            LinkedList<int> ds = this.v[i];
            //taị sao phải kiểm tra ds!=null, do có những đỉnh không có đỉnh kết nối
            //nếu danh sách liên kết của v[i] đó sẽ chỉ đến null và ko có phần tử nào trong danh sách này
            if (ds != null)
            {
                for (int j = 0; j < ds.Count; j++)
                {
                    int dinh = ds.ElementAt(j);
                    reverseGraph.V[dinh].AddLast(i);
                }
            }
        }
        // d.In ra danh sách kề của đồ thị chuyển vị
        Console.WriteLine("Danh sách KỀ TRƯỚC CHUYỂN DỔI: ");
        //Goi hàm in danh sách kề ra file
        this.Print_AdjacencyList_To_File(fileOut);
        Console.WriteLine("\n----Danh sách KỀ SAU CHUYỂN ĐỔI: ");
        //goi ham in danh sách kề sau khi chuyển vị
        reverseGraph.Print_AdjacencyList_To_File(fileOut);
        return reverseGraph;
    }
    //Bài 1- Buổi 3
    //4g1.Hiện thực Giải thuật BFS
    //khai báo thêm mảng bool[] visited để kiểm soát các đỉnh được duyệt/ chưa duyệt, có số phần tử = số đỉnh đồ thị
    //mảng sẽ cho ta biết đã viếng thăm chưa
    //Nếu giá trị visited[i] = true thì đỉnh i đã được viếng thăm
    //Ngược lại visited[i] = false thì đỉnh i chưa được viếng thăm
    public List<int> BFS(int start, ref bool[] visited)
    {
        //1.Tạo hàng đợi để lưu các đinh khi duyệt
        Queue<int> queue = new Queue<int>();
        //2.Tạo danh sách lưu các đỉnh đã duyệt và cha của đỉnh đó
        List<int> lstBFS = new List<int>();
        //3.viếng thăm mảng các start
        visited[start] = true;
        //4.Đưa đỉnh start vào hàng đợi
        queue.Enqueue(start);
        lstBFS.Add(start);
        //5.Bắt đầu duyệt
        while (queue.Count > 0)
        {
            //5a.Lấy đỉnh đầu tiên trong hàng đợi ra để duyệt
            int u = queue.Dequeue();
            //5b.Đưa đỉnh u vào danh sách kết quả BFS
            foreach(int ke in v[u])
            {
                if (visited[ke] == true)
                    continue;
                else
                {
                    visited[ke] = true;
                    queue.Enqueue(ke);
                    lstBFS.Add(ke);
                }
            }
        }
        return lstBFS;
    }
    //4g2.in danh sách các đỉnh duyet theo BFS 
    public void Print_BFS(int dinhBatDau, string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        //a.Khai báo mảng visited để kiểm soát các đỉnh đã được duyệt hay chưa
        bool[] visited = new bool[this.v.Length];
        //b.Gọi hàm BFS để duyệt đồ thị từ đỉnh đc chọn
        List<int> lstBFS = BFS(dinhBatDau, ref visited);
        //c.In kết quả
        for (int i = 0; i < lstBFS.Count; i++)
        {
            Console.Write(lstBFS[i] + " ");
            sw.Write(lstBFS[i] + " ");
        }
        Console.WriteLine();
        sw.Close();
    }
    //4h.Liệt kê các đỉnh liên thông với đỉnh s (BFS)
    //Đọc từ file
    public void Read_AdjacencyList_Bai2_Buoi3(string fileIn, out int dinhBatDau)
    {
        StreamReader sr = new StreamReader(fileIn);
        //a.Đọc số đỉnh n va dỉnh bắt đầu 
        string line = sr.ReadLine();
        string[] arr = line.Split(' ');
        int soDinh = int.Parse(arr[0]);
        this.n = soDinh;
        dinhBatDau = int.Parse(arr[1]);
        //b.Khởi tạo mảng các danh sách kề
        this.v = new LinkedList<int>[n + 1];
        //c.Đọc các dòng tiếp theo để điền giá trị vào danh sách kề
        while (sr.EndOfStream == false)
        {
            //duyệt đinh từ 1, do đỉnh trong bài toán này từ đỉnh 1(không có đỉnh 0) 
            for (int i = 1; i < this.v.Length; i++)
            {
                //đưa các phần tử vừa cắt vào trong mỗi đỉnh i của danh sách kề
                line = sr.ReadLine();
                //Cắt chuỗi dựa trên khoảng trắng
                arr = line.Split(' ');
                int j = 0;
                this.v[i] = new LinkedList<int>();
                while (j < arr.Length)
                {
                    //bổ sung thêm 2 câu lệnh (if ... break) để xử lý trường hợp đỉnh không có đỉnh kết nối
                    if (arr[j] == "" && arr.Length == 1)
                        break;
                    this.v[i].AddLast(Convert.ToInt32(arr[j]));//AddLast: thêm phần tử vào cuối danh sách liên kết
                    j++;    
                }
            }
        }
        sr.Close();
    }
    //In kết quả ra file
    public void Print_CacDinhLienThong_BFS(string fileIn, string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        //a.Đọc danh sách kề và đỉnh bắt đầu từ file
        int dinhBatDau;
        Read_AdjacencyList_Bai2_Buoi3(fileIn, out dinhBatDau);
        //b.Khai báo mảng visited để kiểm soát các đỉnh đã được duyệt hay chưa
        bool[] visited = new bool[this.v.Length];
        //c.Gọi hàm BFS để duyệt đồ thị từ đỉnh đc chọn
        List<int> dsLienThong = BFS(dinhBatDau, ref visited);
        //d.In kết quả
        Console.WriteLine(dsLienThong.Count -1);
        sw.WriteLine(dsLienThong.Count -1);
        for (int i = 0; i < dsLienThong.Count; i++)
        {
            if (dsLienThong[i] != dinhBatDau)
            {
                Console.Write(dsLienThong[i] + " ");
                sw.Write(dsLienThong[i] + " ");
            }
        }
        Console.WriteLine();
        sw.Close();
    }
    //Bài 3- Buổi 3
    //Tìm đường BFS
    //Đọc từ file
    public void Read_AdjacencyList_Bai3_Buoi3(string fileIn, out int dinhBatDau, out int dinhKetThuc)
    {
        StreamReader sr = new StreamReader(fileIn);
        //a.Đọc số đỉnh n va dỉnh bắt đầu 
        string line = sr.ReadLine();
        string[] arr = line.Trim().Split(' ');
        int soDinh = int.Parse(arr[0]);
        this.n = soDinh;
        dinhBatDau = int.Parse(arr[1]);
        dinhKetThuc = int.Parse(arr[2]);
        //b.Khởi tạo mảng các danh sách kề
        this.v = new LinkedList<int>[n + 1];
        //c.Đọc các dòng tiếp theo để điền giá trị vào danh sách kề
        while (sr.EndOfStream == false)
        {
            //duyệt đinh từ 1, do đỉnh trong bài toán này từ đỉnh 1(không có đỉnh 0) 
            for (int i = 1; i < this.v.Length; i++)
            {
                //đưa các phần tử vừa cắt vào trong mỗi đỉnh i của danh sách kề
                line = sr.ReadLine();
                //Cắt chuỗi dựa trên khoảng trắng
                arr = line.Trim().Split(' ');
                int j = 0;
                this.v[i] = new LinkedList<int>();
                while (j < arr.Length)
                {
                    //bổ sung thêm 2 câu lệnh (if ... break) để xử lý trường hợp đỉnh không có đỉnh kết nối
                    if (arr[j] == "" && arr.Length == 1)
                        break;
                    this.v[i].AddLast(Convert.ToInt32(arr[j]));//AddLast: thêm phần tử vào cuối danh sách liên kết
                    j++;
                }
            }
        }
        sr.Close();
    }
    //4i2.Hiện thực Giải thuật BFS
    //Luu ý: có mảng pre[] để lưu cha của nút đã xét
    //khai báo thêm mảng bool[] visited để kiểm soát các đỉnh được duyệt/ chưa duyệt, có số phần tử = số đỉnh đồ thị
    public List<int> BFS(int start, ref bool[] visited, ref int[] pre)
    {
        //1.Tạo hàng đợi để lưu các đinh khi duyệt
        Queue<int> queue = new Queue<int>();
        //2.Tạo danh sách lưu các đỉnh đã duyệt và cha của đỉnh đó
        List<int> lstBFS = new List<int>();
        //3.viếng thăm mảng các start
        visited[start] = true;
        //4.Đưa đỉnh start vào hàng đợi
        queue.Enqueue(start);
        lstBFS.Add(start);
        pre[start] = -1; 
        //5.Bắt đầu duyệt
        while (queue.Count > 0)
        {
            //5a.Lấy đỉnh đầu tiên trong hàng đợi ra để duyệt
            int u = queue.Dequeue();
            //5b.Đưa đỉnh u vào danh sách kết quả BFS
            foreach (int ke in v[u])
            {
                if (visited[ke] == true)
                    continue;
                else
                {
                    visited[ke] = true;
                    queue.Enqueue(ke);
                    lstBFS.Add(ke);
                    pre[ke] = u; //lưu cha của đỉnh ke là u
                }
            }
        }
        return lstBFS;
    }
    //4i3.In đường đi từ X --> Y
    public void InDuondDi_tu_X_den_Y(string fileIn, string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        //a.Đọc danh sách kề và đỉnh bắt đầu từ file
        int dinhBatDau, dinhKetThuc;
        Read_AdjacencyList_Bai3_Buoi3(fileIn, out dinhBatDau, out dinhKetThuc);
        //b.Khai báo mảng visited để kiểm soát các đỉnh đã được duyệt hay chưa
        bool[] visited = new bool[this.v.Length];
        //c.Khai báo mảng pre để lưu cha của các đỉnh đã duyệt
        int[] pre = new int[this.v.Length];
        for (int i = 0; i < pre.Length; i++)
        {
            pre[i] = -1; //gán tất cả các giá trị trong mảng pre[] là -1
        }
        //d.Gọi hàm BFS để duyệt đồ thị từ đỉnh đc chọn
        List<int> dsNutDaDuyet = BFS(dinhBatDau, ref visited, ref pre);
        //tiến hành truy xết để tìm đường đi từ X đến Y, khi truy vết thì ta truy ngược lại Y về X thông qua mảng pre[]
        LinkedList<int> path = new LinkedList<int>();
        for (int i = dinhKetThuc; i != -1; i = pre[i])
        {
            path.AddFirst(i);
        }
        //e.In ra đường đi 
        //in số luong nut trên đường đi
        Console.WriteLine(path.Count);
        sw.WriteLine(path.Count);
        //in chi tiết các đỉnh trên đường đi
        for (int i = 0; i < path.Count; i++)
        {
            Console.Write(path.ElementAt(i) + " ");
            sw.Write(path.ElementAt(i) + " ");  
        }
        Console.WriteLine();
        sw.Close();
    }
    //Bài 4- Buổi 3
    //Kiểm tra đồ thị liên thông (BFS)
    public void KiemTraDoThiLienThong_BFS(string fileIn, string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        //a.Đọc danh sách kề từ file
        Read_AdjacencyList(fileIn);
        //b.Khai báo mảng visited để kiểm soát các đỉnh đã được duyệt hay chưa
        bool[] visited = new bool[this.v.Length];
        //c.Gọi hàm BFS để duyệt đồ thị từ đỉnh 1
        BFS(1, ref visited);
        //d.Kiểm tra mảng visited xem có đỉnh nào chưa được duyệt không
        bool kqKiemTra = KiemTraLienThong(visited);
        if(kqKiemTra==true)
        {
            Console.WriteLine("Đồ thị LIÊN THÔNG");
            sw.WriteLine("Đồ thị LIÊN THÔNG");
        }
        else
        {
            Console.WriteLine("Đồ thị KHÔNG LIÊN THÔNG");
            sw.WriteLine("Đồ thị KHÔNG LIÊN THÔNG");
        }
        sw.Close();
    }
    //Hàm kiểm tra liên thông dựa trên mảng visited
    //nếu tất cả các phần tử trong mảng visited đều là true thì đồ thị liên thông
    //ngược lại nếu có 1 phần tử nào đó là false thì đồ thị không liên thông
    public bool KiemTraLienThong(bool[] visited)
    {
        for (int i = 1; i < visited.Length; i++)
        {
            if (visited[i] == false)
                return false; //đồ thị không liên thông 
        }
        return true; //đồ thị liên thông
    }
    //Bài 5- Buổi 3
    //Đếm số miền liên thông (BFS)
    //Ý tưởng: duyệt đỉnh từ 1 --> n, bao nhiêu lần gọi hàm BFS thì bấy nhiêu miền liên thông
    public void DemSoMienLienThong_BFS(string fileIn, string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        //a.Đọc danh sách kề từ file
        Read_AdjacencyList(fileIn);
        //b.Khai báo mảng visited để kiểm soát các đỉnh đã được duyệt hay chưa
        bool[] visited = new bool[n + 1];
        //c.Đếm số miền liên thông
        int soMienLienThong = 0;
        for (int i = 1; i < this.v.Length; i++)
        {
            if (visited[i] == false)
            {
                //gọi hàm BFS để duyệt từ đỉnh i
                soMienLienThong++;
                BFS(i, ref visited);
                
            }
        }
        //d.In kết quả
        Console.WriteLine(soMienLienThong);
        sw.WriteLine(soMienLienThong);
        sw.Close();
    }
    //Bài tập về nhà buổi 3
    //Bồn chứa
    /* INP:
    Dòng đầu tiên chứa số đỉnh n của đồ thị
    n dòng tiếp theo là ma trận kề với của đồ thị
    OUT:
    Dòng đầu là số nguyên dương k là số lượng bồn chứa đồ thị(Ghi 0 nếu đồ thị không có bồn chứa)
    Nếu k>0 thì dòng thứ 2 chứa danh sách các đỉnh bồn chứa (các dỉnh đượ sắp theo thứ tự từ nhỏ đến lớn)
     */
    public void BonChua(string fileIn)
    {
        //a.Đọc ma trận kề từ file và chuyển sang danh sách kề
        Read_AdjacencyList(fileIn);
        //b.Tìm bồn chứa
        List<int> dsBonChua = new List<int>();
        for (int i = 1; i < this.v.Length; i++)
        {
            if (this.v[i].Count == 0)
            {
                dsBonChua.Add(i);
            }
        }
        //c.In kết quả
        Console.WriteLine(dsBonChua.Count);
        if (dsBonChua.Count > 0)
        {
            for (int i = 0; i < dsBonChua.Count; i++)
            {
                Console.Write(dsBonChua[i] + " ");
            }
            Console.WriteLine();
        }
    }
    ///////////////////////////
    ///Buổi Buổi4Buổi
    /// 
    //Bài 1- Buổi 4.Liệt kê miền liên thông
    //Ý tưởng: duyệt đỉnh từ 1 --> n, bao nhiêu lần gọi hàm BFS thì bấy nhiêu miền liên thông
    public List<List<int>> LietKeMienLienThong(string fileIn)
    {
        List<List<int>> dsMienLienThong = new List<List<int>>();
        //a.Đọc danh sách kề từ file
        Read_AdjacencyList(fileIn);
        //b.Khai báo mảng visited để kiểm soát các đỉnh đã được duyệt hay chưa
        bool[] visited = new bool[n + 1];
        //c.Đếm số miền liên thông
        int count =0;
        for (int i = 1; i < this.v.Length; i++)
        {
            if (visited[i] == false)
            {
                //gọi hàm BFS để duyệt từ đỉnh i
                count++;
                List<int> mienLienThong = BFS(i, ref visited);
                dsMienLienThong.Add(mienLienThong);
            }
        }
        return dsMienLienThong;
    }
    public void Print_LietKeMienLienThong(string fileIn, string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        //a.Liệt kê miền liên thông
        List<List<int>> dsMienLienThong = LietKeMienLienThong(fileIn);
        //b.In kết quả
        Console.WriteLine(dsMienLienThong.Count);
        sw.WriteLine(dsMienLienThong.Count);
        for (int i = 0; i < dsMienLienThong.Count; i++)
        {
            List<int> dsCon = dsMienLienThong[i];
            for (int j = 0; j < dsCon.Count; j++)
            {
                Console.Write(dsCon[j] + " ");
                sw.Write(dsCon[j] + " ");
            }
            Console.WriteLine();
            sw.WriteLine();
        }
        sw.Close();
    }
    //Bài 2- Buổi 4.Cạnh cầu (BFS)
    //Cạnh cầu là gì? Là cạnh mà khi ta loại bỏ cạnh đó khỏi đồ thị thì đồ thị sẽ tăng số miền liên thông lên
    //Ý tưởng
    //B1: Đếm số miền liên thông ban đầu, countBD
    //B2: Tiến hành xoá cạnh
    //B3: Đếm số miền liên thông sau khi xoá cạnh, countSauKhiXoa
    //B4: So sánh, countBD < countSauKhiXoa thì kết luận cạnh đó là cạnh cầu, ngược lại không phải
    ///Hàm kiểm tra cạnh cầu
    public bool KiemTraCanhCau(string fileIn)
    {
        int dinhBatDauCuaCanhXoa, dinhKetThucCuaCanhXoa;
        //1 Doc do thi file
        Read_AdjacencyList_Bai3_Buoi3(fileIn, out dinhBatDauCuaCanhXoa, out dinhKetThucCuaCanhXoa);
        //đồ thị cạnh xoá(dinhBatDauCuaCanhXoa, dinhKetThucCuaCanhXoa)
        //B1 Đếm số thành phần liên thông ban đầu, countBD
        int countBD = DemSoMienLienThong();
        //B2 tiến hành xoá cạnh
        //VD xoá cạnh (2,5)--> dinhBatDauCuaCanhXoa =2 và dinhKetThucCuaCanhXoa=5 => xoá cạnh(2,5) và (5,2) do là đồ thị vô hướng
        v[dinhBatDauCuaCanhXoa].Remove(dinhKetThucCuaCanhXoa);
        v[dinhKetThucCuaCanhXoa].Remove(dinhBatDauCuaCanhXoa);
        //B3 Đếm số thành phần liên thông sau khi xoá cạnh, countSauKhiXoa
        int countSauKhiXoa = DemSoMienLienThong();
        //B4 So sánh
        if (countBD < countSauKhiXoa)
            return true; //là cạnh cầu
        else
            return false; //không phải cạnh cầu
    }
    //Hàm in cạnh cầu
    public void Print_KiemTraCanhCau(string fileIn, string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        bool kqKT = KiemTraCanhCau(fileIn);
        if(kqKT==true)
        {
            Console.WriteLine("Cạnh là CẠNH CẦU");
            sw.WriteLine("Cạnh là CẠNH CẦU");
        }
        else
        {
            Console.WriteLine("Cạnh KHÔNG PHẢI LÀ CẠNH CẦU");
            sw.WriteLine("Cạnh KHÔNG PHẢI LÀ CẠNH CẦU");
        }
        sw.Close();
    }
    //Ý tưởng: duyệt đỉnh từ 1 --> n, bao nhiêu lần gọi hàm DFS thì bấy nhiêu miền liên thông
    public int DemSoMienLienThong()
    {
        //b.Khai báo mảng visited để kiểm soát các đỉnh đã được duyệt hay chưa
        bool[] visited = new bool[n + 1];
        //c.Đếm số miền liên thông
        int count = 0;
        for (int i = 1; i < this.v.Length; i++)
        {
            if (visited[i] == false)
            {
                //gọi hàm BFS để duyệt từ đỉnh i
                count++;
                BFS(i, ref visited);
            }
        }
        return count;
    }//Bài 3- Buổi 4.Đỉnh khớp
    //Đỉnh khớp là gì? Là đỉnh khi ta xoá các cạnh liên quan đến đỉnh đó (chỉ xoá cạnh liên quan đến đỉnh, không xoá đỉnh)
    // thì số thành phần liên thông sẽ tăng ít nhất 2 đơn vị
    //Ý tưởng
    //B1: Đếm số miền liên thông ban đầu, countBD
    //B2: Tiến hành xoá cạnh liên quan đến dinhCanKiemTra
    //B3: Đếm số miền liên thông sau khi xoá đỉnh, countSauKhiXoa
    //B4: So sánh, countBD < countSauKhiXoa thì kết luận đỉnh đó là đỉnh khớp, ngược lại không phải
    ///Hàm kiểm tra đỉnh khớp
    public bool KiemTraDinhKhop(string fileIn)
    {
        int dinhCanKiemTra;
        //1 Doc do thi file
        Read_AdjacencyList_Bai2_Buoi3(fileIn, out dinhCanKiemTra);
        //đồ thị đỉnh xoá(dinhCanKiemTra)
        //B1 Đếm số thành phần liên thông ban đầu, countBD
        int countBD = DemSoMienLienThong();
        //B2 tiến hành xoá các cạnh liên quan đến đỉnh cần kiểm tra
        //Vd dinhCanKiemTra=4
        //Xoa theo chieu thuan, xoa canh lieen quan den v[4], VD (4,3);(4,7)
        v[dinhCanKiemTra].Clear();
        //Xoa theo chieu nguoc, do la do thi vo huong, xoa (3,4);(7,4)
        for (int i = 1; i < v.Length; i++)
        {
            if(v[i].Contains(dinhCanKiemTra))
                v[i].Remove(dinhCanKiemTra);
        }
        //B3 Đếm số thành phần liên thông sau khi xoá đỉnh, countSauKhiXoa
        int countSauKhiXoa = DemSoMienLienThong();
        //B4 So sánh
        if (countBD + 2 <= countSauKhiXoa)
            return true; //là đỉnh khớp
        else
            return false; //không phải đỉnh khớp
    }
    public void Print_KiemTraDinhKhop(string fileIn, string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        bool kqKT = KiemTraDinhKhop(fileIn);
        if (kqKT == true)
        {
            Console.WriteLine("Đỉnh là ĐỈNH KHỚP");
            sw.WriteLine("Đỉnh là ĐỈNH KHỚP");
        }
        else
        {
            Console.WriteLine("Đỉnh KHÔNG PHẢI LÀ ĐỈNH KHỚP");
            sw.WriteLine("Đỉnh KHÔNG PHẢI LÀ ĐỈNH KHỚP");
        }
        sw.Close();
    }
}