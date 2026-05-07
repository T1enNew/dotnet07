class Program
{
    static void Main()
    {
        Console.WriteLine("Chon bai tap (1-10): ");
        int choice = int.Parse(Console.ReadLine()!);

        switch (choice)
        {
            case 1: Bai1(); break;
            case 2: Bai2(); break;
            case 3: Bai3(); break;
            case 4: Bai4(); break;
            case 5: Bai5(); break;
            case 6: Bai6(); break;
            case 7: Bai7(); break;
            case 8: Bai8(); break;
            case 9: Bai9(); break;
            case 10: Bai10(); break;
            default: Console.WriteLine("Lua chon khong hop le."); break;
        }
    }

    // Bai 1: Tinh so tuan va so ngay le
    static void Bai1()
    {
        Console.Write("Nhap so ngay: ");
        int ngay = int.Parse(Console.ReadLine()!);
        int tuan = ngay / 7;
        int le = ngay % 7;
        Console.WriteLine($"Ket qua: {tuan} tuan va {le} ngay.");
    }

    // Bai 2: Tinh tong gia tri don hang sau khi ap dung giam gia
    static void Bai2()
    {
        Console.Write("Nhap gia tri don hang: ");
        double giaTri = double.Parse(Console.ReadLine()!);
        Console.Write("Nhap phan tram giam gia (%): ");
        double giamGia = double.Parse(Console.ReadLine()!);

        double soTienGiam = giaTri * giamGia / 100;
        double thanhToan = giaTri - soTienGiam;
        Console.WriteLine($"So tien giam: {soTienGiam:N0} VND");
        Console.WriteLine($"Tong so tien phai thanh toan: {thanhToan:N0} VND");
    }

    // Bai 3: Chuyen doi thoi gian tu phut sang gio va phut
    static void Bai3()
    {
        Console.Write("Nhap so phut: ");
        int phut = int.Parse(Console.ReadLine()!);
        int gio = phut / 60;
        int phutCon = phut % 60;
        Console.WriteLine($"Ket qua: {gio} gio va {phutCon} phut.");
    }

    // Bai 4: Tinh tong so tien sau khi cong them thue VAT
    static void Bai4()
    {
        Console.Write("Nhap so tien goc: ");
        double soTien = double.Parse(Console.ReadLine()!);
        Console.Write("Nhap ty le thue VAT (%): ");
        double vat = double.Parse(Console.ReadLine()!);

        double tongTien = soTien * (1 + vat / 100);
        Console.WriteLine($"Tong so tien sau thue VAT: {tongTien:N0} VND");
    }

    // Bai 5: Chuyen doi don vi tien te USD sang VND
    static void Bai5()
    {
        Console.Write("Nhap so tien bang USD: ");
        double usd = double.Parse(Console.ReadLine()!);
        Console.Write("Nhap ty gia USD/VND: ");
        double tyGia = double.Parse(Console.ReadLine()!);

        double vnd = usd * tyGia;
        Console.WriteLine($"So tien tuong ung bang VND: {vnd:N0} VND");
    }

    // Bai 6: Tinh so du sau khi rut tien tu tai khoan
    static void Bai6()
    {
        Console.Write("Nhap so du tai khoan hien tai: ");
        double soDu = double.Parse(Console.ReadLine()!);
        Console.Write("Nhap so tien muon rut: ");
        double soRut = double.Parse(Console.ReadLine()!);

        double conLai = soDu - soRut;
        Console.WriteLine($"So du con lai: {conLai:N0} VND");
    }

    // Bai 7: Tinh toc do trung binh
    static void Bai7()
    {
        Console.Write("Nhap quang duong da di (km): ");
        double quangDuong = double.Parse(Console.ReadLine()!);
        Console.Write("Nhap thoi gian da di (gio): ");
        double thoiGian = double.Parse(Console.ReadLine()!);

        double tocDo = quangDuong / thoiGian;
        Console.WriteLine($"Toc do trung binh: {tocDo:F2} km/h");
    }

    // Bai 8: Tinh ty le phan tram
    static void Bai8()
    {
        Console.Write("Nhap mot so: ");
        double soA = double.Parse(Console.ReadLine()!);
        Console.Write("Nhap tong so: ");
        double tongSo = double.Parse(Console.ReadLine()!);

        double tyLe = soA / tongSo * 100;
        Console.WriteLine($"Ty le phan tram: {tyLe:F2}%");
    }

    // Bai 9: Chuyen doi tu km/h sang m/s
    static void Bai9()
    {
        Console.Write("Nhap van toc (km/h): ");
        double kmh = double.Parse(Console.ReadLine()!);

        double ms = kmh / 3.6;
        Console.WriteLine($"Van toc tuong ung: {ms:F2} m/s");
    }

    // Bai 10: Tinh luong calo tieu thu
    static void Bai10()
    {
        Console.Write("Nhap so phut da tap the duc: ");
        double phut = double.Parse(Console.ReadLine()!);
        Console.WriteLine("Chon loai hinh tap the duc:");
        Console.WriteLine("1. Chay (8 calo/phut)");
        Console.WriteLine("2. Dap xe (5 calo/phut)");
        Console.WriteLine("3. Boi loi (7 calo/phut)");
        Console.Write("Lua chon: ");
        int loai = int.Parse(Console.ReadLine()!);

        double heSo;
        string tenLoai;
        switch (loai)
        {
            case 1: heSo = 8; tenLoai = "Chay"; break;
            case 2: heSo = 5; tenLoai = "Dap xe"; break;
            case 3: heSo = 7; tenLoai = "Boi loi"; break;
            default:
                Console.WriteLine("Lua chon khong hop le.");
                return;
        }

        double calo = phut * heSo;
        Console.WriteLine($"Loai hinh: {tenLoai}");
        Console.WriteLine($"Luong calo tieu thu: {calo} calo");
    }
}
