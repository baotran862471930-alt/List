internal class EdgeWeightList
{
    //1.Attributes
    private int soDinh; 
    private int soCanh; 
    private LinkedList<Tuple<int, int, int>> e;  

    //2.Properties
    public int SoDinh { get { return soDinh; } set { soDinh = value; } }
    public int SoCanh { get { return soCanh; } set { soCanh = value; } }
    public LinkedList<Tuple<int, int, int>> E { get { return e; } set { e = value; } }
    //3.Constructors
    public EdgeWeightList()
    {
        this.soDinh = 0;
        this.soCanh = 0;
        this.e = new LinkedList<Tuple<int, int, int>>();
    }
    public EdgeWeightList(int soDinh, int soCanh, LinkedList<Tuple<int, int, int>> e)
    {
        this.soDinh = soDinh;
        this.soCanh = soCanh;
        this.e = e;
    }
    //4.Methods
    //4a. Đọc thông tin danh sách cạnh có trọng số từ file
    public void Read_EdgeWeightList(string fileIn)
    {
        StreamReader sr = new StreamReader(fileIn);
        //a.đọc số đỉnh và số cạnh 
        string line = sr.ReadLine();
        string[] arr = line.Split(' ');
        this.soDinh = int.Parse(arr[0]);
        this.soCanh = int.Parse(arr[1]);
        //b. đọc chi tiết các cạnh, mỗi dòng là cạnh kết nối giữa 2 đỉnh và trọng số của cạnh đó
        while (sr.EndOfStream == false)
        {
            line = sr.ReadLine();
            arr = line.Split(' ');

            int dinh1 = int.Parse(arr[0]);
            int dinh2 = int.Parse(arr[1]);
            int trongSo = int.Parse(arr[2]);

            e.AddLast(new Tuple<int, int, int>(dinh1, dinh2, trongSo));
        }
        sr.Close();
    } 
    //4b. In danh sách cạnh có trọng số ra file
    public void Print_EdgeWeightList(string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        //in số đỉnh và số cạnh
        Console.WriteLine(this.soDinh+" "+ this.soCanh);
        sw.WriteLine(this.soDinh+" "+ this.soCanh);
        //in chi tiết các do thi
        for(int i=0; i < e.Count; i++)
        {
            Tuple<int, int, int> t = e.ElementAt(i);
            Console.WriteLine($"{t.Item1} {t.Item2} {t.Item3}");
            sw.WriteLine($"{t.Item1} {t.Item2} {t.Item3}");
        }
        sw.Close();
    }
    //4d.Tính trọng số của đồ thị
    public double TinhTrungBinhCong_TrongSo()
    {
        double sum = 0.0;
        foreach (Tuple<int, int, int> t in e)
        {
            sum += t.Item3;
        }
        return sum / this.soCanh;
    }
    //4d. Tìm cạnh có trọng số lớn nhất
    public int TimTrongSoLonNhat()
    {
        int max = this.e.ElementAt(0).Item3;
        foreach (Tuple<int, int, int> t in e)
        {
            if (t.Item3 > max)
            {
                max = t.Item3;
            }
        }
        return max;
    }
    //4e.In Đồ thị trung bình của cạnh
    public void InDoThiTrungBinhCongCanh(string fileOut)
    {
        StreamWriter sw = new StreamWriter(fileOut);
        //a.In trung bình cộng trọng số các cạnh
        Console.WriteLine($"{TinhTrungBinhCong_TrongSo():0.00}");
        sw.WriteLine($"{TinhTrungBinhCong_TrongSo():0.00}");
        //b.Tạo danh sách chứa các cạnh có trọng số lớn nhất
        LinkedList<Tuple<int, int, int>> dsMax = new LinkedList<Tuple<int, int, int>>();
        //b1. gọi hàm tìm trọng số lớn nhất
        int max = TimTrongSoLonNhat();
        foreach (Tuple<int, int, int> t in e)
        {
            if (t.Item3 == max)
            {
                dsMax.AddLast(t);
            }
        }
        //c.In dòng thứ 2 chứa số k là số cạnh có dài dài nhất
        Console.WriteLine(dsMax.Count);
        sw.WriteLine(dsMax.Count);
        //d.In các cạnh có trọng số = max
        foreach (Tuple<int, int, int> t in dsMax)
        {
            Console.WriteLine($"{t.Item1} {t.Item2} {t.Item3}");
            sw.WriteLine($"{t.Item1} {t.Item2} {t.Item3}");
        }
        sw.Close();
    }
}