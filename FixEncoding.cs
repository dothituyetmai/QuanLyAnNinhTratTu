using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string path = @"c:\Users\admin\Documents\dayne\QuanLyAnNinhTratTu\QuanLyAnNinhTratTu\Views\VuViecTTXH\Edit.cshtml";
        string content = File.ReadAllText(path);

        var replacements = new Dictionary<string, string>
        {
            // Characters with potentially missing bytes or wrong encoding strings seen
            { "Bá»Š HÃ\u0081I", "BỊ HẠI" },
            { "Bá»Š Háº\u00A0I", "BỊ HẠI" },
            { "Thiá»‡t háº¡i vá»  ngÆ°á»\u009Di", "Thiệt hại về người" },
            { "Thiá»‡t háº¡i vá»  tÃ i sáº£n", "Thiệt hại về tài sản" },
            { "TÃ i sáº£n", "Tài sản" },
            { "tÃ i sáº£n", "tài sản" },
            { "THIá»†T Háº\u00A0I TÃ€I Sáº¢N", "THIỆT HẠI TÀI SẢN" },
            { "THU Há»’I", "THU HỒI" },
            { "THU GIá»®", "THU GIỮ" },
            { "Ä á»\u0090I TÆ¯á»¢NG", "ĐỐI TƯỢNG" },
            { "Ä á» I TÆ¯á»¢NG", "ĐỐI TƯỢNG" },
            { "CÃ\u00A0 NHÃ‚N", "CÁ NHÂN" },
            { "CÃ  NHÃ‚N", "CÁ NHÂN" },
            { "Tá»” CHá»¨C", "TỔ CHỨC" },
            { "ThÃªm má»›i", "Thêm mới" },
            { "ThÃªm", "Thêm" },
            { "XÃ³a", "Xóa" },
            { "Sá»a", "Sửa" },
            { "Sá»\u00ADa", "Sửa" },
            { "nhÃ³m", "nhóm" },
            { "vá»¥ viá»‡c", "vụ việc" },
            { "xÃ£", "xã" },
            { "Chá»\u008Dn", "Chọn" },
            { "Chá» n", "Chọn" },
            { "Ä‘á»“ng", "đồng" },
            { "KhÃ´ng", "Không" },
            { "kÃ´ng", "không" },
            { "khÃ´ng", "không" },
            { "Káº¿t quáº£", "Kết quả" },
            { "xá»\u00AD lÃ½", "xử lý" },
            { "xá» lÃ½", "xử lý" },
            { "cÃ³", "có" },
            { "báº£n ghi", "bản ghi" },
            { "Ná»¯", "Nữ" },
            { "KhÃ¡c", "Khác" },
            { "Ä\u0090Ã£", "Đã" },
            { "Ä Ã£", "Đã" },
            { "khÃ¡m phÃ¡", "khám phá" },
            { "ChÆ°a", "Chưa" },
            { "Sá»‘ lÆ°á»£ng", "Số lượng" },
            { "GiÃ¡ trá»‹", "Giá trị" },
            { "Ghi chÃº", "Ghi chú" },
            { "bá»‹ háº¡i", "bị hại" },
            { "Cáº­p nháº­t", "Cập nhật" },
            { "Nháº­p láº¡i", "Nhập lại" },
            { "Hiá»ƒm nghi", "Hiểm nghi" },
            { "ChuyÃªn Ã¡n", "Chuyên án" },
            { "Tá»‡p", "Tệp" },
            { "tá»‡p", "tệp" },
            { "Táº£i", "Tải" },
            { "táº£i", "tải" },
            { "xuá»‘ng", "xuống" },
            { "lÃªn", "lên" },
            { "thÃ nh cÃ´ng", "thành công" },
            { "Lá»—i", "Lỗi" },
            { "káº¿t ná»‘i", "kết nối" },
            { "ngÆ°á»\u009Di", "người" },
            { "ngÆ°á» i", "người" },
            { "Há»\u00A0", "Họ" },
            { "Há» ", "Họ" },
            { "tÃªn", "tên" },
            { "NgÃ y", "Ngày" },
            { "thu há»“i", "thu hồi" },
            { "thu giá»¯", "thu giữ" },
            { "tá»• chá»©c", "tổ chức" },
            { "Vi pháº¡m hÃ nh chÃnh", "Vi phạm hành chính" },
            { "Pháº¡m phÃ¡p hÃ¬nh sá»±", "Phạm pháp hình sự" },
            { "Báº¡n", "Bạn" },
            { "cháº¯c cháº¯n", "chắc chắn" },
            { "muá»‘n", "muốn" },
            { "Ä‘Æ¡n vá»‹", "đơn vị" },
            { "cÅ©", "cũ" },
            { "Dá»¯ liá»‡u", "Dữ liệu" },
            { "dá»¯ liá»‡u", "dữ liệu" },
            { "TÆ¯ LÆ¯á»†U", "TƯ LIỆU" },
            { "TÆ¯ LIá»†U", "TƯ LIỆU" },
            { "Há»’ SÆ ", "HỒ SƠ" },
            { "Dáº¤U HIá»†U", "DẤU HIỆU" },
            { "NHÃ“M", "NHÓM" },
            { "Vá»¤ VIá»†C", "VỤ VIỆC" },
            { "TÃŠN", "TÊN" },
            { "Tá»ˆNH", "TỈNH" },
            { "XÃƒ", "XÃ\u0083" }, // careful with XÃ\u0083
            { "KHá»žI Táº\u00A0O", "KHỞI TẠO" }, // starting to map directly common words
            { "KHI TRANG", "KHI TRANG" },
            { "Táº¢I XONG", "TẢI XONG" },
            { "chÆ°a", "chưa" },
            { "vui lÃ²ng", "vui lòng" },
            { "Vui lÃ²ng", "Vui lòng" },
            { "nháº­p", "nhập" },
            { "kÃ©o", "kéo" },
            { "tá»›i", "tới" },
            { "nÃ y", "này" },
            { "Ná»™i dung", "Nội dung" },
            { "cÆ¡ quan", "cơ quan" },
            { "hiá»‡n váº­t", "hiện vật" },
            { "tang váº­t", "tang vật" },
            { "phÃ¡p nhÃ¢n", "pháp nhân" },
            { "ChÃnh quyá»\u0081n", "Chính quyền" },
            { "Ä‘á»‹a chá»‰", "địa chỉ" },
            { "cáº¥p", "cấp" },
            { "quyáº¿t Ä‘á»‹nh", "quyết định" },
            { "Ä‘ang táº£i", "đang tải" }
        };

        foreach(var kv in replacements)
        {
            content = content.Replace(kv.Key, kv.Value);
            // Also replace version with standard space if the key has a non-breaking space
            string keyWithSpace = kv.Key.Replace("\u00A0", " ");
            if (keyWithSpace != kv.Key)
            {
                content = content.Replace(keyWithSpace, kv.Value);
            }
        }

        // Additional character-level replacements for ones missed by word mapping
        content = content.Replace("Ã¡", "á");
        content = content.Replace("Ã ", "à");
        content = content.Replace("Ã£", "ã");
        content = content.Replace("áº£", "ả");
        content = content.Replace("áº¡", "ạ");
        content = content.Replace("Ã¢", "â");
        content = content.Replace("áº¥", "ấ");
        content = content.Replace("áº§", "ầ");
        content = content.Replace("áº«", "ẫ");
        content = content.Replace("áº©", "ẩ");
        content = content.Replace("áº­", "ậ");
        content = content.Replace("Äƒ", "ă");
        content = content.Replace("áº¯", "ắ");
        content = content.Replace("áº±", "ằ");
        content = content.Replace("áºµ", "ẵ");
        content = content.Replace("áº³", "ẳ");
        content = content.Replace("áº·", "ặ");
        
        content = content.Replace("Ã©", "é");
        content = content.Replace("Ã¨", "è");
        content = content.Replace("áº½", "ẽ");
        content = content.Replace("áº»", "ẻ");
        content = content.Replace("áº¹", "ẹ");
        content = content.Replace("Ãª", "ê");
        content = content.Replace("áº¿", "ế");
        content = content.Replace("á»\u0081", "ề");
        content = content.Replace("á»\u0081", "ề");
        content = content.Replace("á»‡", "ệ");

        content = content.Replace("Ã­", "í");
        content = content.Replace("Ã¬", "ì");
        content = content.Replace("Ä©", "ĩ");
        content = content.Replace("á»‰", "ỉ");
        content = content.Replace("á»‹", "ị");

        content = content.Replace("Ã³", "ó");
        content = content.Replace("Ã²", "ò");
        content = content.Replace("Ãµ", "õ");
        content = content.Replace("á»\u008F", "ỏ");
        content = content.Replace("á» ", "ỏ");
        content = content.Replace("á»\u008D", "ọ");
        content = content.Replace("á»\u008D", "ọ");
        content = content.Replace("Ã´", "ô");
        content = content.Replace("á»‘", "ố");
        content = content.Replace("á»“", "ồ");
        content = content.Replace("á»—", "ỗ");
        content = content.Replace("á»•", "ổ");
        content = content.Replace("á»™", "ộ");
        content = content.Replace("Æ¡", "ơ");
        content = content.Replace("á»›", "ớ");
        content = content.Replace("á»\u009D", "ờ");
        content = content.Replace("á»\u009D", "ờ");
        content = content.Replace("á»¡", "ỡ");
        content = content.Replace("á»Ÿ", "ở");
        content = content.Replace("á»£", "ợ");

        content = content.Replace("Ãº", "ú");
        content = content.Replace("Ã¹", "ù");
        content = content.Replace("Å©", "ũ");
        content = content.Replace("á»§", "ủ");
        content = content.Replace("á»¥", "ụ");
        content = content.Replace("Æ°", "ư");
        content = content.Replace("á»©", "ứ");
        content = content.Replace("á»«", "ừ");
        content = content.Replace("á»¯", "ữ");
        content = content.Replace("á»­", "ử");
        content = content.Replace("á»±", "ự");
        
        content = content.Replace("Ã½", "ý");
        content = content.Replace("á»³", "ỳ");
        content = content.Replace("á»¹", "ỹ");
        content = content.Replace("á»·", "ỷ");
        content = content.Replace("á»µ", "ỵ");
        content = content.Replace("Ä\u0090", "Đ");
        content = content.Replace("Ä‘", "đ");

        content = content.Replace("XÃ\u0083", "Xã");

        File.WriteAllText(path, content);
        Console.WriteLine("Replacement complete.");
    }
}
