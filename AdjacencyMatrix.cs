  internal class AdjacencyMatrix
    {
        //1.Attributes
        private int n;
        private int[,] e;
        //2.Properties
        public int N { get { return n; } set { n = value; } }
        public int[,] E { get { return e; } set { e = value; } }
        //3.Constructors
        public AdjacencyMatrix() { }
        public AdjacencyMatrix(int n)
        {
            this.n = n;
            this.e=new int[n+1,n+1];
            //n+1 : do trong bài này máy tính từ nút 1 --> n+1
            //VD: nút 1--> 6, thì tạo mảng 2 chiều 7x7, index:0,1,2,3,4,5,6(bỏ nnuts 0, tính từ nút 1)
            //Nếu tính nút từ0-->5, thì chỉ tạo mảng 2 chiều 6x6, index:0,1,2,3,4,5
        }
        //4.Methods
        //4a. Đọc thông tin ma trận kề từ file
        public void ReadMaxtrix(string fileIn)
        {
            StreamReader sr = new StreamReader(fileIn);
            //a.đọc dòng đầu tiên trong file để lấy số đỉnh n
            int soDinh = int.Parse(sr.ReadLine());
            this.N = soDinh;
            //b. khởi tạo ma trận n+1 x n+1
            this.e=new int[N+1,N+1];
            //c. đọc các dòng tiếp theo để điền giá trị vào ma trận kề
            while(sr.EndOfStream==false)
            {
                //đưa các phần tử đã cắt vào ma trận
                for(int i = 1; i < this.e.GetLength(0); i++)
                {
                    // đọc dòng kế tiếp trong file
                    string line = sr.ReadLine();
                    //Cắt chuỗi dựa trên khoảng trắng
                    string[] arr = line.Split(' ');
                    //đưa giá trị từ mảng arr[] vào ma trận (mảng 2 chiều)
                    //vd: e[1,1]= arr[0], e[1,2]=arr[1],...
                    for (int j=1;j<this.e.GetLength(1); j++)
                    {
                        this.e[i,j] = int.Parse(arr[j-1]);
                    }
                }
            }
            sr.Close();
        }
        //4b. In ma trận từ file
        public void PrintMatrix(string fileOut)
        {
            StreamWriter sw = new StreamWriter(fileOut);
            for(int i =1; i < this.e.GetLength(0); i++)
            {
                for(int j=1; j < this.e.GetLength(1); j++)
                {
                    Console.Write(this.e[i, j] + " ");
                    sw.Write(this.e[i, j] + " ");
                }
                Console.WriteLine();
                sw.WriteLine();
            }
            sw.Close();
        }
        //4c.Tính và in số bậc của các đỉnh trong ma trận kề
        public void Print_Degree_of_Matrix(string fileOut)
        {
            StreamWriter sw = new StreamWriter(fileOut);
            //in số đỉnh
            Console.WriteLine(this.N);
            sw.WriteLine(this.N);
            //ý tưởng: đếm số lượng các số 1 của từng dòng/đỉnh, sẽ ra số bậc của đỉnh đó
            int soBac = 0;
            for (int i = 1; i < this.e.GetLength(0); i++)
            {
                soBac=0;//khi tiến hành đếm số bậc của đỉnh mới, gán lại số bậc =0
                for (int j =1; j < this.e.GetLength(1); j++)
                {
                    if (e[i,j]==1)
                        soBac++;
                }
                //in số bậc ra màn hình Cốnle
                Console.Write(soBac + " ");
                //In số bậc ra file
                sw.Write(soBac+" ");
            }
            sw.Close();
        }
        //4c.Tính và in số bậc của các đỉnh trong ma trận kề (có hướng)
        public void Print_Degree_of_Directed_Matrix(string fileOut)
        {
            StreamWriter sw = new StreamWriter(fileOut);
            //in số đỉnh
            Console.WriteLine(this.N);
            sw.WriteLine(this.N);
            //ý tưởng: 
            //đếm số lượng các số 1 của từng DÒNG, sẽ RA số bậc của đỉnh đó
            //đếm số lượng các số 1 của từng CỘT, sẽ VÀO số bậc vào của đỉnh đó
            int soBacRa = 0;
            int soBacVao = 0;
            for (int dinh = 1; dinh < this.e.GetLength(0); dinh++)
            {
                soBacRa=0;
                soBacVao=0;
                //a.Đếm số bậc VÀO của Đỉnh(dinh)
                //chỉ số dòng giữa nguyên, chạy dòng
                for (int r =1; r < this.e.GetLength(0); r++)
                {
                    if (this.e[r,dinh]==1)
                        soBacVao++;
                }
                //b.Đếm số bậc RA của Đỉnh(dinh)
                //chỉ số dòng giữa nguyên, chạy cột
                for (int r =1; r < this.e.GetLength(0); r++)
                {
                    if (this.e[dinh,r]==1)
                        soBacRa++;
                }
                //c.Ghi ra màn hình Console và ghi ra file
                Console.WriteLine("Đỉnh " + dinh + ": Số bậc VÀO= " + soBacVao + ", Số bậc RA= " + soBacRa);
                sw.WriteLine("Đỉnh " + dinh + ": Số bậc VÀO= " + soBacVao + ", Số bậc RA= " + soBacRa);
            }
            sw.Close();
        }
        //Bài 3- Buổi 2
        //Chuyển đổi từ Ma trận kề sang Danh sách kề
        public void Convert_From_AdjacencyMatrix_to_AdjacencyList(string fileIn, string fileOut)
        {
            //a.Gọi hàm đọc vao ma trận kề 
            ReadMaxtrix(fileIn);
            //b.Chuyển đổi
            //b1.Khai báo 1 danh sách kề
            //lấy đỉnh của danh sách kề
            int soDinh_DSKe = this.N;
            //Gọi contructor để tạo danh sách kề
            AdjacencyList adjList = new AdjacencyList(soDinh_DSKe);
            //b2.Khởi tạo các phần tử danh sách kề trong mảng v của adjList
            //Tất cả các phần tử trong mảng v[i] phải được khởi tạo mới sử dụng được
            for (int i = 0; i < adjList.V.Length; i++)
            {
                adjList.V[i] = new LinkedList<int>();   
            }
            //b3.Duyệt ma trận kề , mỗi dòng tương đương 1 đỉnh
            for (int i =1; i < this.e.GetLength(0); i++)
            {
                for (int j=1; j < this.e.GetLength(1); j++)
                {
                    if (this.e[i,j]==1)
                      adjList.V[i].AddLast(j);     
                }
            }
            //c.In ra ma trận kề, sau đó in ra danh sách kề chuyển đổi
            Console.WriteLine("Ma trận kề TRƯỚC KHI CHUYỂN ĐỔI: ");
            //Gọi hàm in ma trận kề
            PrintMatrix(fileOut);
            Console.WriteLine("\n------Danh sách KỀ SAU KHI CHUYỂN ĐỔI: ");
            //In danh sách kề ra file
            adjList.Print_AdjacencyList_To_File(fileOut);
        }
        //Bài 4- Buổi 2
        //Chuyển đổi từ Ma trận kề sang Danh sách cạnh
        public void Convert_From_AdjacencyMatrix_to_EdgeList(string fileIn, string fileOut)
        {
            //a.Đọc ma trận kề từ file
            ReadMaxtrix(fileIn);
            //b.Chuyển đổi
            //b1.Khai báo 1 danh sách cạnh
            //lấy đỉnh của danh sách cạnh
            int soDinh_DSCanh = this.N;
            //Gọi contructor để tạo danh sách cạnh  
            EdgeList edgeList = new EdgeList();
            edgeList.SoDinh = soDinh_DSCanh;
            //b2.Duyệt ma trận kề để chuyển đổi sang danh sách cạnh
            for (int i =1; i < this.e.GetLength(0); i++)
            {
                for (int j=1; j < this.e.GetLength(1); j++)
                {
                    //nếu e[i,j]==1 thì có cạnh nối giữa đỉnh i và đỉnh j
                    if (this.e[i,j]==1)
                    {
                        int dinh1 = i;
                        int dinh2 = j;
                        //thêm đỉnh vào danh sách cạnh
                        //phải kiểm tra cạnh đó đã tồn tại trong danh sách cạnh chưa
                        Tuple<int,int> canhCanKiemTra = new Tuple<int,int>(dinh1,dinh2);
                        bool kq = edgeList.KiemTraCanh(canhCanKiemTra);
                        if(kq==false)
                        {
                            edgeList.E.AddLast(canhCanKiemTra);
                        }
                    }
                }
            }
            //b3.Gán số lượng cạnh cho edgeList
            edgeList.SoCanh = edgeList.E.Count;
            //c.In ra ma trận kề, sau đó in ra danh sách cạnh chuyển đổi
            Console.WriteLine("Ma trận kề TRƯỚC KHI CHUYỂN ĐỔI: ");
            //Gọi hàm in ma trận kề
            PrintMatrix(fileOut);
            Console.WriteLine("\n------Danh sách CẠNH SAU KHI CHUYỂN ĐỔI: ");
            // In danh sách cạnh ra file
            edgeList.Print_EdgeList_ToFile(fileOut);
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
    public void InBacVaoBacRa(out int[] countBacVao, out int[] countBacRa)
    {
        countBacVao = new int[this.n + 1];
        countBacRa = new int[this.n + 1];
        
        for (int dinh = 1; dinh < this.e.GetLength(0); dinh++)
        {
            for (int r = 1; r < this.e.GetLength(0); r++)
            {
                if (e[r, dinh] == 1)
                    countBacVao[dinh]++;
            }
            for (int r = 1; r < this.e.GetLength(0); r++)
            {
                if (e[dinh, r] == 1)
                    countBacRa[dinh]++;
            }
        }
    }
    public void Print_BonChua(string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        List<int> lstBonChua = new List<int>();
        int[] countBacVao;
        int[] countBacRa;
        InBacVaoBacRa(out countBacVao, out countBacRa);
        //Tìm bồn chứa
        for (int dinh = 1; dinh < e.GetLength(0); dinh++)
        {
            if (countBacVao[dinh] > 0 && countBacRa[dinh] == 0)
            {
                lstBonChua.Add(dinh);
            }
        }
        //In kết quả
        sw.WriteLine(lstBonChua.Count);
        Console.WriteLine(lstBonChua.Count);

        for (int i = 0; i < lstBonChua.Count; i++)
        {
            Console.Write(lstBonChua[i] + " ");
            sw.Write(lstBonChua[i] + " ");
        }
        Console.WriteLine();
        sw.Close();
    }
}