using System.Text;
namespace _24DH111950_Nguyễn_Ngọc_Bảo_Trân;

class Program
{
    static void Main(string[] args)
    {
        int choice = -1;
            string fileIn, fileOut;
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            do
            {
                Console.WriteLine("\n\n-------24dh111950_Tran-------");
                Console.WriteLine("\n-------TTDT_Buổi 1-------");
                Console.WriteLine("1.Nhập và xuất ma trận kề đồ thị");
                Console.WriteLine("2.In số bậc của các đỉnh trong ma trận kề đồ thị");
                Console.WriteLine("3.In số bậc VÀO/RA của các đỉnh trong ma trận kề đồ thị có hướng");
                Console.WriteLine("4.Nhập và xuất DANH SÁCH kề đồ thị");
                Console.WriteLine("5.In số bậc của các đỉnh trong DANH SÁCH kề đồ thị");
                Console.WriteLine("6.Nhập và xuất DANH SÁCH cạnh đồ thị");
                Console.WriteLine("7.In số bậc của các đỉnh trong DANH SÁCH cạnh đồ thị");
                Console.WriteLine("8.CHUYỂN ĐỔI: Danh sách CẠNH --> Danh sách KỀ");
                Console.WriteLine("9.CHUYỂN ĐỔI: Danh sách KỀ --> Danh sách CẠNH");
                Console.WriteLine("10.CHUYỂN ĐỔI: MA TRẬN KỀ --> Danh sách KỀ");
                Console.WriteLine("11.CHUYỂN ĐỔI: MA TRẬN KỀ --> Danh sách CẠNH");
                Console.WriteLine("12.Đồ thị chuyển vị từ DANH SÁCH KỀ");
                Console.WriteLine("13.Nhập và xuất DANH SÁCH CẠNH (CÓ TRỌNG SỐ)");
                Console.WriteLine("14.Độ dài trung bình của cạnh - (danh sách CẠNH CÓ TRỌNG SỐ)");
                Console.WriteLine("15.Duyệt đồ thị (Adjacency List) theo BFS");
                Console.WriteLine("16.Liệt kê các đỉnh liên thông với đỉnh s (BFS)");
                Console.WriteLine("17.Tìm đường (BFS))");
                Console.WriteLine("18.Kiểm tra đồ thị liên thông (BFS)");
                Console.WriteLine("19.Đếm số miền liên thông (BFS)");
                Console.WriteLine("20.BonChua");
                Console.WriteLine("21.Liệt kê miền liên thông (BFS)");
                Console.WriteLine("22.Cạnh cầu (BFS)");
                Console.WriteLine("23.Đỉnh khớp (BFS)");
                Console.WriteLine("24.Đọc và in Grid");
                Console.WriteLine("25.Đi trên lưới (Grid - BFS)");

                Console.WriteLine("0.Thoát");

                Console.Write("\n-Nhập lựa chọn: ");
                choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        {
                            fileIn = @"AdjacencyMatrix.txt";
                            fileOut = @"Output.txt";
                            AdjacencyMatrix adjacencyMatrix = new AdjacencyMatrix();
                            adjacencyMatrix.ReadMaxtrix(fileIn);
                            adjacencyMatrix.PrintMatrix(fileOut);
                        }
                        break;
                    case 2:
                        {
                            fileIn = @"AdjacencyMatrix.txt";
                            fileOut = @"Output.txt";
                            AdjacencyMatrix adjacencyMatrix = new AdjacencyMatrix();
                            adjacencyMatrix.ReadMaxtrix(fileIn);
                            adjacencyMatrix.Print_Degree_of_Matrix(fileOut);
                        }
                        break;
                    case 3:
                        {
                            fileIn = @"BacVaoRa.txt";
                            fileOut = @"Output.txt";
                            AdjacencyMatrix adjacencyMatrix = new AdjacencyMatrix();
                            adjacencyMatrix.ReadMaxtrix(fileIn);
                            adjacencyMatrix.Print_Degree_of_Directed_Matrix(fileOut);
                        }
                        break;
                    case 4:
                        {
                            fileIn = @"AdjacencyList.txt";
                            fileOut = @"Output.txt";
                            AdjacencyList adjacencyList = new AdjacencyList();
                            adjacencyList.Read_AdjacencyList(fileIn);
                            adjacencyList.Print_AdjacencyList(fileOut);
                        }
                        break;
                    case 5:
                        {
                            fileIn = @"AdjacencyList.txt";
                            fileOut = @"Output.txt";
                            AdjacencyList adjacencyList = new AdjacencyList();
                            adjacencyList.Read_AdjacencyList(fileIn);
                            adjacencyList.Print_Degree_of_AdjacencyList(fileOut);
                        }
                        break;
                    case 6:
                        {
                            fileIn = @"EdgeList.txt";
                            fileOut = @"Output.txt";
                            EdgeList edgeList = new EdgeList();
                            edgeList.Read_EdgeList(fileIn);
                            edgeList.Print_EdgeList(fileOut);
                        }
                        break;
                    case 7:
                        {
                            fileIn = @"EdgeList.txt";
                            fileOut = @"Output.txt";
                            EdgeList edgeList = new EdgeList();
                            edgeList.Read_EdgeList(fileIn);
                            edgeList.Print_Degree_of_EdgeList(fileOut);
                        }
                        break;
                    case 8:
                        {
                            fileIn = @"Canh2Ke.txt";
                            fileOut = @"Output.txt";
                            //taoj 1 dối tượng EdgeList
                            EdgeList edgeList = new EdgeList();
                            edgeList.Convert_From_EdgeList_to_AdjacencyList(fileIn, fileOut);
                        }
                        break;
                    case 9:
                        {
                            fileIn = @"Ke2Canh.txt";
                            fileOut = @"Output.txt";  
                            //taoj 1 dối tượng AdjacencyList
                            AdjacencyList adjacencyList = new AdjacencyList();
                            adjacencyList.Convert_From_AdjacencyList_to_EdgeList(fileIn, fileOut);
                        }
                         break;
                    case 10:
                        {
                            fileIn = @"MaTran2DSKe.txt";
                            fileOut = @"Output.txt";
                            //taoj 1 dối tượng AdjacencyMatrix  
                            AdjacencyMatrix adjacencyMatrix = new AdjacencyMatrix();
                            adjacencyMatrix.Convert_From_AdjacencyMatrix_to_AdjacencyList(fileIn, fileOut);
                        }
                        break;
                    case 11:
                        {
                            fileIn = @"MaTranKe2DSCanh.txt";
                            fileOut = @"Output.txt";
                            //taoj 1 dối tượng AdjacencyMatrix  
                            AdjacencyMatrix adjacencyMatrix = new AdjacencyMatrix();
                            adjacencyMatrix.Convert_From_AdjacencyMatrix_to_EdgeList(fileIn, fileOut);
                        }
                        break;
                    case 12:
                        {
                            fileIn = @"DSKe2Canh.txt";
                            fileOut = @"Output.txt";
                            //taoj 1 dối tượng AdjacencyList  
                            AdjacencyList adjacencyList = new AdjacencyList();
                            adjacencyList.ReverseGraph_AdjacencyList(fileIn, fileOut);

                            break;
                        }
                    case 13:
                        {
                            fileIn = @"TrungBinhCanh.txt";
                            fileOut = @"Output.txt";
                            
                            EdgeWeightList edgeWeightList = new EdgeWeightList();
                            edgeWeightList.Read_EdgeWeightList(fileIn);
                            edgeWeightList.Print_EdgeWeightList(fileOut);
                        }
                        break;
                    case 14:
                        {
                            fileIn = @"TrungBinhCanh.txt";
                            fileOut = @"Output.txt";
                            
                            EdgeWeightList edgeWeightList = new EdgeWeightList();
                            edgeWeightList.Read_EdgeWeightList(fileIn);
                            edgeWeightList.InDoThiTrungBinhCongCanh(fileOut);
                        }
                        break;
                    case 15:
                        {
                            fileIn = @"BFS_Bai1.txt";
                            fileOut = @"Output.txt";

                            AdjacencyList adjacencyList = new AdjacencyList();
                            adjacencyList.Read_AdjacencyList(fileIn);
                            Console.Write("Nhập đỉnh bắt đầu BFS: ");
                            int start = int.Parse(Console.ReadLine());
                            adjacencyList.Print_BFS(start, fileOut);
                        }
                        break;
                    case 16:
                        {
                            fileIn = @"BFS_Bai2.txt";
                            fileOut = @"Output.txt";

                            AdjacencyList adjacencyList = new AdjacencyList();
                            adjacencyList.Print_CacDinhLienThong_BFS(fileIn, fileOut);
                        }
                        break;
                    case 17:
                        {
                            fileIn = @"TimDuong.txt";
                            fileOut = @"Output.txt";

                            AdjacencyList adjacencyList = new AdjacencyList();
                            adjacencyList.InDuondDi_tu_X_den_Y(fileIn, fileOut);
                        }
                        break;
                    case 18:
                        {
                            fileIn = @"LienThong.txt";
                            fileOut = @"Output.txt";

                            AdjacencyList adjacencyList = new AdjacencyList();
                            adjacencyList.KiemTraDoThiLienThong_BFS(fileIn, fileOut);
                        }
                        break;
                    case 19:
                        {
                            fileIn = @"DemLienThong.txt";
                            fileOut = @"Output.txt";

                            AdjacencyList adjacencyList = new AdjacencyList();
                            adjacencyList.DemSoMienLienThong_BFS(fileIn, fileOut);
                        }
                        break;
                    case 20:
                        {
                            fileIn = @"BonChua.txt";
                            fileOut = @"Output.txt";

                            AdjacencyList adjacencyList = new AdjacencyList();
                            adjacencyList.BonChua(fileIn);
                        }
                        break;
                    case 21:
                        {
                            fileIn = @"MienLienThong.txt";
                            fileOut = @"Output.txt";

                            AdjacencyList adjacencyList = new AdjacencyList();
                            adjacencyList.Print_LietKeMienLienThong(fileIn, fileOut);
                        }
                        break;
                    case 22:
                        {
                            fileIn = @"CanhCau.txt";
                            fileOut = @"Output.txt";

                            AdjacencyList adjacencyList = new AdjacencyList();
                            adjacencyList.Print_KiemTraCanhCau(fileIn, fileOut);
                        }
                        break;
                    case 23:
                        {
                            fileIn = @"DinhKhop.txt";
                            fileOut = @"Output.txt";

                            AdjacencyList adjacencyList = new AdjacencyList();
                            adjacencyList.Print_KiemTraDinhKhop(fileIn, fileOut);
                        }
                        break;
                    case 24:
                        {
                            fileIn = @"Grid.txt";
                            fileOut = @"Output.txt";
                            Grid grid = new Grid();
                            int startX, startY, endX, endY;
                            grid.Read_Grid_FromFile(fileIn, out startX, out startY, out endX, out endY);
                            grid.Print_Grid();
                        }
                        break;
                    case 25:
                        {
                            fileIn = @"Grid.txt";
                            fileOut = @"Output.txt";
                            Grid grid = new Grid();
                            grid.Print_BFS_Grid(fileIn, fileOut);
                        }
                        break;
                }
            } while (choice != 0);
    }
}
