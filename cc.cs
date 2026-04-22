using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.IO;

namespace ServerProject
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Cấu hình địa chỉ: Chạy cổng 9999
            IPEndPoint iep = new IPEndPoint(IPAddress.Any, 9999);
            Socket server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            
            server.Bind(iep);
            server.Listen(10);
            Console.WriteLine("[*] Server dang truc chien tai cong 9999...");

            while (true)
            {
                try
                {
                    // Đợi Client kết nối
                    Socket client = server.Accept();
                    Console.WriteLine("\n-------------------------------------------");
                    Console.WriteLine($"[*] Co hang ve tu: {client.RemoteEndPoint}");

                    // --- BƯỚC 1: NHẬN TÊN CỬA SỔ ---
                    byte[] nameBuffer = new byte[1024];
                    int nameLength = client.Receive(nameBuffer);
                    string windowName = Encoding.UTF8.GetString(nameBuffer, 0, nameLength);
                    Console.WriteLine("[+] Cua so dang xem: " + windowName);

                    // --- BƯỚC 2: NHẬN SIZE ẢNH (4 BYTE) ---
                    byte[] sizeBuffer = new byte[4];
                    int receivedSize = client.Receive(sizeBuffer);
                    if (receivedSize != 4) throw new Exception("Loi nhan Size!");
                    
                    int tongSize = BitConverter.ToInt32(sizeBuffer, 0);
                    Console.WriteLine($"[+] Kich thuoc anh: {tongSize} bytes");

                    // --- BƯỚC 3: NHẬN DỮ LIỆU ẢNH (Dùng vòng lặp Offset) ---
                    byte[] dataAnh = new byte[tongSize];
                    int daNhan = 0;
                    while (daNhan < tongSize)
                    {
                        int conLai = tongSize - daNhan;
                        int nhanLanNay = (conLai > 8192) ? 8192 : conLai;
                        
                        // Quan trọng nhất là cái tham số daNhan (vị trí lệch) ở đây
                        int n = client.Receive(dataAnh, daNhan, nhanLanNay, SocketFlags.None);
                        if (n <= 0) break;
                        
                        daNhan += n;
                        // In thanh tiến độ cho vui mắt
                        Console.Write($"\r[>] Dang tai: {daNhan * 100 / tongSize}% ");
                    }

                    // --- BƯỚC 4: TẠO TÊN FILE RANDOM & LƯU ---
                    // Tên file dạng: Anh_20260419_221530.jpg
                    string timeStamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    string fileName = $"Anh_{timeStamp}.jpg";
                    
                    File.WriteAllBytes(fileName, dataAnh);
                    
                    Console.WriteLine($"\n[OK] Da luu xong: {fileName}");

                    // Ngắt kết nối với thằng này để đợi thằng tiếp theo
                    client.Shutdown(SocketShutdown.Both);
                    client.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\n[!] Co loi: " + ex.Message);
                }
            }
        }
    }
}