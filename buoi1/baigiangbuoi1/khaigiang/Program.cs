// //input


// //output



// // kiểu dữ liệu
// // kiểu giá trị: value type
// Console.WriteLine("Hello World!");

// //lệnh nhập
// Console.ReadLine(); // nhập dữ liệu từ bàn phím, làm cho chương trình dừng lại, chờ người dùng nhập dữ liệu rồi nhấn Enter để tiếp tục chạy chương trình

// Console.WriteLine("Nhập tên của bạn: ");

// // biến trong c# 
// var input = Console.ReadLine();
// // biến : là một vùng nhớ có tên, dùng để lưu trữ dữ liệu trong chương trình
// // cú pháp: <kiểu dữ liệu> <tên biến> = <giá trị>;

// Console.WriteLine("Xin chào: " + input); // kết hợp chuỗi với biến để hiển thị thông tin


// Bài Tập: viết chương trình nhập vào tên và tuổi sau đó in ra màn hình câu chào với tên và tuổi của người dùng
// Console.WriteLine("Nhập tên của bạn: ");
// var name = Console.ReadLine();
// Console.WriteLine("Nhập tuổi của bạn: ");
// var age = Console.ReadLine();
// Console.WriteLine("Xin chào: " + name + ", bạn năm nay " + age + " tuổi."); // nối các chuỗi bằng dấu + để hiển thị thông tin

// // nối chuỗi nội suy / string interpolation
// Console.WriteLine($"Xin chào: {name}, bạn năm nay {age} tuổi."); // sử dụng $"" để đại diện cho các biến tương ứng trong chuỗi

// Biến và kiểu dữ liệu 
// cú pháp: <kiểu dữ liệu> <tên biến> = <giá trị>; cú pháp khai báo biến
// Quy tắc về tên biến:
/* 
 - tên biến không được trùng nhau trong cùng một phạm vi
 - Tên biến không được chứa khoảng trắng hoặc ký tự đặc biệt trừ dấu gạch dưới (_)
 - Tên biến không được bắt đầu bằng một số
 - Tên biến không được trùng với các từ khóa của ngôn ngữ lập trình
 - Tên biến nên có ý nghĩa, dễ hiểu và phản ánh nội dung của dữ liệu mà nó lưu trữ
 - Tên biến phải bắt đầu bằng một ký tự chữ cái hoặc dấu gạch dưới (_)
 - Tên biến phân biệt chữ hoa chữ thường
*/

// Quy ước:
// - camelCase: tên biến bắt đầu bằng chữ thường, các từ tiếp theo viết hoa chữ cái đầu tiên (ví dụ: myVariableName)
// hằng số: pascalCase: tên biến bắt đầu bằng chữ hoa, các từ tiếp theo viết hoa chữ cái đầu tiên (ví dụ: MyConstantValue) hoặc viết hoa toàn bộ (ví dụ: MY_CONSTANT_VALUE)
// biến thành viên: _context, _mapper, _logger ( dùng dấu gạch dưới để phân biệt với các biến cục bộ trong phương thức)

// Kiểu dữ liệu: data type
// số trên nhiệt kế: 36.5, 37.0, 38.0 ( số thập phân) => kiểu dữ liệu float hoặc double
// số lượng học sinh trong lớp: 30, 40, 50 ( số nguyên ) => kiểu dữ liệu int
// tên của bạn: "Nguyen Van A", "Le Thi B", "123" ( chuỗi ký tự ) => kiểu dữ liệu string
// ký tự : 'N', 'L', '1' ( ký tự đơn ) => kiểu dữ liệu char

double nhietDo = 36.5; // khai báo biến kiểu double để lưu trữ nhiệt độ
int tuoi = 30; // khai báo biến kiểu int để lưu trữ tuổi
string ten = "Nguyen Van A"; // khai báo biến kiểu string để lưu trữ tên, chuỗi ký tự có thể chứa nhiều ký tự và được đặt trong dấu ngoặc kép
char kyTu = 'A'; // khai báo biến kiểu char để lưu trữ ký tự đơn

// Console.WriteLine($"Nhiệt độ: {nhietDo}, Tuổi: {tuoi}, Tên: {ten}, Ký tự: {kyTu}");
Console.WriteLine($"Nhiệt Độ: {nhietDo}");
Console.WriteLine($"Tuổi: {tuoi}");
Console.WriteLine($"Tên: {ten}");
Console.WriteLine($"Ký Tự: {kyTu}");

// thay đổi giá trị của biến 
nhietDo = 39.0; // gán lại giá trị mới cho biến nhietDo
tuoi = 31; // gán lại giá trị mới cho biến tuoi
Console.WriteLine($"Nhiệt độ sau khi thay đổi: {nhietDo}, Tuổi sau khi thay đổi: {tuoi}");

// var không phải là một kiểu dữ liệu, mà là một từ khóa được sử dụng để khai báo biến có kiểu dữ liệu được suy luận tự động dựa trên giá trị được gán cho biến đó. Khi bạn sử dụng var, trình biên dịch sẽ tự động xác định kiểu dữ liệu của biến dựa trên giá trị mà bạn gán cho nó. Ví dụ:
// var soNguyen = 10; // lỗi vì var không thể suy luận kiểu dữ liệu

// nhietDo = "Nhiệt độ mới"; // lỗi vì biến nhietDo đã được khai báo là kiểu double, không thể gán giá trị kiểu string cho nó

float canNang = 75.5f; // khai báo biến kiểu float để lưu trữ cân nặng, sử dụng hậu tố f để chỉ định rằng đây là một giá trị float
Console.WriteLine($"Cân Nặng: {canNang}");
long soDienThoai = 1234567890; // khai báo biến kiểu long để lưu trữ số điện thoại, kiểu long có thể lưu trữ giá trị lớn hơn int
Console.WriteLine($"Số Điện Thoại: {soDienThoai}");
short soLuong = 100; // khai báo biến kiểu short để lưu trữ số lượng, kiểu short có thể lưu trữ giá trị nhỏ hơn int
Console.WriteLine($"Số Lượng: {soLuong}");
byte tuoiCuaCon = 5; // khai báo biến kiểu byte để lưu trữ tuổi của con, kiểu byte có thể lưu trữ giá trị từ 0 đến 255
Console.WriteLine($"Tuổi Của Con: {tuoiCuaCon}");
decimal giaTien = 200.000m; // khai báo biến kiểu decimal để lưu trữ giá tiền, sử dụng hậu tố m để chỉ định rằng đây là một giá trị decimal
Console.WriteLine($"Giá Tiền: {giaTien}");

// toán tử số học: +, -, *, /, %
int so1 = 10;
int so2 = 20;
// thực hiện các phép tính số học cơ bản
int tong = so1 + so2; // phép cộng
Console.WriteLine($"Tổng: {tong}");
int hieu = so1 - so2; // phép trừ
Console.WriteLine($"Hiệu: {hieu}");
int tich = so1 * so2; // phép nhân
Console.WriteLine($"Tích: {tich}");
int thuong = so1 / so2; // phép chia
Console.WriteLine($"Thương: {thuong}");
int du = so1 % so2; // phép chia lấy dư
Console.WriteLine($"Dư: {du}");